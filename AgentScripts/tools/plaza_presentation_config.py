"""Package approved presentation pairs for the permanent Editor tool. No images generated."""
import json
from pathlib import Path

pairs = []
objects = json.loads(Path('docs/aurora-terrain-v2-object-states.json').read_text(encoding='utf-8'))
for pair in objects['pairs']:
    pairs.append({'before': pair['Before'], 'after': pair['After']})
slices = json.loads(Path('docs/plaza-buildings-slices.json').read_text(encoding='utf-8'))['slices']
by_id = {s['id']: s for s in slices}
for item in slices:
    if item['state'] == 'Before' and item['decision'] == 'accepted':
        partner = by_id[item['pair']]
        assert partner['decision'] == 'accepted'
        pairs.append({'before': item['destination'], 'after': partner['destination']})
pairs.append({'before': 'Assets/Art/Environment/AuroraTerrainV2/Before/Shrubs/Shrub_00.png',
              'after': 'Assets/Art/Environment/AuroraTerrainV2/After/Shrubs/Shrub_00.png'})
tints = json.loads(Path('docs/aurora-ground-hierarchy-layout.json').read_text(encoding='utf-8'))['tints']
config = {'pairs': pairs, 'tints': [{'before': tints['Before'][k], 'after': tints['After'][k]}
                                   for k in tints['Before']]}
for pair in pairs:
    assert Path(pair['before']).is_file() and Path(pair['after']).is_file()
output = Path('Assets/Editor/Aurora/PlazaPresentationPairs.json')
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(config, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
print(f'Packaged {len(pairs)} approved sprite pairs and {len(config["tints"])} tint pairs; existing assets unchanged.')
