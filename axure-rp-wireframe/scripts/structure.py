"""Audit and simplify captured RP layouts. Preserve the source and referenced IDs."""
import argparse,json,re,sys
from collections import Counter
from pathlib import Path
from rp import read,put,widgets,walk,compact

def rect(w):
    return w['x'],w['y'],w['x']+w['width'],w['y']+w['height']
def overlap(a,b):
    l,t,r,d=rect(a);x,y,u,v=rect(b)
    return l<u and x<r and t<v and y<d
def covers(a,b):
    l,t,r,d=rect(a);x,y,u,v=rect(b)
    return l<=x and t<=y and r>=u and d>=v
def solid(a):
    return a['type']=='shape' and a.get('shape','Rectangle')=='Rectangle' and not any(a.get(k) for k in ('hidden','radius','rotation','text','column','events','disabled')) and bool(re.fullmatch('#[0-9a-fA-F]{6}',a.get('fill') or ''))
def canonical(w):
    return json.dumps({k:v for k,v in w.items() if k not in ('id','name')},ensure_ascii=False,sort_keys=True)
def simplify(page,settings):
    actions=[a for a in walk(page) if 'target' in a]
    refs={a['target'] for a in actions}
    counts=Counter()
    notes=[];edits=[]
    def safe(w):
        return w['id'] not in refs and w['type'] in ('text','image','shape') and not any(w.get(k) for k in ('hidden','events','column','disabled','rotation','groupName')) and '[[' not in str(w.get('text',''))
    def note(issue,w,extra=''):
        counts[issue]+=1
        if sum(row[0]==issue for row in notes)<4:notes.append([issue,w['id'],extra])
    def factor(panel):
        layers=[state['widgets'] for state in panel['states']]
        if len(layers)<2 or any(any(w.get('rotation') for w in layer) for layer in layers):return []
        if panel.get('scrollY') or panel.get('groupName'):return []
        if any(w['type'] in ('repeater','panel') for layer in layers for w in layer):return []
        bykey=[{} for _ in layers]
        for m,layer in zip(bykey,layers):
            for i,w in enumerate(layer):
                if safe(w):m.setdefault(canonical(w),[]).append(i)
        shared=[k for k in bykey[0] if all(len(m.get(k,[]))==1 for m in bykey)]
        if shared:
            note('panelsWithCopies',panel,len(shared))
            counts['sharedCandidates']+=len(shared)
        if panel['id'] not in settings.get('factor',[]):return []
        if panel.get('events') or panel.get('hidden') or any(a.get('type')!='setState' for a in actions if a['target']==panel['id']):
            raise ValueError('Panel must remain visible, fixed and independently switched: '+panel['id'])
        # Move only a common bottom layer. A later differing foreground stays inside its panel.
        moved=[set() for _ in layers];base=[]
        for k in shared:
            indexes=[m[k][0] for m in bykey]
            w=layers[0][indexes[0]]
            if not covers(dict(x=0,y=0,width=panel['width'],height=panel['height']),w):continue
            if any(any(j not in moved[i] and overlap(a,w) for j,a in enumerate(layer[:indexes[i]])) for i,layer in enumerate(layers)):continue
            base.append(dict(w,x=w['x']+panel['x'],y=w['y']+panel['y']))
            edits.append(['shared',w['id'],[layer[j]['id'] for layer,j in zip(layers,indexes)]])
            for i,j in enumerate(indexes):moved[i].add(j)
        if any(len(m)==len(l) for m,l in zip(moved,layers)):raise ValueError('Panel would be empty: '+panel['id'])
        for layer,removed in zip(layers,moved):layer[:]=[a for i,a in enumerate(layer) if i not in removed]
        counts['factored']+=len(base)
        return base
    def visit(layer,container):
        stage=[]
        for w in layer:
            if w['type']=='panel':
                for state in w['states']:visit(state['widgets'],w['id'])
                stage.extend(factor(w))
            stage.append(w)
        result=[]
        for i,w in enumerate(stage):
            if safe(w) and solid(w) and any(solid(z) and safe(z) and covers(z,w) for z in stage[i+1:]):
                note('coveredSolid',w,container)
                if settings.get('clean'):
                    edits.append(['remove',w['id']]);continue
            if w['type']=='shape' and w.get('events') and not w.get('fill') and not w.get('text'):
                for other in stage[:i]:
                    if overlap(w,other) and (other.get('events') or other['type'] in ('input','textarea','droplist','checkbox','radio')):
                        note('hitConflict',w,other['id'])
            if w['type']=='text' and result and safe(w):
                a=result[-1]
                if safe(a) and solid(dict(a,radius=0)) and covers(a,w) and a['height']>=26 and a['width']<=400 and abs(2*(w['y']-a['y'])+w['height']-a['height'])<=3:
                    # Match the captured label and centered geometry, never the label alone.
                    if a['name'].split(' · u')[0]==w['text']+'底' and abs(2*(w['x']-a['x'])+w['width']-a['width']-5)<=5:
                        note('buttonPair',w,a['id'])
                        if settings.get('buttons'):
                            a.update({k:w[k] for k in ('fontName','fontSize','bold','color','text') if k in w})
                            a.update(center=True,name=w['name'])
                            edits.append(['merge',a['id'],w['id']]);continue
            if w['type']=='shape' and w.get('events') and not w.get('text') and not w.get('fill') and not w.get('stroke') and result:
                a=result[-1]
                if safe(a) and solid(dict(a,text='',radius=0)) and rect(a)==rect(w) and w['id'] not in refs and not w.get('hidden') and not w.get('disabled') and not w.get('rotation') and not w.get('shape'):
                    note('redundantHit',w,a['id'])
                    if settings.get('buttons') and all(e['eventType'] in ('click','mouseEnter','mouseLeave','mouseDown','mouseUp') for e in w['events']) and 'This' not in compact(w['events']):
                        a['events']=w['events'];edits.append(['absorb',a['id'],w['id']]);continue
            result.append(w)
        used=set()
        for w in result:
            name=w['name']
            if re.search(r' · u[a-z0-9]+$',name):
                counts['generatedNames']+=1
                if settings.get('names'):name=re.sub(r' · u[a-z0-9]+$','',name)
            name=settings.get('labels',{}).get(w['id'],name)
            if not name.strip():raise ValueError('empty widget name')
            unique=name;i=1
            while unique in used or unique=='Background':
                i+=1;unique=name+' '+str(i)
            used.add(unique)
            if unique!=w['name']:
                edits.append(['rename',w['id'],w['name'],unique])
                w['name']=unique
        layer[:]=result
    before=len(widgets(page))
    visit(page['widgets'],page['id'])
    layers=[page['widgets']]+[st['widgets'] for w in widgets(page) for st in w.get('states',[])]
    for group in settings.get('groups',[]):
        members=group['ids']
        if len(members)<2 or len(set(members))!=len(members) or not group['name'].strip():raise ValueError('invalid group')
        layer=next((ws for ws in layers if members[0] in [w['id'] for w in ws]),None)
        if not layer:raise ValueError('unknown first group member '+members[0])
        ix=[i for i,w in enumerate(layer) if w['id'] in members]
        if len(ix)!=len(members) or ix!=list(range(ix[0],ix[-1]+1)):raise ValueError('group members must be contiguous within a state: '+group['name'])
        if any(group['name'] in (w['name'],w.get('groupName')) for w in layer) or any(layer[i].get('groupName') for i in ix):raise ValueError('overlapping groups or duplicate name '+group['name'])
        for i in ix:layer[i]['groupName']=group['name']
        edits.append(['group',group['name'],members]);counts['groups']+=1
    live={w['id'] for w in widgets(page)}
    if refs.intersection({row[1] for row in edits if row[0]=='remove'}):raise ValueError('referenced removal')
    if set(settings.get('factor',[]))-live or set(settings.get('labels',{}))-live or any(set(g['ids'])-live for g in settings.get('groups',[])):raise ValueError('unknown or removed configuration ID')
    return dict(before=before,after=len(widgets(page)),counts=counts,examples=notes,changes=edits)
def main():
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument('spec',type=Path)
    ap.add_argument('--rules',type=Path)
    ap.add_argument('--out',type=Path)
    ap.add_argument('--report',type=Path)
    args=ap.parse_args()
    if bool(args.out)!=bool(args.rules):ap.error('use --rules and --out together or neither for audit')
    doc=read(args.spec);rules=read(args.rules) if args.rules else {}
    if args.out and args.out.resolve().parent!=args.spec.resolve().parent:ap.error('use a fresh sibling file for relative assets')
    if set(rules)-{p['id'] for p in doc['pages']}:ap.error('unknown page ID')
    report={}
    for page in doc['pages']:
        cfg=rules.get(page['id'],{})
        if set(cfg)-{'clean','factor','names','labels','buttons','groups'}:ap.error('unknown rule')
        r=simplify(page,cfg)
        report[page['id']]=r
        print(page['id'],r['before'],'->',r['after'],compact(r['counts']))
    if args.report:put(args.report,report)
    if args.out:put(args.out,doc)
if __name__=='__main__':
    try:main()
    except (KeyError,TypeError,ValueError,OSError) as e:sys.exit('structure: '+str(e)[:210])
