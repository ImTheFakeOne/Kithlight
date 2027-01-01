#!/usr/bin/env python3
"""Packs the built plugin and writes repo.json, which Dalamud reads to offer installs and updates.

The version comes from src/Kithlight/Kithlight.csproj. Usage: package.py [version | pack]"""
import json, pathlib, re, sys, time, zipfile

ROOT = pathlib.Path(__file__).resolve().parent.parent
REPO = "ImTheFakeOne/Kithlight"
RAW = f"https://raw.githubusercontent.com/{REPO}/main"

version = re.search(r"<Version>([\d.]+)</Version>", (ROOT / "src/Kithlight/Kithlight.csproj").read_text()).group(1)
if sys.argv[1:] == ["version"]:
    print(version)
    sys.exit()

notes = re.search(rf"^## {re.escape(version)}\n(.*?)(?=^## |\Z)", (ROOT / "CHANGELOG.md").read_text(), re.S | re.M)
if not notes:
    sys.exit(f"CHANGELOG.md has no entry for {version}")
notes = notes.group(1).strip()

manifest = json.loads((ROOT / "src/Kithlight/Kithlight.json").read_text())
manifest["AssemblyVersion"] = version + ".0" * (3 - version.count("."))
manifest["RepoUrl"] = f"https://github.com/{REPO}"
manifest["Changelog"] = notes
manifest["IconUrl"] = f"{RAW}/images/icon.png"
manifest["ImageUrls"] = [f"{RAW}/images/small/{p.name}" for p in sorted((ROOT / "images" / "small").glob("shot*.png"))]

dist = ROOT / "dist"
dist.mkdir(exist_ok=True)
built = ROOT / "src/Kithlight/bin/Release/net10.0"
with zipfile.ZipFile(dist / "Kithlight.zip", "w", zipfile.ZIP_DEFLATED) as z:
    for name in ("Kithlight.dll", "Kithlight.Core.dll", "Kithlight.deps.json", "world.json"):
        z.write(built / name, name)
    z.writestr("Kithlight.json", json.dumps(manifest, indent=2))
server = ROOT / "src/Kithlight.Server/bin/Release/net10.0"
with zipfile.ZipFile(dist / "Kithlight-Server.zip", "w", zipfile.ZIP_DEFLATED) as z:
    for p in sorted(server.iterdir()):
        if p.suffix in (".dll", ".json"):
            z.write(p, p.name)
(dist / "notes.md").write_text(notes + "\n")

link = f"https://github.com/{REPO}/releases/download/v{version}/Kithlight.zip"
entry = dict(manifest, DownloadLinkInstall=link, DownloadLinkUpdate=link, DownloadLinkTesting=link, IsHide=False, IsTestingExclusive=False, LastUpdate=int(time.time()))
(ROOT / "repo.json").write_text(json.dumps([entry], indent=2) + "\n")
print(f"Packed {version}")
