# UI10: the approved soundtracks of the two videos: project sounds and synthesis only, deterministic, no third-party
# audio. Run by convert_videos.sh: generate_video_soundtracks.py <repo> <out dir> (needs numpy, scipy, soundfile).
import sys,numpy as np,soundfile as sf
from scipy.signal import butter,sosfilt,fftconvolve,resample
R=44100; REPO,OUT=sys.argv[1:3]
rng=np.random.default_rng(7)
def load(p):
    x,r=sf.read(f'{REPO}/Assets/Audio/{p}.wav'); assert r==R; return x
def filt(x,kind,f): return sosfilt(butter(2,f,kind,fs=R,output='sos'),x,axis=0)
def env(n,pts):
    t=np.arange(n)/R; return np.interp(t,[p[0] for p in pts],[p[1] for p in pts])
def loop(x,sec,off=0):
    n=int(sec*R); return np.resize(np.roll(x,-int(off*R)),n)
class Mix:
    def __init__(s,sec): s.n=int(sec*R); s.dry=np.zeros((s.n,2)); s.wet=np.zeros((s.n,2))
    def add(s,x,at=0,g=1,pan=0,rev=0):
        if x.ndim==1:
            a=(pan+1)*np.pi/4; x=np.stack([x*np.cos(a),x*np.sin(a)],1)*1.0
        i=int(at*R); m=min(len(x),s.n-i)
        if m<=0: return
        s.dry[i:i+m]+=g*x[:m]; s.wet[i:i+m]+=g*rev*x[:m]
    def out(s,tail=2.2):
        n=int(tail*R); ir=np.random.default_rng(3).standard_normal((n,2))*np.exp(-6.9*np.arange(n)/n)[:,None]
        ir=filt(filt(ir,'low',4500),'high',180); ir/=np.sqrt((ir**2).sum(0))
        return s.dry+np.stack([fftconvolve(s.wet[:,c],ir[:,c])[:s.n] for c in (0,1)],1)
def note(f,dur,att=.01,rel=.6,parts=((1,1),(2,.3),(3,.1)),decay=0):
    n=int((dur+rel)*R); t=np.arange(n)/R
    e=np.minimum(1,t/att)*np.where(t<dur,1,np.exp(-5*(t-dur)/rel))*np.exp(-decay*t)
    return e*sum(a*np.sin(2*np.pi*f*r*t) for r,a in parts)
PIANO=((1,1),(2,.42),(3,.16),(4,.07),(5.02,.03)); PAD=((1,1),(2,.18),(3,.06),(1.004,.6)); VOICE=((1,1),(2,.35),(3,.15))
def piano(f,v=1): return v*note(f,.02,.006,2.6,PIANO,1.4)
def murmur(sec,voices=34):
    """Crowd: overlapping synthetic syllables (harmonics shaped by two formants). No words."""
    n=int(sec*R); b=np.zeros((n,2)); g=np.random.default_rng(11)
    for v in range(voices):
        f0=g.uniform(95,245); pan=g.uniform(-.9,.9); lv=g.uniform(.3,1)
        a=(pan+1)*np.pi/4; t0=g.uniform(0,1.5)
        while t0<sec:
            for _ in range(g.integers(3,10)):
                d=g.uniform(.1,.22); m=int(d*R); t=np.arange(m)/R
                f=f0*g.uniform(.88,1.18); gl=g.uniform(-.12,.06)
                F1,F2=g.uniform(320,780),g.uniform(950,2100); ph=2*np.pi*f*(t+gl*t*t/(2*d))
                x=np.zeros(m)
                for k in range(1,14):
                    h=k*f; x+=(np.exp(-((h-F1)/170)**2)+.5*np.exp(-((h-F2)/260)**2)+.04)*np.sin(k*ph)
                x*=np.sin(np.pi*t/d)**.7*lv; i=int(t0*R)
                if i+m<n: b[i:i+m,0]+=x*np.cos(a); b[i:i+m,1]+=x*np.sin(a)
                t0+=d*g.uniform(.85,1.1)
            t0+=g.uniform(.2,1.6)
    b=filt(filt(b,'low',1900),'high',140); return b/np.sqrt((b**2).mean())
