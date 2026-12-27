"""Compose captured DOM regions into native panels; never run reference JS in RP."""
import json,re,sys,copy
from pathlib import Path
from rp import read,put,widgets,walk

def require(test,reason):
    if not test: raise ValueError(reason)

def expand_actions(page):
    # Resolve unique state children after all panels exist. No DOM IDs in recipes.
    panels={w['id']:w for w in widgets(page) if w['type']=='panel'}
    for owner in list(walk(page)):
        if not isinstance(owner.get('actions'),list): continue
        out=[]
        for action in owner['actions']:
            if action['type']!='pulse':
                out.append(action)
                continue
            require(set(action)<=set(('type','panel','state','kind','scale','durationMs')),'unknown pulse option')
            state=next((st for st in panels[action['panel']]['states'] if st['id']==action['state']),None)
            require(state is not None,'unknown pulse state')
            kind=action.get('kind','image')
            candidates=[w for w in state['widgets'] if w['type']==kind and w.get('events') is None]
            require(kind in ('image','shape') and len(candidates)==1,'pulse requires a unique non-trigger image or shape')
            target=candidates[0]
            duration=action.get('durationMs',220)
            scale=action.get('scale',1.25)
            require(isinstance(duration,int) and 100<=duration<=2000 and 1<scale<=2,'invalid pulse timing or scale')
            up=round(duration*.41)
            def size(factor,ms):
                return dict(type='resize',target=target['id'],width=round(target['width']*factor),
                            height=round(target['height']*factor),durationMs=ms)
            out.extend([size(scale,up),dict(type='wait',ms=up+10),size(1,duration-up-10)])
        owner['actions']=out

def build(src,rules):
    doc=read(src/'spec.json')
    meta=read(src/'sources.json')
    originals={p['id']:p for p in doc['pages']}
    output=[]
    def region(pid,key):
        p=originals[pid]
        info=meta[pid]['groups'][key]
        ids=set(info['ids'])
        require(ids,'empty group '+key)
        containers=[(p['widgets'],0,0)]
        for w in p['widgets']:
            if w['id']=='viewport':
                containers.append((w['states'][0]['widgets'],w['x'],w['y']))
        matches=[]
        for group,x,y in containers:
            items=[w for w in group if w['id'] in ids]
            if len(items)==len(ids): matches.append((items,x,y))
        require(len(matches)==1,'mixed coordinate spaces: '+key)
        return (*matches[0],info['box'])
    for pid,plan in rules['pages'].items():
        require(set(plan)<=set(('panels','on')),'unknown binding option '+pid)
        page=copy.deepcopy(originals[pid])
        layers=[page['widgets']]+[w['states'][0]['widgets'] for w in page['widgets'] if w['id']=='viewport']
        def locate(items):
            ids={w['id'] for w in items}
            for layer in layers:
                ix=[i for i,w in enumerate(layer) if w['id'] in ids]
                if len(ix)==len(ids):return layer,ix
            raise ValueError('Groups overlap or trigger lies inside replaced region')
        for name,opt in plan.get('panels',{}).items():
            require(set(opt)<=set(('name','hidden','states','inside')),'unknown panel option '+name)
            require(re.fullmatch('[A-Za-z_][A-Za-z_0-9]*',name),'invalid panel ID')
            items,x,y,b=region(pid,name)
            layer,ix=locate(items)
            require(ix==list(range(ix[0],ix[-1]+1)),'interleaved layers '+name)
            panel=dict(type='panel',name=opt.get('name',name),id=name,hidden=opt.get('hidden',False),states=[],**b)
            panel['x']-=x;panel['y']-=y
            for state,origin in opt['states'].items():
                require(state not in ('next','previous','stop') and re.fullmatch('[A-Za-z_][A-Za-z_0-9]*',state),'invalid state ID')
                ws,dx,dy,box=region(origin,name)
                require(all(box[k]==b[k] for k in ['width','height']),'geometry mismatch '+name)
                content=copy.deepcopy(ws)
                for w in content:
                    w['x']+=dx-box['x'];w['y']+=dy-box['y']
                    w['id']=name+'_'+state+'_'+w['id']
                for trigger,events in opt.get('inside',{}).get(state,{}).items():
                    sub,_,_,area=region(origin,trigger)
                    require({w['id'] for w in sub}<={w['id'] for w in ws},'trigger outside panel '+trigger)
                    require(not any(w['type'] in ('input','textarea','checkbox','radio','droplist') for w in sub),'input covered '+trigger)
                    hit=dict(type='shape',id=name+'_'+state+'_hit_'+trigger,name='Action '+trigger,events=[],**area)
                    hit['x']-=box['x'];hit['y']-=box['y']
                    for event,actions in events.items():
                        require(isinstance(actions,list) and actions,'empty actions')
                        hit['events'].append(dict(eventType=event,cases=[dict(name=trigger,actions=actions)]))
                    require(hit['events'],'empty trigger '+trigger)
                    content.append(hit)
                panel['states'].append(dict(id=state,name=state,widgets=content))
            require(panel['states'],'empty panel')
            layer[ix[0]:ix[-1]+1]=[panel]
        for key,events in plan.get('on',{}).items():
            items,x,y,b=region(pid,key)
            layer,ix=locate(items)
            require(events,'empty events')
            target=layer[ix[0]]
            if len(items)>1 or (target['type'] not in ('input','textarea','checkbox','radio','droplist') and (target['width']<b['width'] or target['height']<b['height'])):
                require(not any(w['type'] in ('input','textarea','checkbox','radio','droplist') for w in items),'would mask input '+key)
                target=dict(type='shape',id='hit_'+key,name='Action '+key,**b)
                target['x']-=x;target['y']-=y
                layer.insert(ix[-1]+1,target)
            require(not target.get('events'),'conflicting events on '+key)
            target['events']=[]
            for event,actions in events.items():
                require(isinstance(actions,list) and actions,'missing actions')
                for a in actions:
                    if a['type']=='setState':
                        states=plan['panels'][a['target']]['states']
                        require(a['state'] in states or a['state'] in ('next','previous','stop'),'unknown state')
                target['events'].append(dict(eventType=event,cases=[dict(name=key,actions=actions)]))
        expand_actions(page)
        allids=[w['id'] for w in widgets(page)]
        require(len(allids)==len(set(allids)),'duplicate ID')
        for opt in plan.get('panels',{}).values():
            require(set(opt.get('inside',{}))<=set(opt['states']),'unknown trigger state')
        for a in walk(page):
            if a.get('type')=='setState' and a['target'] in plan.get('panels',{}):
                require(a['state'] in plan['panels'][a['target']]['states'] or a['state'] in ('next','previous','stop'),'unknown panel state')
        output.append(page)
        count=sum(len(events) for opt in plan.get('panels',{}).values() for events in opt.get('inside',{}).values())
        print(pid,len(plan.get('panels',{})),'panels',len(plan.get('on',{}))+count,'triggers',len(allids),'widgets')
    require(output,'no pages')
    doc['pages']=output
    return doc

if __name__=='__main__':
    try:
        folder=Path(sys.argv[1])
        out=folder/sys.argv[3]
        require(out.parent.resolve()==folder.resolve() and out.suffix=='.json','use a fresh JSON filename inside capture')
        put(out,build(folder,read(sys.argv[2])))
    except (KeyError,ValueError,TypeError,IndexError,OSError) as e:
        sys.exit('bind: '+str(e)[:280])
