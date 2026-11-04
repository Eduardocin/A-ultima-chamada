"""Read-only central-route schematic; no scene or asset modifications."""
import json, math
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
folder=Path('docs/evidence/village-route-borders')
r=json.loads((folder/'audit.json').read_text(encoding='utf-8'))
cells={(c['x'],c['y']):c['kind'] for c in r['cells']}
walk={p for p,k in cells.items() if k in ('path','court','ring')}
# Selected intervals only: no peripheral enclosure, no new pavement.
vertical=[(-3,(-16,-13)),(-3,(-10,-8)),(3,(-15,-12.5)),(3,(-10,-8)),(-3,(8,10)),(-3,(12,14)),(3,(9,11)),(3,(13,14.5))]
horizontal=[(-2,(-15,-12)),(-2,(-10,-7.5)),(2,(-13,-10.5)),(2,(-9,-7.5)),(2,(8,11)),(2,(14,17)),(-2,(8,10)),(-2,(12.5,15))]
edges=[]
for x,y in sorted(walk):
 if cells[x,y]!='path':continue
 for dx,dy in [(1,0),(-1,0),(0,1),(0,-1)]:
  if (x+dx,y+dy) in walk:continue
  a,b=((x+1,y),(x+1,y+1)) if dx==1 else ((x,y),(x,y+1)) if dx==-1 else ((x,y+1),(x+1,y+1)) if dy==1 else ((x,y),(x+1,y))
  mx,my=(a[0]+b[0])/2,(a[1]+b[1])/2
  selected=any(abs(mx-axis)<.1 and lo<=my<=hi for axis,(lo,hi) in vertical) if dx else any(abs(my-axis)<.1 and lo<=mx<=hi for axis,(lo,hi) in horizontal)
  if selected:edges.append({'a':a,'b':b,'outward':[dx,dy]})
proposal={'status':'central-only schematic, awaiting design approval','supersedes':'Withdraws the previous all-route enclosure and250-cell access expansion','floorChanges':[],'scope':'Selected central north/south/east/west path borders only; wide side openings; gardens and peripheral paths stay open','edges':edges,'note':'Exact footprints/plant groups require Editor validation; this image marks zones, not final object counts.'}
(folder/'proposal.json').write_text(json.dumps(proposal,ensure_ascii=False,indent=2),encoding='utf-8')
scale=18;ox=80;oy=90;xy=lambda x,y:(ox+(x+32)*scale,oy+(24-y)*scale)
im=Image.new('RGB',(1320,1080),(29,34,37));d=ImageDraw.Draw(im);f=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',19);small=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',14)
colors={'periphery':(101,98,98),'path':(237,219,180),'court':(211,183,140),'ring':(155,128,118),'green':(75,112,71),'unknown':(220,30,80)}
for (x,y),k in cells.items():
 a,b=xy(x,y+1);d.rectangle((a,b,a+scale,b+scale),fill=colors[k])
for s in r['sprites']:
 if s['path'].endswith('/Storefront'):
  b=s['bounds'];d.rectangle((*xy(b[0],b[3]),*xy(b[2],b[1])),fill=(66,64,63),outline=(200,180,150),width=2)
for i,e in enumerate(edges):
 a,b=e['a'],e['b'];dx,dy=e['outward'];mx,my=(a[0]+b[0])/2,(a[1]+b[1])/2
 for j in [0,1,2]:
  u,v=mx+dx*(.9+j*.35),my+dy*(.9+j*.35);px,py=xy(u,v);d.ellipse((px-7,py-7,px+7,py+7),fill=(65,129,73));d.ellipse((px-2,py-2,px+2,py+2),fill=[(244,174,191),(250,229,181),(226,230,217)][(i+j)%3])
 d.line([xy(a[0]+dx*.5,a[1]+dy*.5),xy(b[0]+dx*.5,b[1]+dy*.5)],fill=(201,170,133),width=6)
 if i%3==0:
  px,py=xy(mx+dx*.65,my+dy*.65);d.ellipse((px-8,py-7,px+8,py+7),fill=(172,112,69),outline=(230,185,130),width=2)
for label,x,y in [('Jardim aberto',-24,13),('Comercio aberto',20,13),('Fonte',0,0),('Recanto aberto',-23,-13),('Estar aberto',20,-13)]:
 a,b=xy(x,y);d.text((a-40,b-7),label,font=small,fill='white',stroke_width=2,stroke_fill=(30,35,35))
d.text((80,16),'PROPOSTA REVISADA: ornamento em trechos dos caminhos centrais',font=f,fill='white');d.text((80,43),'Sem cercar a praca. Sem ampliar ou mudar as cores do piso.',font=small,fill=(210,210,210))
for y,label,color in [(990,'Pedra + vasos: pequenas barreiras fisicas nos trechos marcados',(201,170,133)),(1016,'Flores: preenchimento lateral; aberturas entre os conjuntos',(65,129,73)),(1042,'Esquema de distribuicao, ainda nao aplicado ao Unity',(237,219,180))]:
 d.rectangle((80,y,102,y+18),fill=color);d.text((116,y-1),label,font=small,fill='white')
im.save(folder/'route-border-proposal.png')
print('Central-only proposal:',len(edges),'selected boundary units; zero pavement changes.')