def bird(g):
    out=[]
    for _ in range(g.integers(2,6)):
        d=g.uniform(.05,.12); t=np.arange(int(d*R))/R; f=g.uniform(2500,3900); s=g.uniform(-900,1300)
        out+=[np.sin(2*np.pi*(f*t+s*t*t/(2*d)+18*np.sin(2*np.pi*28*t)/28))*np.sin(np.pi*t/d)**2,np.zeros(int(g.uniform(.03,.11)*R))]
    return np.concatenate(out)
def birds(m,t0,t1,k,g,seed):
    r=np.random.default_rng(seed)
    for _ in range(k): m.add(bird(r),r.uniform(t0,t1),g*r.uniform(.4,1),r.uniform(-.8,.8),1.2)
STEP=[load('SFX/SFX_step_1'),load('SFX/SFX_step_2')]
WIND=load('Ambience/AMB_plaza'); REC=load('Ambience/AMB_plaza_recovered'); FOUNT=filt(REC-WIND,'low',3500)
TOWER=load('Ambience/AMB_tower'); BELL=load('SFX/SFX_bell_toll'); GRAM=load('Music/MUS_cafe_gramophone')
BELL=BELL*env(len(BELL),[(0,1),(4.2,1),(4.49,0)])
def rs(x,ratio): return resample(x,int(len(x)/ratio))
def stereo(x,d=.011): k=int(d*R); return np.stack([x,np.roll(x,k)],1)
C,D,E,F,G,A,B=261.63,293.66,329.63,349.23,392.,440.,493.88
CH={'C':[C,E,G],'F':[F/2*1,A/2,C],'G':[G/2,B/2,D],'Am':[A/2,C,E],'Em':[E/2,G/2,B/2]}
ROOT={'C':C/2,'F':F/4,'G':G/4,'Am':A/4,'Em':E/4}

