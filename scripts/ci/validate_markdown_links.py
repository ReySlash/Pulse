#!/usr/bin/env python3
"""Validate relative Markdown links that point into the repository."""

from __future__ import annotations

import re
import sys
from pathlib import Path
from urllib.parse import urlsplit


LINK_PATTERN = re.compile(r"\[[^\]]*\]\(([^)\s]+)(?:\s+[^)]*)?\)")


def main() -> int:
    repository = Path(__file__).resolve().parents[2]
    errors: list[str] = []
    checked = 0

    for markdown_file in sorted(repository.rglob("*.md")):
        ignored_directories = {".git", "node_modules", "dist", "dist-ssr"}
        if any(part in ignored_directories for part in markdown_file.relative_to(repository).parts):
            continue

        text = markdown_file.read_text(encoding="utf-8")
        for match in LINK_PATTERN.finditer(text):
            raw_target = match.group(1).strip("<>")
            parsed = urlsplit(raw_target)

            if parsed.scheme or parsed.netloc or raw_target.startswith("#"):
                continue

            target_path = (markdown_file.parent / parsed.path).resolve()
            try:
                target_path.relative_to(repository)
            except ValueError:
                errors.append(f"{markdown_file}: link escapes repository: {raw_target}")
                continue

            checked += 1
            if not target_path.exists():
                errors.append(f"{markdown_file}: missing target: {raw_target}")

    if errors:
        print("Markdown link validation failed:", file=sys.stderr)
        for error in errors:
            print(f"- {error}", file=sys.stderr)
        return 1

    print(f"Markdown link validation passed ({checked} repository links checked).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
