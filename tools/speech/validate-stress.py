"""Speaker-held-out calibration audit. Never modifies game weights."""
import csv
import sys
import numpy as np

with open(sys.argv[1],encoding="utf-8-sig",newline="") as source:
    rows=list(csv.DictReader(source))
features=np.array([[float(row[f'f{i}']) for i in range(6)] for row in rows])
truth=np.array([1 if row['expected']=='1' else -1 for row in rows])
speakers=np.array([row['name'][:3] for row in rows])
if len(set(speakers))!=6:
    raise ValueError('Expected six speakers')

def fit(train, columns, strength):
    x=features[train][:,columns]
    center=x.mean(axis=0)
    scale=x.std(axis=0)
    z=(x-center)/scale
    coeff=np.linalg.solve(z.T @ z + strength*np.eye(len(columns)), z.T @ truth[train])/scale
    return (features[:,columns]-center) @ coeff

def report(label, margins):
    ok=int((margins>=.16).sum())
    errors=int((margins<=-.16).sum())
    print(label, 'correct',ok,'wrong',errors,'uncertain',len(margins)-ok-errors)

out=np.zeros(len(rows))
for speaker in sorted(set(speakers)):
    test=speakers==speaker
    predictions=fit(~test,list(range(6)),10)
    timing=fit(~test,[0,4,2,5],10)
    predictions[timing*predictions<=0]=0
    out[test]=predictions[test]*truth[test]
    report(speaker,out[test])
report('All held-out predictions',out)
