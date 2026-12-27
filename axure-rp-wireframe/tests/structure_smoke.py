"""Run with python -B tests/structure_smoke.py. No Axure installation required."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'scripts'))
from structure import simplify
def box(i,**kw):
    return dict(id=i,name=i,type='shape',x=0,y=0,width=90,height=32,fill='#ffffff')|kw
def page(*items):return dict(id='demo',widgets=list(items))
click=[dict(eventType='click',cases=[dict(actions=[dict(type='hide',target='live')])])]
p=page(box('back'),box('live'),box('top'),box('action',events=click))
simplify(p,dict(clean=True))
assert [w['id'] for w in p['widgets']]==['live','top','action']
p=page(box('a'),box('b',x=90),box('c',x=180))
try:simplify(p,dict(groups=[dict(name='Group',ids=['a','c'])]))
except ValueError:pass
else:raise AssertionError('disjoint order')
p=page(box('base',name='OK底 · ua',radius=5),box('title',type='text',name='OK · ub',text='OK',x=35,y=6,width=25,height=20),box('hit',fill=None,events=click))
simplify(p,dict(buttons=True,names=True))
assert len(p['widgets'])==1 and p['widgets'][0]['events']==click and p['widgets'][0]['text']=='OK'
def state(i):return dict(id=i,widgets=[box(i+'bg'),box(i+'data',text=i),box(i+'over',text='same'),box(i+'input',type='input')])
p=page(box('toggle',type='panel',states=[state('a'),state('b')]))
r=simplify(p,dict(factor=['toggle']))
assert r['counts']['factored']==1 and p['widgets'][0]['id']=='abg'
assert all(len(s['widgets'])==3 for s in p['widgets'][1]['states'])
print('Passed covered, referenced, button, noncontiguous, input and stacking checks.')
