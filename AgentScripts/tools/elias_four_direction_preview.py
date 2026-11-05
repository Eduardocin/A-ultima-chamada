"""Assemble unmodified native frames for review; no generation or Unity import."""
import json
from pathlib import Path
from PIL import Image, ImageDraw

root = Path('docs/evidence/elias-walk-review')
directions = [('CHAR-003', 'Frente'), ('CHAR-006', 'Costas'),
              ('CHAR-004', 'Esquerda'), ('CHAR-005', 'Direita')]
canvases = []
for frame in range(1, 5):
    canvas = Image.new('RGB', (384, 576), (37, 41, 44))
    draw = ImageDraw.Draw(canvas)
    for cell, (trial, label) in enumerate(directions):
        x, y = cell % 2 * 192, cell // 2 * 288
        native = Image.open(root / trial / f'frame-{frame:02}.png').convert('RGBA')
        assert native.size == (192, 256)
        canvas.paste(native, (x, y + 28), native)
        draw.text((x + 12, y + 8), label, fill='white')
    canvases.append(canvas)

# GIF stores centiseconds: alternate 120/130ms to average exactly 8fps.
for name, duration in [('four-directions.gif', [120, 130, 120, 130]), ('four-directions-slow.gif', 250)]:
    canvases[0].save(root / name, save_all=True, append_images=canvases[1:],
                     duration=duration, loop=0, disposal=2, optimize=False)
for trial, _ in directions:
    frames = []
    for index in range(1, 5):
        native = Image.open(root / trial / f'frame-{index:02}.png').convert('RGBA')
        background = Image.new('RGB', native.size, (37, 41, 44))
        background.paste(native, (0, 0), native)
        frames.append(background)
    frames[0].save(root / trial / 'walk-loop.gif', save_all=True,
                   append_images=frames[1:], duration=[120, 130, 120, 130], loop=0,
                   disposal=2, optimize=False)

checks = []
for name in ['four-directions.gif', 'four-directions-slow.gif']:
    gif = Image.open(root / name)
    assert gif.n_frames == 4
    durations = []
    for index in range(gif.n_frames):
        gif.seek(index)
        durations.append(gif.info['duration'])
    checks.append({'file': name, 'frames': gif.n_frames, 'size': list(gif.size),
                   'durationMs': durations, 'loop': gif.info['loop'],
                   'sourceIndices': [1, 2, 3, 4], 'resized': False})
(root / 'preview-validation.json').write_text(json.dumps(checks, indent=2), encoding='utf-8')
print(json.dumps(checks))
