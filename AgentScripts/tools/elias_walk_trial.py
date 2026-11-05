"""Authorized PixelLab pose trials. No writes to Unity Assets or runtime."""
import base64
import json
import pathlib
import re
import sys
from pixellab_mcp import PixelLabMcp

folder=pathlib.Path('docs/evidence/elias-walk-review')
ledger_path=folder/'generation-ledger.json'
ledger=json.loads(ledger_path.read_text(encoding='utf-8')) if ledger_path.exists() else {'phase':'Elias walk poses','characterLimit':20,'objectDebitBefore':3,'entries':[]}
client=PixelLabMcp()
mode=sys.argv[1]
if mode=='submit':
    direction=sys.argv[2]
    if direction not in ['Down','Left','Right','Up']:raise ValueError('Direction')
    if any(e['direction']==direction for e in ledger['entries']):raise RuntimeError('Trial already exists; inspect job, never auto-resubmit')
    used=sum(max(e.get('reserved',0),e.get('debit',0)) for e in ledger['entries'])
    if used+1>20:raise RuntimeError('Character budget exhausted')
    balance=client.call('get_balance',{});text='\n'.join(c.get('text','') for c in balance.get('content',[]))
    match=re.search(r'generations_remaining:\s*(\d+)',text)
    if not match or int(match.group(1))<18:raise RuntimeError('Cannot preserve17object generations plus1trial')
    facing={'Down':'south','Left':'west','Right':'east','Up':'north'}[direction]
    prompt='A seamless full walking cycle in place, fixed camera and fixed body center. Keep facing '+facing+' throughout. Left and right legs take opposite alternating steps, each foot plants and passes naturally; opposite arms swing gently. Both legs take a full turn. Subtle scarf follow-through, steady head and torso, no whole-body mirroring, turning, sliding, jumping, zooming or camera motion. Finish in the starting neutral pose for a smooth loop. Preserve the exact character identity, costume asymmetry, palette and pixel-art texture.'
    reference=folder/f'Elias-{direction}-reference.png'
    entry={'id':f'CHAR-{len(ledger["entries"])+1:03}','direction':direction,'tool':'animate_image_pixminimax','source':str(reference),'prompt':prompt,'frame_count':8,'size':[256,256],'no_background':True,'enhance_prompt':False,'reserved':1,'debit':0,'balanceBefore':int(match.group(1)),'status':'reserved','costEvidence':'Fresh MCP schema:256px 4-8frames costs1generation'}
    ledger['entries'].append(entry);ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8')
    image=base64.b64encode(reference.read_bytes()).decode()
    result=client.call('animate_image_pixminimax',{'description':prompt,'frame_count':8,'first_frame_base64':image,'last_frame_base64':image,'no_background':True,'seed':271028+len(ledger['entries']),'enhance_prompt':False,'direction':facing,'view':'low top-down','subject_description':'young brown-haired fantasy traveler Elias, red scarf, dark brown coat with gold trim, dark trousers and boots, detailed chibi pixel art','initial_pose':'standing upright in a relaxed neutral pose, facing '+facing})
    (folder/f'{entry["id"]}-submit.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
    reply='\n'.join(c.get('text','') for c in result.get('content',[]));job=re.search(r'job_id:\s*([a-f0-9-]+)',reply)
    entry['status']='submitted' if job else 'inspect-response-no-auto-retry'
    if job:entry['job_id']=job.group(1)
    ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8');print(reply)
elif mode=='get':
    entry=next(e for e in ledger['entries'] if e['direction']==sys.argv[2]);args={'job_id':entry['job_id']}
    if len(sys.argv)>3:args['index']=int(sys.argv[3])
    result=client.call('get_image',args);images=[c for c in result.get('content',[]) if c.get('type')=='image'];reply='\n'.join(c.get('text','') for c in result.get('content',[]) if c.get('type')=='text')
    (folder/f'{entry["id"]}-status.txt').write_text(reply,encoding='utf-8')
    for i,im in enumerate(images):
        idx=args.get('index',i);(folder/f'{entry["direction"]}-{idx:02}.png').write_bytes(base64.b64decode(im['data']))
    if images:
        entry.update(status='frames-received-awaiting-review',reserved=0,debit=1);ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8')
    print(reply);print('Native frames received:',len(images))
else:raise ValueError('submit or get')
