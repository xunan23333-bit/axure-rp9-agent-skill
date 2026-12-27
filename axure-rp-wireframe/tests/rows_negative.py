"""Guardrails for the captured rows.html fixture."""
import copy,sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'scripts'))
from rows import convert,read
folder=Path(sys.argv[1])
src=read(folder/'spec.json')
groups=read(folder/'sources.json')
cfg=read(Path(__file__).with_name('rows.bind.json'))
def test(mode):
    doc,meta,plan=map(copy.deepcopy,(src,groups,cfg))
    ids=meta['list']['groups']['two']['ids']
    ws=doc['pages'][0]['widgets']
    member=next(w for w in ws if w['id']==ids[1])
    if mode=='input':member['type']='input'
    if mode=='style':member['color']='#ff1111'
    if mode=='moving':member['x']+=4
    if mode=='rotation':member['rotation']=15
    if mode=='event':member['events']=[{'eventType':'click'}]
    if mode=='reference':ws[-1]['events']=[{'target':member['id']}]
    if mode=='stride':meta['list']['groups']['four']['box']['y']+=3
    if mode=='caption':plan['bindings']['3']['caption']='Wrong'
    if mode=='missing':del plan['columns']['2']
    if mode=='layer':ws.insert(2,ws.pop())
    if mode=='overlap':member['width']=200
    try:convert(doc,meta,plan)
    except ValueError:return
    raise AssertionError(mode+' was accepted')
modes='input style moving rotation event reference stride caption missing layer overlap'.split()
for m in modes:test(m)
print('Rejected',len(modes),'unsafe row conversions.')
