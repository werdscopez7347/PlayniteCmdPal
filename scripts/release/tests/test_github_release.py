"""Tests for the approval-gated GitHub Release validation helper and workflows."""

import hashlib
import tempfile
import unittest
import sys
from pathlib import Path

TESTS_DIR = Path(__file__).resolve().parent
sys.path.insert(0, str(TESTS_DIR.parent))

from validate_github_release import validate_assets, validate_tag


class ReleaseTagTests(unittest.TestCase):
    def test_exact_reviewed_semver_tag_is_accepted(self):
        validate_tag("v0.0.8", "0.0.8")

    def test_wrong_version_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "exactly match"):
            validate_tag("v0.0.9", "0.0.8")

    def test_non_semver_tag_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "exactly match"):
            validate_tag("release-0.0.8", "0.0.8")

    def test_invalid_reviewed_version_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "invalid SemVer"):
            validate_tag("v0.0.8", "00.0.8")


class ReleaseAssetTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.directory = Path(self.temp.name)
        self.pext = b"synthetic companion plugin archive"
        (self.directory / "PlayniteCmdPalBridge.pext").write_bytes(self.pext)
        digest = hashlib.sha256(self.pext).hexdigest()
        (self.directory / "SHA256SUMS").write_text(
            digest + "  PlayniteCmdPalBridge.pext\n", encoding="utf-8"
        )

    def tearDown(self):
        self.temp.cleanup()

    def test_exact_pext_and_matching_checksum_are_accepted(self):
        self.assertEqual(
            hashlib.sha256(self.pext).hexdigest(), validate_assets(self.directory)
        )

    def test_modified_pext_is_rejected(self):
        (self.directory / "PlayniteCmdPalBridge.pext").write_bytes(b"modified")
        with self.assertRaisesRegex(ValueError, "does not match"):
            validate_assets(self.directory)

    def test_extra_msix_asset_is_rejected(self):
        (self.directory / "candidate.msix").write_bytes(b"not for GitHub Releases")
        with self.assertRaisesRegex(ValueError, "exactly"):
            validate_assets(self.directory)

    def test_store_upload_container_is_rejected(self):
        (self.directory / "candidate.msixupload").write_bytes(b"not a release asset")
        with self.assertRaisesRegex(ValueError, "exactly"):
            validate_assets(self.directory)

    def test_checksum_cannot_reference_another_file(self):
        (self.directory / "SHA256SUMS").write_text(
            hashlib.sha256(self.pext).hexdigest() + "  candidate.msix\n",
            encoding="utf-8",
        )
        with self.assertRaisesRegex(ValueError, "unexpected format"):
            validate_assets(self.directory)

    def test_missing_checksum_is_rejected(self):
        (self.directory / "SHA256SUMS").unlink()
        with self.assertRaisesRegex(ValueError, "exactly"):
            validate_assets(self.directory)

    def test_multiple_checksum_entries_are_rejected(self):
        checksum = hashlib.sha256(self.pext).hexdigest() + "  PlayniteCmdPalBridge.pext\n"
        (self.directory / "SHA256SUMS").write_text(checksum + checksum, encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "exactly one"):
            validate_assets(self.directory)


class WorkflowPolicyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.repo_root = TESTS_DIR.parents[2]
        workflows = cls.repo_root / ".github" / "workflows"
        cls.workflow = (workflows / "github-release.yml").read_text(encoding="utf-8")
        cls.candidate = (workflows / "release-candidate.yml").read_text(encoding="utf-8")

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

    def test_release_notes_record_source_and_build_provenance(self):
        self.assertIn("Source commit:", self.workflow)
        self.assertIn("CI workflow run:", self.workflow)
        self.assertIn("CI_RUN_ID:", self.workflow)

    def test_release_assets_are_staged_without_candidate_build_intermediates(self):
        self.assertIn("mkdir release-assets", self.workflow)
        self.assertIn("cp -- downloaded/playnite-plugin/PlayniteCmdPalBridge.pext downloaded/playnite-plugin/SHA256SUMS release-assets/", self.workflow)
        self.assertIn("--artifact-directory release-assets", self.workflow)
        self.assertIn('gh release create "$RELEASE_TAG" release-assets/PlayniteCmdPalBridge.pext release-assets/SHA256SUMS', self.workflow)


if __name__ == "__main__":
    unittest.main()
