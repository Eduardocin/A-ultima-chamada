"""Export Editor-rendered evidence, without changing any game asset."""
import hashlib
import json
import sys
from pathlib import Path
from PIL import Image, ImageChops

output = Path("docs/evidence/fountain-water")
for label in sys.argv[1:]:
    recording = json.loads((output / f"recording-{label}.json").read_text(encoding="utf-8-sig"))
    assert recording["status"] == "completed" and recording["frames"] == 72
    assert recording["lastFrame"] > recording["firstFrame"] and not recording["errors"]
    paths = sorted(Path(recording["frameDirectory"]).glob("frame-*.png"))
    assert len(paths) == 72
    frames = [Image.open(p).convert("RGB") for p in paths]
    palette_source = Image.new("RGB", (960, 1620))
    for row, index in enumerate((0, 24, 48)):
        palette_source.paste(frames[index], (0, 540 * row))
    palette = palette_source.quantize(colors=256)
    quantized = [frame.quantize(palette=palette, dither=Image.Dither.NONE) for frame in frames]
    path = output / f"plaza-{label}.gif"
    quantized[0].save(path, save_all=True, append_images=quantized[1:],
                      duration=[90 if i % 3 == 2 else 80 for i in range(72)],
                      loop=0, optimize=False, disposal=2)
    frames[35].save(output / f"plaza-{label}.png")
    motion = ImageChops.difference(frames[0], frames[35]).getbbox()
    static = Image.open(output / f"static-{label}.png").convert("RGB")
    effect = ImageChops.difference(static, frames[35]).getbbox()
    assert motion is not None and effect is not None
    with Image.open(path) as gif:
        count = gif.n_frames
        assert count > 1
        duration = 0
        for i in range(count):
            gif.seek(i)
            duration += gif.info["duration"]
        assert duration == 6000
    report = {"recording": recording, "motionBbox": motion, "effectBbox": effect,
              "gifFrames": count, "durationMs": duration, "gif": str(path),
              "sha256": hashlib.sha256(path.read_bytes()).hexdigest()}
    (output / f"export-{label}.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(label, f"{count} frames, {duration}ms; advancing game frames and visible localized water changes")
