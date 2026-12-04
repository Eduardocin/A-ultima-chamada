"""UI09 (S6-MA-01): pixel-art interface sprites, style B "Noite de Aurora" (lilac frame, gold diamond corners,
dark violet body). Deterministic, no external assets.

Run from the repository root:  python3 AgentScripts/generate_ui_sprites.py
Writes RGBA PNGs to Assets/Art/UI/. Ui09Setup imports them as 9-sliced, Point-filtered sprites and applies them.
Hand-drawn art can replace any file later, keeping its name, size and 9-slice border.
"""
import os
import struct
import zlib

OUT = os.path.join("Assets", "Art", "UI")
CLEAR = (0, 0, 0, 0)
OUTLINE = (0x0B, 0x09, 0x10, 255)
LILAC = (0x6D, 0x5F, 0x8A, 255)
LILAC_LIGHT = (0x8E, 0x80, 0xAE, 255)
BODY = (0x1E, 0x1A, 0x2B, 255)
SHADE = (0x15, 0x12, 0x1F, 255)
GOLD = (0xE0, 0xB4, 0x5A, 255)
GOLD_LIGHT = (0xFF, 0xF1, 0xC0, 255)
WHITE = (255, 255, 255, 255)
GREY = (0xE6, 0xE6, 0xE6, 255)
GREY_DARK = (0xB8, 0xB8, 0xB8, 255)


def canvas(w, h, color=CLEAR):
    return [[color for _ in range(w)] for _ in range(h)]


def fill(img, x, y, w, h, color):
    for j in range(y, y + h):
        for i in range(x, x + w):
            img[j][i] = color


def write_png(name, img):
    h, w = len(img), len(img[0])
    raw = b"".join(b"\x00" + b"".join(struct.pack("4B", *img[y][x]) for x in range(w)) for y in range(h))

    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xFFFFFFFF)

    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    path = os.path.join(OUT, name)
    with open(path, "wb") as f:
        f.write(png)
    print("wrote", path, f"{w}x{h}")


def framed(w, h, border, light, body, shade, corner):
    """1 px outline, 2 px border, 1 px top highlight, 1 px bottom shade, body; optional corner ornament."""
    img = canvas(w, h, OUTLINE)
    fill(img, 1, 1, w - 2, h - 2, border)
    fill(img, 3, 3, w - 6, h - 6, body)
    fill(img, 3, 3, w - 6, 1, light)
    fill(img, 3, h - 4, w - 6, 1, shade)
    if corner:
        for cx, cy in ((0, 0), (w - 5, 0), (0, h - 5), (w - 5, h - 5)):
            img[cy + 1][cx + 2] = GOLD
            fill(img, cx + 1, cy + 2, 3, 1, GOLD)
            img[cy + 3][cx + 2] = GOLD
            img[cy + 2][cx + 2] = GOLD_LIGHT
    return img


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    # Panel: dialogue, HUD, prompt, notification, pause and options boxes. 9-slice border 5 px.
    write_png("UI_Panel.png", framed(16, 16, LILAC, LILAC_LIGHT, BODY, SHADE, corner=True))
    # Button: neutral greys, tinted by the Button's ColorBlock (lilac at rest, gold when selected). Border 4 px.
    write_png("UI_Button.png", framed(16, 12, WHITE, WHITE, GREY, GREY_DARK, corner=False))
    # Slider track: dark groove with a lilac rim. Border 2 px.
    track = canvas(8, 6, OUTLINE)
    fill(track, 1, 1, 6, 4, (0x3A, 0x33, 0x50, 255))
    fill(track, 1, 1, 6, 1, LILAC)
    write_png("UI_SliderTrack.png", track)
    # Slider handle: a small white knob with a gold core (tinted gold when selected).
    handle = canvas(6, 10, OUTLINE)
    fill(handle, 1, 1, 4, 8, WHITE)
    fill(handle, 2, 3, 2, 4, GOLD)
    write_png("UI_SliderHandle.png", handle)
    # UI13: the Ending's shade over the city, darkest across the middle where the credits pass. Stretched with
    # bilinear filtering, so 4 x 128 is enough.
    shade = canvas(4, 128)
    for y in range(128):
        t = abs(y - 63.5) / 63.5
        fill(shade, 0, y, 4, 1, (0x0C, 0x08, 0x1C, round(90 + 120 * (1 - t))))
    write_png("UI_EndingShade.png", shade)
