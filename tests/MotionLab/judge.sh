#!/bin/bash
# Builds the lab against what is committed in another worktree, out of a copy, so that nothing is written there. judge.sh <name> <worktree> [commit]; then: dotnet /tmp/motion/<name>/out/MotionLab.dll census ...
set -e; n=$1; d=/tmp/motion/$n; h=$(cd "$(dirname "$0")" && pwd); rm -rf "$d/tree"; mkdir -p "$d/tree"; git -C "$2" archive "${3:-HEAD}" | tar -x -C "$d/tree"
mkdir -p "$d/lab/tests"; rm -rf "$d/lab/tests/MotionLab"; cp -r "$h" "$d/lab/tests/MotionLab"; rm -rf "$d/lab/tests/MotionLab/bin" "$d/lab/tests/MotionLab/obj"; cp -r "$h/../common" "$h/../FrameTest" "$d/lab/tests/"; cp "$h/../../NuGet.config" "$d/lab/" 2>/dev/null || true
cd "$d/lab/tests/MotionLab"; dotnet build -c Release -p:Tree="$d/tree" -o "$d/out" 2>&1 | grep -E " error |rror\(s\)" | sort -u | cut -c1-300 | head -12; git -C "$2" log --oneline -1 "${3:-HEAD}"
