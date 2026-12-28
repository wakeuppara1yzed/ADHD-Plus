"""Stage shared resources for local development and packaged apps."""
from pathlib import Path
import json
import shutil

ROOT = Path(__file__).resolve().parents[1]
APP = ROOT / "app"
SRC = ROOT.parent / "src"
VERSION = json.loads((APP / "package.json").read_text())["version"]


def stage():
    rows = (SRC / "Languages.txt").read_text(encoding="utf-8-sig").splitlines()
    rows += (ROOT / "proxy.txt").read_text(encoding="utf-8").splitlines()
    codes = rows.pop(0).split("|")[1:]
    labels = {code: {} for code in codes}
    for line in rows:
        if not line.strip():
            continue
        key, *texts = line.split("|")
        if len(texts) != len(codes) or any(not t for t in texts):
            raise ValueError(key)
        if key in {"Missing","Startup","HappQ","SystemQ","Happ","Offline","Connecting","Check","Switch"}:
            continue
        for code, text in zip(codes, texts):
            labels[code][key] = text.replace("Windows", "macOS / Linux")
    (APP / "languages.json").write_text(json.dumps(labels, ensure_ascii=False), encoding="utf-8")
    for item in (SRC / "fonts").iterdir():
        shutil.copyfile(item, APP / item.name)


if __name__ == "__main__":
    stage()
