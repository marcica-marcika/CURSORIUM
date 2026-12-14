# One copy of the geometry; colours that differ between palettes become slots.
import json
raw=json.load(open('raw.json'));F=['hand','fold','float','eclipse','edge'];R='Normal Link Text Busy Working Help Precision Move Unavailable Vertical Horizontal DiagonalNWSE DiagonalNESW Handwriting Alternate'.split()
slots=[];idx={}
def sl(v):
    t=tuple(v)
    if t not in idx:idx[t]=len(slots);slots.append(list(v))
    return idx[t]
def br(vs):
    if vs[0] is None:return None
    if isinstance(vs[0],str):return sl(vs)
    return [sl([v[i] for v in vs]) if isinstance(x,str) else x for i,x in enumerate(vs[0])]
art=[]
for f in F:
    row=[]
    for r in R:
        per=raw[f+'/'+r];n=len(per[0]);assert all(len(p)==n for p in per)
        row.append([[per[0][i][0],br([p[i][1] for p in per]),None if per[0][i][2] is None else [br([p[i][2][0] for p in per]),*per[0][i][2][1:]],per[0][i][3]] for i in range(n)])
    art.append(row)
s=json.dumps(dict(c=slots,a=art),separators=(',',':'));open('art.json','w').write(s);print(len(s),len(slots))
