"""Local, bounded queries and dependency-closed builds for native RP JSON."""
import argparse,hashlib,json,re,shutil,sys
from pathlib import Path

def read(p):
    return json.loads(Path(p).read_text(encoding='utf-8-sig'))
def put(p,data):
    p.parent.mkdir(parents=True,exist_ok=True)
    with p.open('x',encoding='utf8') as f:
        json.dump(data,f,ensure_ascii=False,separators=(',',':'))
def walk(a):
    if isinstance(a,list):
        for o in a: yield from walk(o)
    elif isinstance(a,dict):
        yield a
        for o in a.values(): yield from walk(o)
def refs(p):
    return {w['target'] for w in walk(p) if w.get('type')=='link'}
def widgets(p):
    return [w for w in walk(p) if 'id' in w and 'type' in w and 'x' in w]
def digest(b):
    return hashlib.sha256(b).hexdigest()
def compact(a):
    return json.dumps(a,ensure_ascii=False,separators=(',',':'))
def main():
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument('mode',choices=['index','query','subset','patch','summary'])
    ap.add_argument('source',type=Path)
    ap.add_argument('args',nargs='*')
    ap.add_argument('--limit',type=int,default=8)
    a=ap.parse_args()
    src=a.source.resolve()
    n=max(1,min(a.limit,50))
    args=a.args
    if a.mode=='summary':
        bad=[];passed=unknown=visual=steps=verified=0
        for f in sorted(src.rglob('*.json')):
            if f.name not in ('result.json','结果.json','preview.json'): continue
            try: d=read(f)
            except ValueError: bad.append(str(f.relative_to(src)));continue
            if f.name=='preview.json' and isinstance(d,dict) and d:
                for k,v in d.items():
                    if not isinstance(v,dict) or not {'errors','broken','wrap'}<=v.keys(): unknown+=1
                    elif any(v[x] for x in ('errors','broken','wrap')): bad.append([str(f.relative_to(src)),k])
                    elif v.get('total',0)==0: visual+=1
                    elif v.get('passed')!=v['total']: bad.append([str(f.relative_to(src)),k])
                    elif not v.get('asserted'): unknown+=1
                    else:
                        passed+=1
                        steps+=v['total']
                        verified+=v['asserted']
            else:
                ok=d.get('ok',d.get('passed')) if isinstance(d,dict) else None
                if ok is True: passed+=1
                elif ok is False: bad.append(str(f.relative_to(src)))
                else: unknown+=1
        print(compact(dict(passed=passed,visual_only=visual,steps=steps,asserted=verified,unknown=unknown,flagged=len(bad),sample=bad[:n])))
        return int(bool(bad or unknown or not (passed+visual)))
    if a.mode=='query':
        db=read(src/'index.json')
        if digest(Path(db['source']).read_bytes())!=db['sha256']: raise ValueError('stale index')
        if not args:
            rows=[[k,v['name'],v['count'],len(v['links']),len(v['incoming']),len(v['vars'])] for k,v in db['pages'].items()]
        elif args[0].startswith('@'):
            rows=[k for k,v in db['pages'].items() if args[0][1:] in v['vars']]
        else:
            m=db['pages'][args[0]]
            page=read(src/(m['hash']+'.json'))
            if digest(compact(page).encode())!=m['hash']: raise ValueError('stale page')
            term=args[1] if len(args)>1 else ''
            rows=[[w['id'],w['type'],w.get('name','')[:36],*[w.get(k) for k in ('x','y','width','height')],len(w.get('events',[]))] for w in widgets(page) if term in ' '.join([w['id'],w.get('name',''),str(w.get('text',''))])]
        print(compact(dict(total=len(rows),items=rows[:n])))
        return
    raw=src.read_bytes()
    doc=json.loads(raw.decode('utf-8-sig'))
    pages={p['id']:p for p in doc['pages']}
    if len(pages)!=len(doc['pages']): raise ValueError('duplicate page')
    dest=Path(args[0]).resolve()
    if a.mode=='index':
        db=dict(source=str(src),sha256=digest(raw),pages={})
        variables=[w['name'] for w in doc.get('variables',[])]
        edges={i:refs(q) for i,q in pages.items()}
        for k,p in pages.items():
            s=compact(p);h=digest(s.encode())
            put(dest/(h+'.json'),p)
            db['pages'][k]=dict(name=p['name'],hash=h,count=len(widgets(p)),links=sorted(refs(p)),incoming=[i for i,q in edges.items() if k in q],vars=sorted(set(variables).intersection(re.findall('[A-Za-z_][A-Za-z_0-9]*',s))))
        put(dest/'index.json',db)
        print(len(pages),'pages indexed',len(raw),'bytes')
        return
    if a.mode=='subset':
        todo=set(args[1:])
        if not todo: raise ValueError('specify page ids')
        keep=set()
        while todo:
            k=todo.pop();keep.add(k);todo.update(refs(pages[k])-keep)
            parent=pages[k].get('parent')
            if parent and parent not in keep: todo.add(parent)
        doc['pages']=[p for k,p in pages.items() if k in keep]
    else:
        for change in read(args[1]):
            p=pages[change['page']]
            matches=[w for w in widgets(p) if w['id']==change['id']]
            if len(matches)!=1: raise ValueError('patch target '+change['id'])
            w=matches[0]
            if any(w.get(k)!=v for k,v in change.get('expect',{}).items()): raise ValueError('stale patch '+w['id'])
            w.update(change['set'])
    if dest.exists(): raise FileExistsError(dest)
    for w in walk(doc):
        if w.get('type')!='image':continue
        f=Path(w['src']);original=(src.parent/f).resolve();out=(dest.parent/f).resolve()
        if f.is_absolute() or '..' in f.parts or src.parent not in original.parents or dest.parent not in out.parents or not original.is_file():raise ValueError('invalid portable asset '+str(f))
        if out.exists():
            if original.read_bytes()!=out.read_bytes():raise ValueError('asset conflict '+str(f))
        else:
            out.parent.mkdir(exist_ok=True,parents=True);shutil.copyfile(original,out)
    put(dest,doc)
    print(len(doc['pages']),'pages',len(widgets(doc)),'widgets')
if __name__=='__main__':
    try: sys.exit(main())
    except (IndexError,KeyError,OSError,ValueError,TypeError) as e: sys.exit(str(e)[:320])
