#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
"$repo_root/eng/build-native.sh"
dotnet pack "$repo_root/src/Numos.Natives/Numos.Natives.csproj" -c Release "$@"

