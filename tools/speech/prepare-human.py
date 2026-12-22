"""Convert locally downloaded research recordings into temporary test inputs only."""
import sys, json, re, io, zipfile, math
from pathlib import Path
import soundfile as sf
import numpy as np
from scipy.signal import resample_poly

base = Path(sys.argv[1])
holdout = '--holdout' in sys.argv
fresh = '--fresh' in sys.argv
extra = '--unseen-stress' in sys.argv or fresh
transfer = '--transfer' in sys.argv
out = base/('fresh' if fresh else 'transfer' if transfer else 'unseen' if extra else 'holdout' if holdout else 'pcm')
out.mkdir(exist_ok=True)
rows=[]
def add(kind,name,src,label,start=0,end=None):
    if (extra and kind!=1) or (transfer and kind==2):return
    with sf.SoundFile(src) as audio:
        sr=audio.samplerate
        audio.seek(round(start*sr))
        a=audio.read(-1 if end is None else round(end*sr)-audio.tell())
    if a.ndim>1:a=a.mean(axis=1)
    g=math.gcd(sr,16000)
    a=resample_poly(a,16000//g,sr//g)
    sf.write(out/(name+'.wav'), np.pad(a,(1600,4800)),16000,subtype='PCM_16')
    rows.append(dict(kind=kind,name=name,label=label))
    if transfer and kind==0:
        rows[-1].update(source=name.rsplit('-',1)[0],ms=round(end*1000)+100)

scores=json.loads((base/'scores.json').read_text())
if '--fresh-phones' in sys.argv:
    import tarfile
    out=base/'fresh-phones'
    out.mkdir(exist_ok=True)
    used={row[0] for file in ('control.json','phones.json')
          for row in json.loads(Path(__file__).with_name(file).read_text())}
    # Fixed archive prefix. No selection based on classifier output.
    candidates=[]
    with tarfile.open(base/'ocean.tar.gz','r|*') as archive:
        count=0
        for entry in archive:
            if not entry.isfile() or not entry.name.lower().endswith('.wav'):continue
            count+=1
            name=Path(entry.name).stem
            if name not in used:
                last=scores[name]['words'][-1]
                phone=last['phones'][-1]
                if phone in ('S','N','M','L','R','NG') and last['phones-accuracy'][-1]==2:
                    candidates.append((name+'-'+last['text'],phone,archive.extractfile(entry).read()))
            if count==1000:break
    assert count==1000
    positives=sum(phone=='S' for _,phone,_ in candidates)
    assert positives>0
    controls=0
    for name,phone,audio in candidates:
        if phone!='S':
            if controls>=positives:continue
            controls+=1
        add(2,name,io.BytesIO(audio),1 if phone=='S' else -1)
    assert controls==positives
    (out/'test.json').write_text(json.dumps(rows))
    sys.exit()
manifest=Path(__file__).parent/('control.json' if holdout else 'phones.json')
for name,label,word in json.loads(manifest.read_text()):
    final=scores[name]['words'][-1]
    assert final['text']==word
    if label:
        assert final['phones'][-1]=='S' and final['phones-accuracy'][-1]==2
    elif holdout:
        assert final['phones'][-1] in ('N','M','L','R','NG')
    else:
        assert final['phones'][-1]=='S' and final['phones-accuracy'][-1]<.5
    add(2,name+'-'+word,base/(name+'.wav'),1 if label else -1)
for grid in sorted((base/'mit').glob('*/*-ans.TextGrid')):
    if transfer:
        # First ToBI tier only. Exclude the last boundary already used by the previous tests.
        tier=grid.read_text().split('item [2]')[0]
        marks=re.findall(r'time = ([.\d]+)\s+mark = "([^"]*%)"',tier)
        start=0
        name=grid.name.split('-ans')[0]
        for i,(t,label) in enumerate(marks[:-1]):
            if label in ('H-H%','L-L%') and float(t)-start>=.30:
                add(0,f'{name}-{i}',grid.with_name(name+'.wav'),1 if label=='H-H%' else -1,start,float(t))
            start=float(t)
        continue
    tags=re.findall(r'mark = "([^"]*%)"',grid.read_text())
    # A high final boundary need not be a simple rise. Limit to one simple H-H% or L-L%.
    if not tags or tags[-1] not in ('H-H%','L-L%') or (len(tags)>1)!=holdout:continue
    name=grid.name.split('-ans')[0]
    add(0,name,grid.with_name(name+'.wav'),1 if tags[-1]=='H-H%' else -1)
for archive in sorted(base.glob('*stress.zip')):
    with zipfile.ZipFile(archive) as z:
        for f in z.namelist():
            ids='01|04|08|11|13|15' if extra else '07|10|12|26|28|42' if holdout else '27|29|30|33|34|38'
            if transfer:ids='06|09|14|18|20|21|22|25|36|44'
            if fresh:ids='05|19|23|32|35|39|43|47|49|50'
            m=re.fullmatch(r'([FM]\d\d)_stress('+ids+r')_word([12]).wav',Path(f).name)
            if m:add(1,Path(f).stem,io.BytesIO(z.read(f)),int(m[3]))
if not rows or (not extra and not transfer and len(rows)!=(98 if holdout else 111)):
    raise ValueError('Unexpected corpus size. Check source versions and missing recordings.')
(out/'test.json').write_text(json.dumps(rows))
