"""Run in a fresh directory using the same environment as capture.cjs."""
import json,subprocess,sys
from pathlib import Path
root=Path(__file__).resolve().parents[1]/'scripts'
out=Path(sys.argv[1]).resolve()
out.mkdir(parents=True)
def run(cmd,expect=True):
    p=subprocess.run([str(x) for x in cmd],cwd=out,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
    if (p.returncode==0)!=expect: raise RuntimeError(p.stdout[-700:])
    return p.stdout
def rp(*args,expect=True):
    return run([sys.executable,root/'rp.py',*args],expect)
def save(path,obj):
    Path(out/path).write_text(json.dumps(obj),encoding='utf8')
(out/'index.html').write_text("""<!doctype html><meta charset=utf-8>
<style>h2{transform:rotate(-4deg);width:180px}main{background:linear-gradient(90deg,#efefff,white)}</style>
<main><h2>Heading</h2><input value="2"><details><summary>Options</summary><p>Excluded</p></details></main>""",encoding='utf8')
save('job.json',dict(url='index.html',pages=[dict(id=i,name=i,width=360,height=520) for i in ['one','two']]))
run(['node',root/'capture.cjs','job.json','sample','one'])
run(['node',root/'capture.cjs','job.json','sample','two'],False)
run(['node',root/'capture.cjs','job.json','missing','unknown'],False)
assert not (out/'missing').exists()
save('collision.json',dict(url='index.html',pages=[dict(id=i,name=i,width=360,height=520) for i in ['Card','card']]))
run(['node',root/'capture.cjs','collision.json','collision'],False)
assert not (out/'collision').exists()
save('sample/preview.json',dict(one=dict(broken=0,errors=[],wrap=[],asserted=1,passed=1,total=1)))
run(['node',root/'preview.cjs','sample','none','job.json','absent.json'],False)
assert 'incomplete' in json.loads((out/'sample/preview.json').read_text(encoding='utf8'))
rp('summary','sample',expect=False)
source='sample/spec.json'
doc=json.loads((out/source).read_text(encoding='utf8'))
assert len(doc['pages'])==1
ws=doc['pages'][0]['widgets']
assert any(w.get('rotation')==-4 for w in ws)
assert not any(w.get('text')=='Excluded' for w in ws)
assert any(w['type']=='input' for w in ws)
rp('index',source,'idx')
found=json.loads(rp('query','idx','one','Heading'))
wid=next(x[0] for x in found['items'] if x[1]=='text')
save('patch.json',[dict(page='one',id=wid,expect=dict(text='Heading'),set=dict(text='Revised'))])
rp('patch',source,'revised/spec.json','patch.json')
rp('patch','revised/spec.json','invalid/spec.json','patch.json',expect=False)
doc['pages'].extend([dict(id='child',parent='one',name='Child',widgets=[]),dict(id='unused',name='Unused',widgets=[])])
save(source,doc)
rp('query','idx','one',expect=False)
rp('subset',source,'slice/spec.json','child')
assert [p['id'] for p in json.loads((out/'slice/spec.json').read_text(encoding='utf8'))['pages']]==['one','child']
save('preview.json',dict(one=dict(broken=0,errors=[],wrap=['overflow'])))
rp('summary','.',expect=False)
print('Passed capture selection, rotation, closed details, input, index invalidation, guarded patch, parent closure and flagged summary.')
