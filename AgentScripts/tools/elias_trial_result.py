"""Retrieve an existing trial by explicit id; never submits a generation."""
import base64,json,pathlib,sys,re
from pixellab_mcp import PixelLabMcp
p=pathlib.Path('docs/evidence/elias-walk-review');ledger_path=p/'generation-ledger.json';ledger=json.loads(ledger_path.read_text(encoding='utf-8'));entry=next(e for e in ledger['entries'] if e['id']==sys.argv[1]);out=p/entry['id'];out.mkdir(exist_ok=True)
args={'job_id':entry['job_id']}
if len(sys.argv)>2:args['index']=int(sys.argv[2])
r=PixelLabMcp().call('get_image',args);images=[c for c in r.get('content',[]) if c.get('type')=='image'];reply='\n'.join(c.get('text','') for c in r.get('content',[]) if c.get('type')=='text');(out/'status.txt').write_text(reply,encoding='utf-8')
for i,image in enumerate(images):(out/f'frame-{args.get("index",i):02}.png').write_bytes(base64.b64decode(image['data']))
charge=re.search(r'charged:\s*(\d+(?:\.\d+)?) generation',reply)
if charge:entry.update(debit=float(charge.group(1)),reserved=0,status='completed-awaiting-review');ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8')
print(reply);print('Native frames received:',len(images))
