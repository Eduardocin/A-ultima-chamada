"""Direct source-image-to-whole-cycle trial; no rig or Unity edits."""
import base64,json,pathlib,re,sys
from PIL import Image
from pixellab_mcp import PixelLabMcp

direction=sys.argv[1]
if direction not in ['Down','Left','Right','Up']:raise ValueError('Direction')
p=pathlib.Path('docs/evidence/elias-walk-review');ledger_path=p/'generation-ledger.json';ledger=json.loads(ledger_path.read_text(encoding='utf-8'))
existing=next((e for e in ledger['entries'] if e['tool']=='animate_image' and e['direction']==direction),None)
resume=len(sys.argv)>2 and sys.argv[2]=='--resume-rate-limit'
if existing and not(resume and existing['status']=='rate-limited-no-charge-confirmed'):raise RuntimeError('Existing direct trial protected; inspect instead of resubmitting')
if any(e['status']=='submitted' for e in ledger['entries']):raise RuntimeError('Free account: finish the active job before submitting another direction')
used=sum(max(e.get('reserved',0),e.get('debit',0)) for e in ledger['entries']);reserve=4
if used+reserve>20:raise RuntimeError('Not enough character budget for conservative reservation')
client=PixelLabMcp();schema=next(t for t in client.tools() if t['name']=='animate_image');(p/'direct-animation-schema.json').write_text(json.dumps(schema,indent=2),encoding='utf-8')
if '128x128 16-frame one is 4' not in schema['description']:raise RuntimeError('Price upper bound not verified')
balance=client.call('get_balance',{});reply='\n'.join(c.get('text','') for c in balance.get('content',[]));m=re.search(r'generations_remaining:\s*(\d+(?:\.\d+)?)',reply)
if not m or float(m.group(1))<17+reserve:raise RuntimeError('Object reserve must remain intact')
# Remove only empty side padding. Native character pixels and256px height stay unchanged.
reference=Image.open(p/f'Elias-{direction}-reference.png').convert('RGBA');outside=reference.getchannel('A').crop((0,0,32,256)).getbbox() or reference.getchannel('A').crop((224,0,256,256)).getbbox()
if outside:raise RuntimeError('Would clip original pixels; no resize allowed')
ref=p/f'Elias-{direction}-direct-reference.png';reference.crop((32,0,224,256)).save(ref)
facing={'Down':'toward the viewer','Up':'away from the viewer','Left':'left','Right':'right'}[direction]
action='A complete repeating walk cycle in place facing '+facing+'. Alternate left and right steps through contact and passing poses, with natural opposite arm swing. Keep the same character, asymmetric costume, steady head and body center, fixed camera and unchanged framing.'
entry=existing if existing else {'id':f'CHAR-{len(ledger["entries"])+1:03}','direction':direction,'tool':'animate_image','source':str(ref),'prompt':action,'frame_count':4,'size':[192,256],'debit':0,'costEvidence':'Cost scales with pixels;192x256x4=196608 < documented128x128x16=262144 at4generations. Reserve4 until exact response.'}
if not existing:ledger['entries'].append(entry)
else:(p/f'{entry["id"]}-rate-limit-response.json').write_bytes((p/f'{entry["id"]}-submit.json').read_bytes())
entry.update(reserved=reserve,status='reserved',balanceBefore=float(m.group(1)))
for e in ledger['entries']:
 if e['id']=='CHAR-002':e['review']='rejected: large matte fragments and contour artifacts; manual rig abandoned after user steering'
ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8')
entry['seed']=271032+int(entry['id'].split('-')[1])
result=client.call('animate_image',{'action':action,'frame_count':4,'first_frame_base64':base64.b64encode(ref.read_bytes()).decode(),'no_background':True,'seed':entry['seed']})
(p/f'{entry["id"]}-submit.json').write_text(json.dumps(result,indent=2),encoding='utf-8');text='\n'.join(c.get('text','') for c in result.get('content',[]));job=re.search(r'job_id:\s*([a-f0-9-]+)',text);cost=re.search(r'cost:\s*(\d+(?:\.\d+)?) generation',text)
entry['status']='submitted' if job else 'inspect-response-no-auto-retry'
if job:entry['job_id']=job.group(1)
if cost:entry['reserved']=float(cost.group(1));entry['quotedCost']=float(cost.group(1))
ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8');print(text)
