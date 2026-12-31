#!/bin/sh
# Bakes everything into game/art: palette, sheets, portraits, icons, fonts, atlas. About a minute.
set -e; cd "$(dirname "$0")"; python3 palette.py; dotnet build -m:1 -c Release -v q | grep -E "error|Elapsed" || true; dotnet run --no-build -c Release -- all "$@"; python3 icons.py; python3 font.py
