#!/usr/bin/env bash

set -euo pipefail

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
tool_manifest="$repository_root/.config/dotnet-tools.json"
test_project_directory="$repository_root/apps/api.tests"

dotnet tool restore --tool-manifest "$tool_manifest"

cd "$test_project_directory"
dotnet stryker \
  --config-file stryker-config.json \
  --output "$repository_root/artifacts/mutation/projects" \
  "$@"
