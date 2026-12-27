"""Extract one opt-in, fixed-height, static HTML row sequence. Reject drift."""
import copy,json,re,sys
from pathlib import Path
from rp import put,read,walk,widgets
from structure import simplify,overlap,covers

def check(ok,why):
    if not ok:raise ValueError(why)
def convert(doc,metadata,c):
    check(not set(c)-{'page','rows','id','name','columns','bindings','buttons'},'unknown recipe field')
    p=next((p for p in doc['pages'] if p['id']==c['page']),None)
    check(p is not None,'unknown page')
    groups=metadata[p['id']]['groups']
    keys=c['rows']
    check(len(keys)>=3 and len(set(keys))==len(keys),'select at least three distinct rows')
    g=[groups[name] for name in keys]
    allids=[x for row in g for x in row['ids']]
    check(len(set(allids))==len(allids) and all(row['ids'] for row in g),'empty or overlapping rows')
    refs={a['target'] for a in walk(p) if 'target' in a}
    check(not refs.intersection(allids),'row widget targeted externally')
    containers=[p['widgets']]+[s['widgets'] for w in widgets(p) for s in w.get('states',[])]
    layer=next((ws for ws in containers if any(w['id']==allids[0] for w in ws)),None)
    check(layer is not None,'unknown row ID')
    start=next(i for i,w in enumerate(layer) if w['id']==allids[0])
    items=layer[start:start+len(allids)]
    check([w['id'] for w in items]==allids,'row order, container or contiguity mismatch')
    lookup={w['id']:w for w in items}
    b=g[0]['box'];stride=g[1]['box']['y']-b['y']
    check(stride>=b['height'],'row overlap')
    first=lookup[allids[0]]
    x,y=first['x'],first['y']
    cols={int(i):name for i,name in c['columns'].items()}
    check(cols and len(set(v.lower() for v in cols.values()))==len(cols),'missing or duplicate columns')
    check(all(re.fullmatch('[A-Za-z_][A-Za-z0-9_]*',v) and v.lower() not in ('index','isfirst','islast','iseven','isodd') for v in cols.values()),'invalid column')
    samples=[]
    for j,row in enumerate(g):
        check(row['box']==dict(b,y=b['y']+j*stride),'unequal or shifted row '+keys[j])
        cells=[copy.deepcopy(lookup[i]) for i in row['ids']]
        check(cells[0]['width']==b['width'] and cells[0]['height']==b['height'] and cells[0]['type']=='shape','first widget must be a full row background')
        for w in cells:
            check(w['type'] in ('shape','text','image') and not any(w.get(k) for k in ('events','hidden','disabled','column','groupName','rotation')) and '[[' not in str(w.get('text','')),'stateful, rotated or interactive member '+w['id'])
            w['x']-=x;w['y']-=y+j*stride
            check(covers(dict(x=0,y=0,width=b['width'],height=b['height']),w),'outside row bounds')
        if c.get('buttons'):simplify(dict(id='row',widgets=cells),dict(buttons=True))
        check(not samples or len(cells)==len(samples[0]),'different widget count')
        samples.append(cells)
    check(all(0<=i<len(samples[0]) and samples[0][i]['type']=='text' for i in cols),'column must select a text slot')
    data=[[row[i]['text'] for i in cols] for row in samples]
    template=copy.deepcopy(samples[0])
    for i,w in enumerate(template):
        skip={'name','id'}
        if i in cols:skip.update(('text','width'))
        def signature(a):return {k:v for k,v in a.items() if k not in skip}
        check(all(signature(row[i])==signature(w) for row in samples),'layout, style or undeclared value differs at slot '+str(i))
        w['id']=c['id']+'_slot'+str(i)
        w['name']=w['name'].split(' · u')[0] if w.get('text') else 'Layer '+str(i)
        if i in cols:
            check(all(not row[i].get(k) for row in samples for k in ('fill','stroke','center')),'column needs a plain left-aligned label')
            w.update(column=cols[i],text=cols[i],name=cols[i],width=max(row[i]['width'] for row in samples))
    for i in cols:
        check(not any(overlap(template[i],a) for j,a in enumerate(template) if j not in (0,i)),'expanded column overlaps another cell')
    for key,rule in c.get('bindings',{}).items():
        i=int(key)
        check(0<=i<len(template) and set(rule)=={'caption','events'} and rule['caption'] and template[i].get('text')==rule['caption'] and i not in cols,'action label mismatch')
        check(isinstance(rule['events'],list) and rule['events'],'empty event mapping')
        for token in re.findall(r'Item\.([A-Za-z0-9_]+)',json.dumps(rule['events'])):
            check(token in cols.values(),'unknown row column '+token)
        template[i]['events']=copy.deepcopy(rule['events'])
        for a in walk(template[i]['events']):
            if str(a.get('target','')).startswith('@'):
                targets=groups[a['target'][1:]]['ids']
                check(len(targets)==1 and targets[0] not in allids,'ambiguous external target')
                a['target']=targets[0]
    r=dict(type='repeater',id=c['id'],name=c['name'],x=x,y=y,width=b['width'],height=b['height'],rowGap=stride-b['height'],columns=list(cols.values()),rows=data,widgets=template)
    layer[start:start+len(allids)]=[r]
    ids=[w['id'] for w in widgets(p)]
    check(len(ids)==len(set(ids)),'duplicate widget ID')
    return r
if __name__=='__main__':
    try:
        folder=Path(sys.argv[1]);out=folder/sys.argv[3]
        check(out.parent.resolve()==folder.resolve() and out.suffix=='.json','choose a fresh sibling JSON name')
        doc=read(folder/'spec.json')
        r=convert(doc,read(folder/'sources.json'),read(sys.argv[2]))
        put(out,doc)
        print(len(r['rows']),'records;',len(r['widgets']),'template widgets;',r['columns'])
    except (KeyError,ValueError,TypeError,OSError,IndexError) as e:sys.exit('rows: '+str(e)[:240])
