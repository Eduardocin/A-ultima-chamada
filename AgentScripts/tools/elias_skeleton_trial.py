"""One controlled Down walk trial; pose preview only, no Unity imports."""
import base64
import copy
import json
import math
import pathlib
import re
from pixellab_mcp import PixelLabMcp

p=pathlib.Path('docs/evidence/elias-walk-review')
ledger_path=p/'generation-ledger.json';ledger=json.loads(ledger_path.read_text(encoding='utf-8'))
if any(e['tool']=='animate_with_skeleton_v3' for e in ledger['entries']):raise RuntimeError('Existing skeleton trial preserved; inspect its job')
if sum(max(e.get('reserved',0),e.get('debit',0)) for e in ledger['entries'])+3>20:raise RuntimeError('Character budget')
client=PixelLabMcp();schema=next(t for t in client.tools() if t['name']=='animate_with_skeleton_v3')
if '4 to 14 = 3' not in schema['description']:raise RuntimeError('Cost not confirmed')
(p/'skeleton-schema.json').write_text(json.dumps(schema,indent=2),encoding='utf-8')
balance=client.call('get_balance',{});text='\n'.join(c.get('text','') for c in balance.get('content',[]));match=re.search(r'generations_remaining:\s*(\d+)',text)
if not match or int(match.group(1))<20:raise RuntimeError('Cannot preserve17objects+3trial')

# Anatomical LEFT/RIGHT, measured on the reference at native256px. No image rescale.
xy={'NOSE':(130,116),'NECK':(129,139),'RIGHT SHOULDER':(101,145),'RIGHT ELBOW':(94,173),'RIGHT ARM':(98,193),
    'LEFT SHOULDER':(156,145),'LEFT ELBOW':(163,174),'LEFT ARM':(160,193),'RIGHT HIP':(116,201),'RIGHT KNEE':(115,223),'RIGHT LEG':(116,241),
    'LEFT HIP':(142,201),'LEFT KNEE':(143,226),'LEFT LEG':(143,250),'RIGHT EYE':(113,104),'LEFT EYE':(146,104),'RIGHT EAR':(95,108),'LEFT EAR':(160,108)}
def pose(points,phase=None):
    joints=[]
    for label,(x,y) in points.items():
        z=20
        if phase is not None and any(v in label for v in ['ELBOW','ARM','KNEE','LEG']):
            swing=math.sin(phase+(0 if label.startswith('RIGHT') else math.pi));z=24 if (swing>0 if ('KNEE' in label or 'LEG' in label) else swing<0) else 12
        joints.append({'label':label,'x':round(x/256,6),'y':round(y/256,6),'z_index':z})
    return joints
initial=pose(xy);keypoints=[]
for frame in range(8):
    phase=-math.pi/2+frame*math.pi/4;q=copy.deepcopy(xy)
    for side,base_x in [('RIGHT',116),('LEFT',143)]:
        angle=phase+(0 if side=='RIGHT' else math.pi);s=math.sin(angle);lift=max(0,math.cos(angle))
        q[side+' KNEE']=(base_x-1,223+4*s-3*lift);q[side+' LEG']=(base_x+1.5*math.cos(angle),243+8*s-5*lift)
        q[side+' ELBOW']=(94 if side=='RIGHT' else 163,174-4*s);q[side+' ARM']=(98-2*s if side=='RIGHT' else 160+2*s,193-8*s)
    keypoints.append(pose(q,phase))
(p/'Down-skeleton-poses.json').write_text(json.dumps({'first_frame_keypoints':initial,'keypoints':keypoints,'source':'manual native256px landmarks; opposite gait phases; no whole-body mirror'},indent=2),encoding='utf-8')
entry={'id':'CHAR-002','direction':'Down','tool':'animate_with_skeleton_v3','source':str(p/'Elias-Down-reference.png'),'poseFile':'Down-skeleton-poses.json','frame_count':8,'size':[256,256],'reserved':3,'debit':0,'balanceBefore':int(match.group(1)),'status':'reserved','reason':'CHAR001 rejected for contour trails/matte fragments and design drift','costEvidence':'Fresh MCP schema4to14frames=3generations'}
ledger['entries'][0]['review']='rejected: contour trails, detached matte fragments, shape drift';ledger['entries'].append(entry);ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8')
result=client.call('animate_with_skeleton_v3',{'description':'Elias, a young brown-haired traveler with an asymmetric dark brown coat with gold trim, red scarf, dark trousers and brown boots, original detailed chibi pixel art, exact same hairstyle, face, colors and costume','action':'walk in place','direction':'south','first_frame_base64':base64.b64encode((p/'Elias-Down-reference.png').read_bytes()).decode(),'first_frame_keypoints':initial,'keypoints':keypoints,'view':'low top-down','template_id':'mannequin','no_background':True,'seed':271030})
(p/'CHAR-002-submit.json').write_text(json.dumps(result,indent=2),encoding='utf-8');reply='\n'.join(c.get('text','') for c in result.get('content',[]));job=re.search(r'job_id:\s*([a-f0-9-]+)',reply)
entry['status']='submitted' if job else 'inspect-response-no-auto-retry'
if job:entry['job_id']=job.group(1)
ledger_path.write_text(json.dumps(ledger,ensure_ascii=False,indent=2),encoding='utf-8');print(reply)
