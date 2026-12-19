"""Tests for the approval-gated GitHub Release validation helper and workflows."""

import hashlib
import tempfile
import unittest
import sys
from pathlib import Path

TESTS_DIR = Path(__file__).resolve().parent
sys.path.insert(0, str(TESTS_DIR.parent))

from validate_github_release import validate_assets, validate_tag


EXPECTATIONS = {
    "architectures": {
        "win-x64": {"fileName": "PlayniteCmdPal_0.0.10.0_x64.msix"},
        "win-arm64": {"fileName": "PlayniteCmdPal_0.0.10.0_arm64.msix"},
    }
}


class ReleaseTagTests(unittest.TestCase):
    def test_exact_reviewed_semver_tag_is_accepted(self):
        validate_tag("v0.0.10", "0.0.10")

    def test_wrong_version_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "exactly match"):
            validate_tag("v0.0.9", "0.0.10")

    def test_non_semver_tag_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "exactly match"):
            validate_tag("release-0.0.10", "0.0.10")

    def test_invalid_reviewed_version_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "invalid SemVer"):
            validate_tag("v0.0.10", "00.0.10")


class ReleaseAssetTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.directory = Path(self.temp.name)
        self.files = {
            "PlayniteCmdPalBridge.pext": b"synthetic companion plugin archive",
            "PlayniteCmdPal_0.0.10.0_x64_test-signed.msix": b"synthetic x64 package",
            "PlayniteCmdPal_0.0.10.0_arm64_test-signed.msix": b"synthetic ARM64 package",
        }
        for name, payload in self.files.items():
            (self.directory / name).write_bytes(payload)
        self.write_checksums()

    def tearDown(self):
        self.temp.cleanup()

    def write_checksums(self):
        lines = [
            hashlib.sha256(payload).hexdigest() + "  " + name
            for name, payload in sorted(self.files.items())
        ]
        (self.directory / "SHA256SUMS").write_text(
            "\n".join(lines) + "\n", encoding="utf-8"
        )

    def test_exact_three_binaries_and_matching_checksums_are_accepted(self):
        expected_digest = hashlib.sha256(
            (self.directory / "SHA256SUMS").read_bytes()
        ).hexdigest()
        self.assertEqual(expected_digest, validate_assets(self.directory, EXPECTATIONS))

    def test_modified_msix_is_rejected(self):
        (self.directory / "PlayniteCmdPal_0.0.10.0_x64_test-signed.msix").write_bytes(b"modified")
        with self.assertRaisesRegex(ValueError, "does not match"):
            validate_assets(self.directory, EXPECTATIONS)

    def test_extra_asset_is_rejected(self):
        (self.directory / "candidate.msixupload").write_bytes(b"not a release asset")
        with self.assertRaisesRegex(ValueError, "exactly"):
            validate_assets(self.directory, EXPECTATIONS)

    def test_checksum_cannot_reference_another_file(self):
        lines = [
            hashlib.sha256(payload).hexdigest() + "  " + name
            for name, payload in sorted(self.files.items())
        ]
        lines[0] = hashlib.sha256(self.files["PlayniteCmdPalBridge.pext"]).hexdigest() + "  candidate.msix"
        (self.directory / "SHA256SUMS").write_text("\n".join(lines) + "\n", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "unexpected or duplicate"):
            validate_assets(self.directory, EXPECTATIONS)

    def test_missing_checksum_is_rejected(self):
        (self.directory / "SHA256SUMS").unlink()
        with self.assertRaisesRegex(ValueError, "exactly"):
            validate_assets(self.directory, EXPECTATIONS)

    def test_missing_architecture_package_is_rejected(self):
        (self.directory / "PlayniteCmdPal_0.0.10.0_arm64_test-signed.msix").unlink()
        with self.assertRaisesRegex(ValueError, "exactly"):
            validate_assets(self.directory, EXPECTATIONS)

    def test_duplicate_checksum_entry_is_rejected(self):
        checksum = hashlib.sha256(self.files["PlayniteCmdPalBridge.pext"]).hexdigest()
        x64_checksum = hashlib.sha256(self.files["PlayniteCmdPal_0.0.10.0_x64_test-signed.msix"]).hexdigest()
        (self.directory / "SHA256SUMS").write_text(
            checksum + "  PlayniteCmdPalBridge.pext\n"
            + checksum + "  PlayniteCmdPalBridge.pext\n"
            + x64_checksum + "  PlayniteCmdPal_0.0.10.0_x64_test-signed.msix\n",
            encoding="utf-8",
        )
        with self.assertRaisesRegex(ValueError, "unexpected or duplicate"):
            validate_assets(self.directory, EXPECTATIONS)


class WorkflowPolicyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.repo_root = TESTS_DIR.parents[2]
        workflows = cls.repo_root / ".github" / "workflows"
        cls.workflow = (workflows / "github-release.yml").read_text(encoding="utf-8")
        cls.candidate = (workflows / "release-candidate.yml").read_text(encoding="utf-8")
        cls.store_workflow = (workflows / "store-msix-release.yml").read_text(encoding="utf-8")

    def test_release_is_manual_and_runs_from_main_only(self):
        self.assertIn("workflow_dispatch:", self.workflow)
        self.assertIn("github.ref == 'refs/heads/main'", self.workflow)
        self.assertNotIn("\n      tag:", self.workflow)
        self.assertIn('version="$(python -c', self.workflow)
        self.assertIn('ref=refs/tags/$RELEASE_TAG', self.workflow)
        self.assertIn('--target "$SOURCE_SHA"', self.workflow)
        self.assertNotIn("--verify-tag", self.workflow)

    def test_release_candidate_is_a_visible_workflow_on_main(self):
        self.assertIn("name: Release Candidate", self.candidate)
        self.assertIn("branches: [main]", self.candidate)
        self.assertIn("workflow_dispatch:", self.candidate)
        self.assertIn("arm64-install-smoke:", self.candidate)
        self.assertIn("playnitecmdpal-release-candidate-", self.candidate)

    def test_publication_uses_a_protected_environment(self):
        self.assertIn("name: github-release-publication", self.workflow)
        self.assertIn("contents: write\n  actions: read", self.workflow)
        self.assertIn("required_reviewers", self.workflow)
        self.assertIn("--draft=false", self.workflow)

    def test_store_signed_packages_are_promoted_as_default_assets(self):
        self.assertIn("9NJHQ2QW93NK", self.store_workflow)
        self.assertIn("@80b980b3065f16557b6c450e9efe2144344b589f", self.store_workflow)
        self.assertIn("_store-signed", self.store_workflow)
        self.assertIn("_test-signed", self.store_workflow)
        self.assertIn("AppxSignature.p7x", self.store_workflow)
        self.assertIn("SHA256SUMS", self.store_workflow)
        self.assertIn("recommended direct downloads", self.store_workflow)
        self.assertIn("STORE_RELEASES_ENABLED", self.workflow)

    def test_release_notes_record_source_and_build_provenance(self):
        self.assertIn("Source commit:", self.workflow)
        self.assertIn("CI workflow run:", self.workflow)
        self.assertIn("CI_RUN_ID:", self.workflow)

    def test_release_assets_include_both_msix_architectures_and_pext(self):
        self.assertIn("PlayniteCmdPalBridge.pext", self.workflow)
        self.assertIn('["architectures"]["win-x64"]["fileName"]', self.workflow)
        self.assertIn('["architectures"]["win-arm64"]["fileName"]', self.workflow)
        self.assertIn('find downloaded -type f -name "$x64_name"', self.workflow)
        self.assertIn('find downloaded -type f -name "$arm64_name"', self.workflow)
        self.assertIn("_test-signed.msix", self.workflow)
        self.assertIn("sha256sum", self.workflow)
        self.assertIn("gh release upload", self.workflow)
        self.assertIn("--clobber", self.workflow)
        self.assertIn("--artifact-directory release-assets", self.workflow)
        self.assertIn('releases?per_page=100', self.workflow)
        self.assertIn('select(.tag_name == $tag)', self.workflow)
        self.assertIn('remote_digest', self.workflow)
        self.assertIn('sha256sum "release-assets/$asset_name"', self.workflow)
        self.assertNotIn('releases/tags/$RELEASE_TAG', self.workflow)
        self.assertNotIn('gh release download', self.workflow)


if __name__ == "__main__":
    unittest.main()
