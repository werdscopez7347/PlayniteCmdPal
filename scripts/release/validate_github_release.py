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
CHECKSUM_RE = re.compile(r"^([0-9a-f]{64})  (PlayniteCmdPalBridge\.pext)$")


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


def validate_assets(directory):
    directory = Path(directory)
    if not directory.is_dir():
        raise ValueError("release asset directory does not exist: " + str(directory))

    expected_names = {"PlayniteCmdPalBridge.pext", "SHA256SUMS"}
    actual_names = {item.name for item in directory.iterdir()}
    if actual_names != expected_names:
        raise ValueError(
            "release assets must contain exactly PlayniteCmdPalBridge.pext and "
            "SHA256SUMS; found: " + ", ".join(sorted(actual_names))
        )

    for name in expected_names:
        path = directory / name
        if path.is_symlink() or not path.is_file():
            raise ValueError("release asset is not a regular file: " + name)

    checksum_lines = (directory / "SHA256SUMS").read_text(encoding="utf-8").splitlines()
    if len(checksum_lines) != 1:
        raise ValueError("SHA256SUMS must contain exactly one PEXT checksum")
    match = CHECKSUM_RE.fullmatch(checksum_lines[0])
    if not match:
        raise ValueError("SHA256SUMS has an unexpected format or references another file")

    actual_hash = sha256_file(directory / "PlayniteCmdPalBridge.pext")
    if match.group(1) != actual_hash:
        raise ValueError("PEXT SHA-256 does not match SHA256SUMS")
    return actual_hash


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
            digest = validate_assets(args.artifact_directory)
            print("Validated GitHub Release assets; PEXT SHA-256: " + digest)
        else:
            print("Validated release tag " + args.tag)
        return 0
    except (OSError, KeyError, json.JSONDecodeError, ValueError) as error:
        print("ERROR: " + str(error), file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
