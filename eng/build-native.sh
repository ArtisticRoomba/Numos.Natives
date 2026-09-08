#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
case "$(uname -s)-$(uname -m)" in
  Linux-x86_64) rid=linux-x64 ;;
  Linux-aarch64|Linux-arm64) rid=linux-arm64 ;;
  Darwin-x86_64) rid=osx-x64 ;;
  Darwin-arm64) rid=osx-arm64 ;;
  *) echo "Unsupported host. Pass a portable RID as the first argument." >&2; exit 1 ;;
esac
rid="${1:-$rid}"
build_dir="$repo_root/native/build/$rid"
install_dir="$repo_root/artifacts/package-assets/runtimes/$rid/native"

rm -rf "$install_dir"
cmake -S "$repo_root/native" -B "$build_dir" -DCMAKE_BUILD_TYPE=Release
cmake --build "$build_dir" --config Release --parallel 2
cmake --install "$build_dir" --config Release --prefix "$install_dir"
