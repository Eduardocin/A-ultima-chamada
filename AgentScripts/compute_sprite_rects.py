"""Computes tight per-frame rects and head-centred pivots for the 4x4 character sheets.

The generated sheets are not on an even grid (frames drift by up to ~80px inside a 313px cell),
so a regular grid slice made the sprite jump sideways between frames. Output: AgentScripts/sprite_rects.json
Rects are in Unity texture coordinates (origin bottom-left). Run: python AgentScripts/compute_sprite_rects.py
"""
import json
import numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage

SHEETS = {"Caio": "Caio.png", "DonaMarta": "DonaMarta.png", "Elias": "Elias.png", "Helena": "Helena.png"}
ROWS = ["Down", "Left", "Right", "Up"]
MARGIN = 3
out = []
for name, file in SHEETS.items():
    im = Image.open(f"Assets/Art/Characters/{file}").convert("RGBA")
    h = im.height
    alpha = np.array(im)[:, :, 3] > 24
    merged = ndimage.binary_dilation(alpha, iterations=6)  # join hair strands / scarf tips to the body
    labels, count = ndimage.label(merged)
    comps = []
    for i, sl in enumerate(ndimage.find_objects(labels), start=1):
        area = int((alpha[sl] & (labels[sl] == i)).sum())
        if area > 1500:
            comps.append((sl, i))
    assert len(comps) == 16, (name, len(comps))
    comps.sort(key=lambda c: (c[0][0].start // 200, c[0][1].start))
    frames = []
    for idx, (sl, i) in enumerate(comps):
        mask = alpha & (labels == i)
        ys, xs = np.where(mask)
        x0, x1, y0, y1 = xs.min() - MARGIN, xs.max() + MARGIN + 1, ys.min() - MARGIN, ys.max() + MARGIN + 1
        top = ys.min()
        head = mask[top:top + 70, :]  # hair and face: stable across the walk cycle
        hx = np.where(head)[1].mean()
        width, height = x1 - x0, y1 - y0
        frames.append({
            "name": f"{name}_{ROWS[idx // 4]}_{idx % 4}",
            "x": int(x0), "y": int(h - y1), "w": int(width), "h": int(height),
            "pivotX": round(float((hx - x0) / width), 4),
            "pivotY": round(float(MARGIN / height), 4),
        })
    out.extend(dict(f, sheet=name) for f in frames)
json.dump({"frames": out}, open("AgentScripts/sprite_rects.json", "w"), indent=1)
print(len(out), "frames")
