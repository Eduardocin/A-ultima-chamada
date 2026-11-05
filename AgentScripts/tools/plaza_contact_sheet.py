"""Labeled contact sheets for docs/plaza-buildings-slices.json (read-only on the source sheet).
Usage: python -I contact_sheet.py <manifest> <source_png> <out_dir>
Each row is one pair: Before on white, Before on floor gray, After on white, After on floor gray."""
import json, os, sys
from PIL import Image, ImageDraw

manifest_path, source_path, out_dir = sys.argv[1:4]
manifest = json.load(open(manifest_path, encoding="utf-8"))
source = Image.open(source_path).convert("RGBA")
os.makedirs(out_dir, exist_ok=True)
WHITE, FLOOR, PAD, LABEL = (255, 255, 255, 255), (92, 102, 97, 255), 8, 16

def crop(s):
    return source.crop((s["x"], s["top"], s["x"] + s["width"], s["top"] + s["height"]))

def on(bg, img):
    tile = Image.new("RGBA", img.size, bg)
    tile.alpha_composite(img)
    return tile

by_id = {s["id"]: s for s in manifest["slices"]}
for role in ("storefront", "roof", "extra"):
    rows, seen = [], set()
    for s in manifest["slices"]:
        if s["role"] != role or s["id"] in seen:
            continue
        b = s if s["state"] == "Before" else by_id.get(s["pair"])
        a = by_id.get(s["pair"]) if s["state"] == "Before" else s
        if s["pair"] is None:
            b, a = (s, None) if s["state"] == "Before" else (None, s)
        for x in (b, a):
            if x:
                seen.add(x["id"])
        rows.append((b, a))
    cells = []
    for b, a in rows:
        imgs = [crop(x) if x else None for x in (b, a)]
        w = sum((i.width * 2 + PAD * 2) if i else 0 for i in imgs) + PAD * 2
        h = max(i.height for i in imgs if i) + LABEL + PAD
        cell = Image.new("RGBA", (max(w, 260), h), (40, 40, 40, 255))
        d = ImageDraw.Draw(cell)
        name = (b or a)["id"].replace("Before", "").replace("After", "")
        sizes = " / ".join(f"{x['width']}x{x['height']}" for x in (b, a) if x)
        d.text((PAD, 2), f"{name}  B:{'ok' if b else '-'} A:{'ok' if a else '-'}  {sizes}", fill=(255, 255, 255, 255))
        x0 = PAD
        for i in imgs:
            if not i:
                continue
            for bg in (WHITE, FLOOR):
                cell.alpha_composite(on(bg, i), (x0, LABEL))
                x0 += i.width + PAD
        cells.append(cell)
    cols = 1 if role == "storefront" else 3
    col_w = max(c.width for c in cells)
    grid_rows = [cells[i:i + cols] for i in range(0, len(cells), cols)]
    H = sum(max(c.height for c in r) for r in grid_rows)
    sheet = Image.new("RGBA", (col_w * cols, H), (25, 25, 25, 255))
    y = 0
    for r in grid_rows:
        for j, c in enumerate(r):
            sheet.alpha_composite(c, (j * col_w, y))
        y += max(c.height for c in r)
    path = os.path.join(out_dir, f"contact-{role}s.png" if role != "extra" else "contact-extras.png")
    sheet.convert("RGB").save(path)
    print(path, sheet.size, len(rows), "rows")
