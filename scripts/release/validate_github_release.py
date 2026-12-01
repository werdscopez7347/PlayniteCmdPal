#!/usr/bin/env python3
"""Validate the exact files and version allowed in a PlayniteCmdPal GitHub Release."""

import argparse
import hashlib
import json
import re
import sys
from pathlib import Path

SEMVER_RE = re.compile(
    r"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)"
    r"(?:-([0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?"
    r"(?:\+([0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?$"
)
CHECKSUM_RE = re.compile(r"^([0-9a-f]{64})  ([^/\\]+)$")


def validate_tag(tag, expected_version):
    if not SEMVER_RE.fullmatch(expected_version):
        raise ValueError("release_expectations.json contains an invalid SemVer version")
    if tag != "v" + expected_version:
        raise ValueError(
            "tag must exactly match the reviewed SemVer version: v" + expected_version
        )


def sha256_file(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def test_signed_name(file_name):
    if not file_name.endswith(".msix"):
        raise ValueError("reviewed architecture package filename must end in .msix")
    return file_name[:-5] + "_test-signed.msix"


def expected_release_files(expectations):
    architectures = expectations["architectures"]
    return {
        "PlayniteCmdPalBridge.pext",
        test_signed_name(architectures["win-x64"]["fileName"]),
        test_signed_name(architectures["win-arm64"]["fileName"]),
    }


def validate_assets(directory, expectations):
    directory = Path(directory)
    if not directory.is_dir():
        raise ValueError("release asset directory does not exist: " + str(directory))

    binary_names = expected_release_files(expectations)
    expected_names = binary_names | {"SHA256SUMS"}
    actual_names = {item.name for item in directory.iterdir()}
    if actual_names != expected_names:
        raise ValueError(
            "release assets must contain exactly "
            + ", ".join(sorted(expected_names))
            + "; found: "
            + ", ".join(sorted(actual_names))
        )

    for name in expected_names:
        path = directory / name
        if path.is_symlink() or not path.is_file():
            raise ValueError("release asset is not a regular file: " + name)
        if name != "SHA256SUMS" and path.stat().st_size == 0:
            raise ValueError("release asset is empty: " + name)

    checksum_lines = (directory / "SHA256SUMS").read_text(encoding="utf-8").splitlines()
    if len(checksum_lines) != len(binary_names):
        raise ValueError("SHA256SUMS must contain exactly three binary checksums")

    recorded = {}
    for line in checksum_lines:
        match = CHECKSUM_RE.fullmatch(line)
        if not match:
            raise ValueError("SHA256SUMS has an unexpected format")
        digest, name = match.groups()
        if name not in binary_names or name in recorded:
            raise ValueError("SHA256SUMS references an unexpected or duplicate file: " + name)
        recorded[name] = digest

    if set(recorded) != binary_names:
        raise ValueError("SHA256SUMS must reference the PEXT and both architecture MSIX files")

    for name in binary_names:
        actual_hash = sha256_file(directory / name)
        if recorded[name] != actual_hash:
            raise ValueError("SHA-256 does not match SHA256SUMS for " + name)

    # Return the checksum-manifest digest so the workflow can compare all three assets
    # as one immutable candidate payload when validating an existing draft.
    return sha256_file(directory / "SHA256SUMS")


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--tag", required=True)
    parser.add_argument("--expectations", required=True)
    parser.add_argument("--artifact-directory")
    args = parser.parse_args(argv)

    try:
        expectations = json.loads(Path(args.expectations).read_text(encoding="utf-8"))
        validate_tag(args.tag, expectations["package"]["semverVersion"])
        if args.artifact_directory:
            digest = validate_assets(args.artifact_directory, expectations)
            print("Validated GitHub Release assets; SHA256SUMS SHA-256: " + digest)
        else:
            print("Validated release tag " + args.tag)
        return 0
    except (OSError, KeyError, json.JSONDecodeError, ValueError) as error:
        print("ERROR: " + str(error), file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
