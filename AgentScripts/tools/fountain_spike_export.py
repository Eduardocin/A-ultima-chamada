"""Export captured Play Mode frames; never edits source art or Unity assets."""
import hashlib
import json
import sys
from pathlib import Path

from PIL import Image, ImageChops

output = Path("docs/evidence/fountain-water-spike")
for label in sys.argv[1:]:
    paths = sorted(Path("Logs/FountainWaterSpike", "frames-" + label).glob("frame-*.png"))
    assert len(paths) == 72, (label, len(paths))
    recording = json.loads((output / ("recording-" + label + ".json")).read_text(encoding="utf-8"))
    assert recording["status"] == "completed"
    frames = [Image.open(path).convert("RGB") for path in paths]
    palette_source = Image.new("RGB", (960, 1620))
    for row, index in enumerate((0, 24, 48)):
        palette_source.paste(frames[index], (0, 540 * row))
    palette = palette_source.quantize(colors=256)
    quantized = [frame.quantize(palette=palette, dither=Image.Dither.NONE) for frame in frames]
    path = output / ("comparison-" + label + ".gif")
    quantized[0].save(path, save_all=True, append_images=quantized[1:],
                      duration=[90 if i % 3 == 2 else 80 for i in range(72)],
                      loop=0, optimize=False, disposal=2)
    frames[35].save(output / (label + ".png"))
    diff = ImageChops.difference(frames[0], frames[35])
    left = diff.crop((0, 0, 480, 540)).getbbox()
    right = diff.crop((480, 0, 960, 540)).getbbox()
    assert left is None and right is not None
    with Image.open(path) as gif:
        assert gif.n_frames == 72
        duration = 0
        for index in range(gif.n_frames):
            gif.seek(index)
            duration += gif.info["duration"]
        assert duration == 6000
    report = {"recording": recording, "staticLeftDifferenceBbox": left,
              "animatedRightDifferenceBbox": right, "durationMs": duration,
              "gif": str(path), "sha256": hashlib.sha256(path.read_bytes()).hexdigest()}
    (output / ("export-" + label + ".json")).write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(label, "72 frames, 6000 ms; static left unchanged; right moves")