def intro(sec):
    m=Mix(sec)
    # 0-5.9 busy street: crowd, steps, a little warm air; still heard, lower, under the bell
    cr=murmur(14); m.add(cr*env(len(cr),[(0,0),(1.2,1),(5.1,1),(6.2,.32),(11.5,.28),(13.5,0)])[:,None],0,.052,0,.35)
    r=np.random.default_rng(5); t=.3
    while t<12.5:
        m.add(STEP[r.integers(2)],t,(.16 if t<5.6 else .05)*r.uniform(.4,1),r.uniform(-.8,.8),.3); t+=r.uniform(.13,.34)
    birds(m,5.8,12.5,6,.022,8)
    # 5.6 the clean bell, twice: call and answer
    m.add(BELL,5.7,.85,0,.45); m.add(BELL,9.3,.5,0,.5)
    # fountain + air from the square to the last fountain shot
    fo=loop(FOUNT,13.5); m.add(stereo(fo*env(len(fo),[(0,0),(.9,.8),(3.8,.8),(4.8,.15),(7.8,.15),(8.8,1.1),(11.8,1),(12.9,0)])),12.1,.24)
    wn=loop(WIND,20); m.add(stereo(wn*env(len(wn),[(0,0),(2,1),(17,.8),(20,0)])),11,.10)
    # cup and room tone inside the cafe
    for at,f in ((17.6,2900),(18.9,3350)): m.add(note(f,.01,.002,.25,((1,1),(1.51,.4)),9),at,.018,.4,.6)
    # 12.4-24.4 theme, the gramophone's harmony (C F F G) slow and warm; bars follow the four shots
    bars=[(12.5,'C'),(14.5,'Am'),(16.5,'F'),(18.5,'G'),(20.4,'C'),(22.4,'F')]
    for k,(at,c) in enumerate(bars):
        d=2.0
        for j,f in enumerate(CH[c]): m.add(note(f,d*.85,.7,1.3,PAD),at,.028+.004*k,(-.5,0,.5)[j],.6)
        m.add(note(ROOT[c],d*.8,.08,.8,((1,1),(2,.3))),at,.07,0,.1)
        arp=[CH[c][0],CH[c][1],CH[c][2],CH[c][1]*2]
        for s in range(4): m.add(piano(arp[s]*(1 if k<2 else 2)),at+.5*s,.05,.25,.55)
    for at,f in ((12.5,E*2),(13.5,G*2),(14.5,E*2),(16.5,C*2),(17.5,A*2),(18.5,G*2),(19.5,D*2),(20.4,E*2),(21.4,G*2),(22.4,A*2),(23.4,G*2)):
        m.add(piano(f),at,.075,-.15,.7)
    # 24.2-30.9 the gramophone itself, through the window, then swallowed by the night
    g=GRAM[:int(7.4*R)].copy(); g=filt(g,'low',3000); e=env(len(g),[(0,0),(.35,1),(5.4,1),(7.3,0)])
    m.add(g*e,24.35,.40,.18,.35)
    cr2=murmur(6.8,14); m.add(cr2*env(len(cr2),[(0,0),(1,1),(5,1),(6.7,0)])[:,None],24.1,.008,0,.6)
    # 30-35.93 top of the tower: wind and tension, cut dead by the black screen
    q=6.6; st=29.5; stop=35.93
    tw=loop(TOWER,q); n=len(tw); cut=env(n,[(0,0),(1.5,.5),(6.25,1.25),(6.43,1.1),(6.5,0),(q,0)])
    m.add(stereo(tw*cut),st,.66)
    t=np.arange(n)/R
    dr=sum(a*np.sin(2*np.pi*f*t+p) for f,a,p in ((55,1,0),(55.7,.8,1),(82.4,.5,2),(110.4,.3,.5)))
    m.add(dr*env(n,[(0,0),(2,.35),(6.43,1),(6.5,0),(q,0)]),st,.105)
    for j,f in enumerate((A,A*1.007,B,C*2,E*2,E*2*1.005)):
        x=np.sin(2*np.pi*f*t+.8*np.sin(2*np.pi*5.2*t+j))+.25*np.sin(4*np.pi*f*t)
        m.add(x*env(n,[(0,0),(1.6+.3*j,0),(6.43,1),(6.5,0),(q,0)])**1.6,st,.030,(-1)**j*.6,.15)
    for k,at in enumerate((31.6,33.0,34.2,35.1)):  # heart
        for o,v in ((0,1),(.22,.6)): m.add(note(52,.03,.008,.22,((1,1),(1.5,.4))),at+o,(.16+.04*k)*v)
    # 35.93-39.95 near silence: a thread of wind
    th=loop(WIND,4.2); m.add(th*env(len(th),[(0,0),(.5,1),(3.5,.7),(4.1,0)]),35.85,.035)
    # 40-41.05 short silence, then the flash: impact and the same bell, broken
    z=41.04
    t=np.arange(int(5.9*R))/R; b=np.random.default_rng(2).standard_normal((len(t),2))
    m.add(filt(b,'low',1500)*(np.exp(-3.2*t)*np.minimum(1,t/.004))[:,None],z,.25,0,.35)
    m.add(filt(b,'high',3000)*(np.exp(-1.1*t)*np.minimum(1,t/.02))[:,None],z,.012,0,.6)
    m.add(np.sin(2*np.pi*(38*t+30*(1-np.exp(-7*t))/7))*np.exp(-1.5*t),z,.40)
    for ratio,gv,pan in ((.944,.52,0),(.913,.42,-.5),(1.018,.30,.5),(.472,.40,0)):
        m.add(rs(BELL,ratio),z+.03,gv,pan,.5)
    m.add(rs(BELL,.891),z+2.6,.22,-.3,.8)
    x=m.out()
    x*=env(len(x),[(0,0),(.4,1),(35.93,1),(35.99,.10),(36.4,.12),(39.9,1),(39.95,0),(40.98,0),(41.03,1),(46.4,1),(47.06,0),(51.2,0),(51.21,1),(sec,1)])[:,None]
    # 47-51.2 silence; 51.2-59.2 only wind, vanishing (added dry after the gate)
    m2=Mix(sec); w=.65*loop(WIND,8.1,3)+.5*filt(loop(TOWER,8.1,2),'low',600)
    m2.add(stereo(w*env(len(w),[(0,0),(1.4,1),(4.5,.75),(7.9,0)]),.017),51.2,.50)
    return x+m2.dry

