"""Copy native approved sprites unchanged and record head/feet anchor measurements."""
import hashlib
import json
import pathlib
import shutil
from PIL import Image

source = pathlib.Path('docs/evidence/elias-walk-review')
destination = pathlib.Path('Assets/Art/Characters/Elias/GeneratedWalk')
destination.mkdir(parents=True, exist_ok=True)
records = []
for trial, direction in [('CHAR-003', 'Down'), ('CHAR-004', 'Left'),
                         ('CHAR-005', 'Right'), ('CHAR-006', 'Up')]:
    for frame in range(5):
        original = source / trial / f'frame-{frame:02}.png'
        suffix = 'Idle' if frame == 0 else f'{frame:02}'
        target = destination / f'{direction}-{suffix}.png'
        if target.exists() and target.read_bytes() != original.read_bytes():
            raise RuntimeError('Refusing to overwrite different image: ' + str(target))
        shutil.copyfile(original, target)
        image = Image.open(original).convert('RGBA')
        alpha = image.getchannel('A').point(lambda a: 255 if a >= 128 else 0)
        bounds = alpha.getbbox()
        head = alpha.crop((0, 0, image.width, 100)).getbbox()
        # Center the head rather than the scarf/arms; feet are two pixels above lowest solid pixel.
        pivot = [(head[0] + head[2]) / 2 / image.width, (image.height - bounds[3] + 2) / image.height]
        records.append({'source': original.as_posix(), 'asset': target.as_posix(), 'direction': direction,
                        'frame': frame, 'sha256': hashlib.sha256(target.read_bytes()).hexdigest(),
                        'bounds': list(bounds), 'headBounds': list(head), 'pivot': pivot, 'pixelsPerUnit': 256})
pathlib.Path('docs/evidence/elias-walk-integration/import-manifest.json').write_text(
    json.dumps(records, indent=2), encoding='utf-8')
print('20 native PNGs copied; pixels unchanged; import pivots recorded.')
