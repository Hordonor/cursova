import re
import subprocess
import sys
import zipfile
from pathlib import Path

folder = Path(__file__).parent
out = folder / "_extracted_text.txt"


def extract_docx(path: Path) -> str:
    with zipfile.ZipFile(path) as z:
        xml = z.read("word/document.xml").decode("utf-8")
    text = re.sub(r"</w:p>", "\n", xml)
    text = re.sub(r"<[^>]+>", "", text)
    for old, new in [("&lt;", "<"), ("&gt;", ">"), ("&amp;", "&")]:
        text = text.replace(old, new)
    lines = [line.strip() for line in text.split("\n") if line.strip()]
    return "\n".join(lines)


def extract_pdf(path: Path) -> str:
    try:
        from pypdf import PdfReader
    except ImportError:
        subprocess.check_call([sys.executable, "-m", "pip", "install", "pypdf", "-q"])
        from pypdf import PdfReader

    reader = PdfReader(str(path))
    return "\n".join((page.extract_text() or "") for page in reader.pages)


parts = []
for f in sorted(folder.iterdir()):
    if f.suffix.lower() == ".docx":
        parts.append(f"=== {f.name} ===\n{extract_docx(f)}")
    elif f.suffix.lower() == ".pdf":
        parts.append(f"=== {f.name} ===\n{extract_pdf(f)}")

out.write_text("\n\n".join(parts), encoding="utf-8")
print(f"Wrote {out} ({out.stat().st_size} bytes)")
