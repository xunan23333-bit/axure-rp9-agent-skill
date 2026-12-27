"""Measure rendering differences; keep full images outside model context."""
import json,sys,re
from pathlib import Path
from PIL import Image,ImageChops,ImageOps,ImageStat
d=Path(sys.argv[1])
rows={}
for p in json.loads((Path(sys.argv[2]) if len(sys.argv)>2 else d/'spec.json').read_text(encoding='utf-8-sig'))['pages']:
 k=p['id']
 if not re.fullmatch(r'[A-Za-z_]\w*',k):raise ValueError('invalid page id')
 ref,out=[Image.open(d/(k+suffix)).convert('RGB') for suffix in ['.png','.rp.png']]
 if ref.size!=out.size or ref.size!=(p['width'],p['height']):raise ValueError((k,ref.size,out.size))
 delta=ImageChops.difference(ref,out)
 m=ImageChops.lighter(*delta.split()[:2]);m=ImageChops.lighter(m,delta.split()[2])
 mask=m.point(lambda x:255 if x>32 else 0)
 heat=ImageOps.colorize(m,'#111529','#ff4b70');heat.save(d/(k+'.heat.png'))
 tiles=[]
 for y in range(0,m.height,96):
  for x in range(0,m.width,96):
   tiles.append([round(ImageStat.Stat(m.crop((x,y,min(x+96,m.width),min(y+96,m.height)))).mean[0],1),x,y])
 sheet=Image.new('RGB',(m.width*2+8,m.height),'#ccd0db')
 sheet.paste(ref);sheet.paste(out,(m.width+8,0));sheet.save(d/(k+'.pair.png'))
 sheet.thumbnail((1040,700));sheet.save(d/(k+'.small.png'))
 rows[k]=dict(MAE=round(sum(ImageStat.Stat(delta).mean)/3,2),changed_pct=round(ImageStat.Stat(mask).mean[0]/2.55,2),top_tiles=sorted(tiles,reverse=True)[:5])
 print(k,rows[k]['MAE'],rows[k]['changed_pct'],rows[k]['top_tiles'][:2])
(d/'diff.json').write_text(json.dumps(rows,indent=2),encoding='utf8')