def amizade(sec):
    m=Mix(sec)
    fo=loop(FOUNT,sec); m.add(stereo(fo*env(len(fo),[(0,0),(1.6,1),(3.4,.7),(11,.55),(16,.5),(19.2,0)])),0,.28)
    wn=loop(WIND,sec); m.add(stereo(wn*env(len(wn),[(0,0),(2,1),(16,.7),(19.5,0)])),0,.16)
    birds(m,.9,18,13,.028,21)
    # bars of 2 s from 3.3 s, so every shot (3.3, 7.3, 11.3, 15.3) starts on a chord
    prog=[(3.3,'F'),(5.3,'C'),(7.3,'F'),(9.3,'G'),(11.3,'C'),(13.3,'G'),(15.3,'F'),(17.3,'C')]
    for k,(at,c) in enumerate(prog):
        lv=(.5,.55,.75,.85,1.15,1.1,.8,.6)[k]
        for j,f in enumerate(CH[c]): m.add(note(f,1.6,.5,1.2,PAD),at,.034*lv,(-.5,0,.5)[j],.6)
        m.add(note(ROOT[c],1.4,.05,.7,((1,1),(2,.3))),at,.075*lv,0,.1)
        steps=(0,1.0) if k<2 else (0,.5,1.0,1.5) if k in (6,7) else tuple(i*.25 for i in range(8))
        arp=[CH[c][0]*2,CH[c][1]*2,CH[c][2]*2,CH[c][1]*2]
        for i,s in enumerate(steps):
            if at+s<18.6: m.add(piano(arp[i%4]),at+s,.050*lv,.3,.5)
    mel=[(3.3,A),(4.3,C*2),(5.3,G),(6.3,E),(7.3,A),(7.8,C*2),(8.3,D*2),(8.8,C*2),(9.3,B),(9.8,D*2),(10.3,G*2),
         (11.3,E*2),(12.3,G*2),(12.8,E*2),(13.3,D*2),(14.3,B),(14.8,D*2),(15.3,C*2),(16.3,A),(17.3,G),(18.0,C*2)]
    for at,f in mel: m.add(piano(f),at,.13 if at<11 else .15 if at<15 else .11,-.1,.6)
    for at,f in ((11.3,G),(12.3,E*2),(13.3,G),(14.3,G)): m.add(note(f,.9,.12,.7,VOICE),at,.028,.35,.8)
    # distant steps while waiting; running, closer and closer; a stop; two friends walking away
    for i in range(7): m.add(filt(STEP[i%2],'low',900),3.9+.5*i,.14,.7,.9)
    t=7.2; i=0
    while t<11.05:
        p=(t-7.2)/3.85; x=STEP[i%2]; x=x if p>.5 else filt(x,'low',1100+2500*p)
        m.add(x,t,.12+.45*p**1.4,.8*(1-p),.55*(1-p)+.1); t+=.235; i+=1
    for k,at in enumerate((11.3,11.65)): m.add(STEP[k],at,.35-.12*k,0,.1)
    m.add(BELL,12.3,.15,.4,1.1)  # far and soft
    for i in range(6):
        v=.24*(1-i/7); m.add(STEP[0],15.5+.56*i,v,-.2,.4); m.add(STEP[1],15.72+.58*i,v*.8,.2,.4)
    x=m.out(); return x*env(len(x),[(0,0),(.3,1),(18.3,1),(19.7,0),(sec,0)])[:,None]
for name,fn,sec in (('intro',intro,59.2926),('amizade',amizade,20.0833)):
    sf.write(f'{OUT}/{name}_raw.wav',fn(sec),R,subtype='FLOAT')
