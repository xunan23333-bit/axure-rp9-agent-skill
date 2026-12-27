// Render a trusted HTML reference. No uploads, no page-sized screenshot widgets.
const fs=require('fs'),path=require('path'),crypto=require('crypto'),{pathToFileURL}=require('url')
const pw=require(process.env.RP_PLAYWRIGHT||'playwright')
const hash=v=>crypto.createHash('sha256').update(v).digest('hex').slice(0,20)
function scan(cfg){
 const $=e=>getComputedStyle(e),R=e=>e.getBoundingClientRect(),round=Math.round
 const hex=(c,b='#ffffff')=>{
  let v=c.match(/[\d.]+/g)?.map(Number)
  if(!v||v.length<3||v[3]===0)return
  return '#'+v.slice(0,3).map((n,i)=>round(n*(v[3]??1)+parseInt(b.slice(i*2+1,i*2+3),16)*(1-(v[3]??1))).toString(16).padStart(2,'0')).join('')
 }
 let widgets=[],floating=[],fixed=[],pins=[],art=[],hints=[],links=[],ids=new Set(),map={},focus=document.querySelector(cfg.root||'body')
 if(!focus)throw Error('Missing root')
 const groups={},nodes=new Map()
 for(const [name,sel] of Object.entries(cfg.groups||{})){
  const found=document.querySelectorAll(sel)
  if(found.length!==1||nodes.has(found[0])||!focus.contains(found[0]))throw Error('Expected unique group: '+name)
  nodes.set(found[0],name)
 }
 const box=r=>({x:round(r.x),y:round(r.y),width:Math.max(1,round(r.right)-round(r.x)),height:Math.max(1,round(r.bottom)-round(r.y))})
 const ident=s=>{let h=2166136261;for(let i=0;i<s.length;i++)h=Math.imul(h^s.charCodeAt(i),16777619);return 'u'+(h>>>0).toString(36)}
 let scroller=[...focus.querySelectorAll('*')].filter(e=>/auto|scroll/.test($(e).overflowY)&&e.scrollHeight>e.clientHeight+5&&e.clientHeight>innerHeight*.45).sort((a,b)=>b.clientWidth*b.clientHeight-a.clientWidth*a.clientHeight)[0]
 if(cfg.scroll)scroller=document.querySelector(cfg.scroll)
 let full=document.scrollingElement.scrollHeight>innerHeight+4
 let rootBg=hex($(document.body).backgroundColor)||hex($(document.documentElement).backgroundColor)||'#ffffff'
 function visit(e,route,bar,base){
  let s=$(e),r=R(e),tag=e.localName
  if(s.display==='none'||s.visibility==='hidden'||Number(s.opacity)===0||e.matches('script,style,noscript,template,option')||cfg.ignore&&e.matches(cfg.ignore))return
  let B=box(r),solid=hex(s.backgroundColor,base),bg=solid||base
  if(e.parentElement?.matches('details:not([open])')&&tag!=='summary')return
  if(!bar&&cfg.float&&e.matches(cfg.float))bar='float'
  if(!bar&&['sticky','fixed'].includes(s.position)){bar=true;if(solid&&!e.matches(cfg.overlay||':not(*)'))pins.push(B)}
  const arr=bar==='float'?floating:bar?fixed:widgets
  let rotation=0
  for(let a=e;a;a=a.parentElement){
   let tr=$(a).transform
   if(tr!=='none'){let m=new DOMMatrixReadOnly(tr);rotation+=Math.atan2(m.b,m.a)*180/Math.PI}
  }
  rotation=Math.round(rotation)%360
  let label=(e.getAttribute('aria-label')||e.getAttribute('placeholder')||e.innerText?.trim().split('\n')[0]||e.getAttribute('alt')||e.id||e.getAttribute('class')||tag).replace(/\s+/g,' ').slice(0,18)
  let seq=0,source=e.id?'#'+e.id:route
  if(nodes.has(e))groups[nodes.get(e)]={box:B,bar:bar===true,source,ids:[]}
  const add=(type,b,props={},name=label)=>{
   let key=ident(source+'/'+type+'/'+(seq++))
   while(ids.has(key))key+='a'
   ids.add(key);map[key]=source
   for(let a=e;a;a=a.parentElement)if(nodes.has(a)&&groups[nodes.get(a)])groups[nodes.get(a)].ids.push(key)
   if(rotation&&['text','shape'].includes(type)){
    const angle=rotation*Math.PI/180,si=Math.abs(Math.sin(angle)),co=Math.abs(Math.cos(angle)),det=co*co-si*si
    if(Math.abs(det)>.5){
     let width=round((co*b.width-si*b.height)/det),height=round((co*b.height-si*b.width)/det)
     if(width>0&&height>0)b={x:round(b.x+(b.width-width)/2),y:round(b.y+(b.height-height)/2),width,height}
    }
    if(type==='text'&&/^[\u3400-\u9fff]+$/.test(props.text))b.width=Math.max(b.width,props.fontSize*props.text.length+6)
    props.rotation=rotation
   }
   arr.push({type,id:key,name:name+' · '+key,...b,...props})
   return key
  }
  if(r.width>0&&r.height>0){
   const fontSize=Math.max(1,round(parseFloat(s.fontSize))),color=hex(s.color,bg)||'#181818',bold=parseInt(s.fontWeight)>=600
   let radius=Math.min(round(parseFloat(s.borderTopLeftRadius)||0),Math.floor(Math.min(r.width,r.height)/2))
   let stroke=parseFloat(s.borderTopWidth)>0?hex(s.borderTopColor,bg):undefined
   let style={fontSize,bold,color,fontName:cfg.font||'Microsoft YaHei'}
   if(tag==='select'&&e.options.length){add('droplist',B,{...style,fill:bg,stroke,radius,options:[...e.options].map(x=>x.text||' '),selectedIndex:Math.max(0,e.selectedIndex),disabled:e.disabled});return}
   if(tag==='input'||tag==='textarea'){
    if(['checkbox','radio'].includes(e.type)){add(e.type,B,{selected:e.checked,...(e.type==='radio'?{radioGroup:e.name||'choice'}:{})});return}
    add(tag,B,{...style,alignment:s.textAlign==='center'?'center':'left',text:e.type==='password'?'':e.value,placeholder:e.placeholder||'',paddingX:round(parseFloat(s.paddingLeft)),radius,fill:bg,stroke,readOnly:e.readOnly,disabled:e.disabled,...(e.type==='password'?{inputType:'Password'}:{})});return
   }
   if(e.matches('svg,img,canvas,video')||cfg.art&&e.matches(cfg.art)){
    if(B.width*B.height>=innerHeight*innerWidth*.85) {hints.push([source,'oversized artwork skipped']);return}
    let idx=art.length;e.setAttribute('data-rp-art',idx)
    art.push({idx,id:add('image',B,{radius}),tag});return
   }
   let decor=(s.backgroundImage!=='none'||cfg.decor&&e.matches(cfg.decor))&&B.width*B.height<innerHeight*innerWidth*.8
   if(decor){
    let idx=art.length;e.setAttribute('data-rp-art',idx)
    art.push({idx,id:add('image',B,{},label+'装饰'),tag,decor:true})
   }else if(s.backgroundImage!=='none')hints.push([source,'background',s.backgroundImage.slice(0,22)])
   if(s.transform!=='none')hints.push([source,'transform'])
   if(!decor&&stroke&&parseFloat(s.borderLeftWidth)===0){add('shape',{...B,height:1},{fill:stroke});stroke=undefined}
   if(!decor&&(solid||stroke))add('shape',B,{fill:solid,stroke,radius},label+'底')
   if(!stroke&&parseFloat(s.borderBottomWidth)>0)add('shape',{...B,y:B.y+B.height-1,height:1},{fill:hex(s.borderBottomColor,bg)})
   if(e.matches('button,summary,a[href],[role=button],[onclick]'))links.push({source,label,box:B,bar:bar===true})
   let part=0
   for(const n of e.childNodes){
    if(n.nodeType===1){visit(n,source+'>'+n.localName+':nth-child('+(++part)+')',bar,bg);continue}
    if(n.nodeType!==3||!n.data.trim())continue
    const range=document.createRange();let lines=[]
    for(let i=0;i<n.length;i++){
     range.setStart(n,i);range.setEnd(n,i+1);let q=range.getBoundingClientRect()
     if(!q.width||!q.height)continue
     let l=lines.at(-1)
     if(!l||Math.abs(l.last-q.top)>Math.max(3,fontSize*.2))lines.push(l={top:q.top,left:q.left,right:q.right,bottom:q.bottom,str:''})
     l.last=q.top;l.top=Math.min(l.top,q.top);l.bottom=Math.max(l.bottom,q.bottom);l.str+=n.data[i];l.right=Math.max(l.right,q.right)
    }
    for(let l of lines){
     let t=l.str.trim();if(!t)continue
     let x=round(l.left),h=Math.max(fontSize+3,round(l.bottom-l.top)),w=Math.ceil(l.right-l.left)
     if(t.length<=10&&/^[\u3400-\u9fff\u3000-\u303f\uff01-\uff60\u2018-\u201d]+$/.test(t))w=Math.max(w,t.length*fontSize)
     add('text',{x,y:round((l.top+l.bottom-h)/2),width:Math.max(1,Math.min(innerWidth-x,w+Math.max(5,round(w*.07)))),height:h},{...style,text:t},t.slice(0,17))
    }
   }
  }else for(let [i,n] of [...e.children].entries())visit(n,route+'>'+n.localName+':nth-child('+(i+1)+')',bar,bg)
 }
 visit(focus,focus.localName,false,rootBg)
 widgets.push(...floating)
 let area=scroller?box(R(scroller)):{x:0,y:0,width:innerWidth,height:innerHeight}
 let left=0,top=0,right=innerWidth,bottom=innerHeight
 for(let b of pins){
  if(b.height>=innerHeight*.8&&b.x<=0&&b.width<innerWidth*.4)left=Math.max(left,b.x+b.width)
  if(b.width>=innerWidth*.65&&b.height<innerHeight*.27){
   if(b.y<=0)top=Math.max(top,b.y+b.height)
   if(b.y+b.height>=innerHeight)bottom=Math.min(bottom,b.y)
  }
 }
 if(scroller||full){
  let x=Math.max(area.x,left),y=Math.max(area.y,top)
  widgets=[{type:'panel',id:'viewport',name:'滚动内容',x,y,width:Math.min(area.x+area.width,right)-x,height:Math.min(area.y+area.height,bottom)-y,scrollY:true,states:[{name:'内容',id:'body',widgets:widgets.map(v=>({...v,x:v.x-x,y:v.y-y}))}]}]
 }
 for(let name of nodes.values())if(!groups[name])throw Error('Invisible group '+name)
 return {page:{id:cfg.id,name:cfg.name,width:innerWidth,height:innerHeight,background:rootBg,widgets:[...widgets,...fixed]},links,hints,art,map,groups}
}
async function main(){
 const file=path.resolve(process.argv[2]),cfg=JSON.parse(fs.readFileSync(file,'utf8').replace(/^\uFEFF/,'')),out=path.resolve(process.argv[3]),only=process.argv.slice(4)
 const selected=cfg.pages.filter(c=>!only.length||only.includes(c.id))
 if(!selected.length||only.some(id=>!selected.some(p=>p.id===id)))throw Error('Unknown or missing page')
 const seen=new Set()
 for(const c of selected){
  if(typeof c.id!=='string'||!/^[A-Za-z_]\w*$/.test(c.id)||/^(con|prn|aux|nul|com[1-9]|lpt[1-9]|__proto__)$/i.test(c.id)||seen.has(c.id.toLowerCase()))throw Error('Invalid or colliding page ID: '+c.id)
  seen.add(c.id.toLowerCase())
  if(!c.name||!(c.url||cfg.url)||![c.width,c.height].every(v=>Number.isInteger(v)&&v>0))throw Error('Missing name, URL or viewport for '+c.id)
 }
 if(fs.existsSync(out)&&fs.readdirSync(out).length)throw Error('Choose a fresh output folder')
 fs.mkdirSync(path.join(out,'assets'),{recursive:true})
 const b=await pw.chromium.launch({executablePath:process.env.RP_BROWSER||undefined})
 try{
 let pages=[],meta={}
 for(let c of selected){
  const trace=c.traceMotion??cfg.traceMotion
  let p=await b.newPage({viewport:{width:c.width,height:c.height},deviceScaleFactor:1,reducedMotion:trace?'no-preference':'reduce'})
  if(trace)await p.addInitScript(()=>{
   window.__rpEffects=[]
   for(let event of ['transitionstart','animationstart'])document.addEventListener(event,e=>{
    const el=e.target
    if(!(el instanceof Element)||window.__rpEffects.length>=100)return
    const s=getComputedStyle(el),anim=event==='animationstart'
    window.__rpEffects.push([window.__rpStep||0,el.id||el.getAttribute('class')?.slice(0,64)||el.localName,
     anim?e.animationName:e.propertyName,anim?s.animationDuration:s.transitionDuration,anim?s.animationTimingFunction:s.transitionTimingFunction])
   },true)
  })
  let url=c.url||cfg.url
  if(!/^(https?:|file:)/.test(url))url=pathToFileURL(path.resolve(path.dirname(file),url)).href
  const response=await p.goto(url+(c.hash?'#'+c.hash:''))
  if(response&&!response.ok())throw Error('Reference HTTP '+response.status()+' on '+c.id)
  await p.evaluate(()=>document.fonts.ready);await p.waitForTimeout(c.wait??cfg.wait??800)
  for(let step of c.steps||[]){
   if(trace)await p.evaluate(()=>window.__rpStep=(window.__rpStep||0)+1)
   if(step.click)await p.locator(step.click).click()
   else if(step.hover)await p.locator(step.hover).hover()
   else if(step.fill)await p.locator(step.fill).fill(step.value)
   else throw Error('Unknown capture action')
   await p.waitForTimeout(step.wait??400)
  }
  if(c.ready)await p.locator(c.ready).first().waitFor()
  const effects=trace?await p.evaluate(()=>window.__rpEffects):undefined
  await p.screenshot({path:path.join(out,c.id+'.png'),animations:'disabled'})
  let {page,art,...info}=await p.evaluate(scan,{...cfg.defaults,...c})
  let flat=page.widgets.flatMap(w=>w.states?w.states[0].widgets:[w])
  for(let it of art){
   let el=p.locator('[data-rp-art="'+it.idx+'"]')
   let mask=it.decor?' [data-rp-art="'+it.idx+'"]{-webkit-text-fill-color:transparent!important;text-shadow:none!important} [data-rp-art="'+it.idx+'"] *{visibility:hidden!important}':''
   let st=await p.addStyleTag({content:'*{visibility:hidden!important} [data-rp-art="'+it.idx+'"],[data-rp-art="'+it.idx+'"] *{visibility:visible!important} html,body{background:transparent!important}'+mask})
   let buf=await el.screenshot({omitBackground:true,animations:'disabled',timeout:6000})
   await st.evaluate(e=>e.remove())
   let src='assets/'+hash(buf)+'.png';if(!fs.existsSync(path.join(out,src)))fs.writeFileSync(path.join(out,src),buf)
   flat.find(w=>w.id===it.id).src=src
  }
  pages.push(page);meta[c.id]={...info,art,effects}
  console.log(c.id,flat.length,'layers,',art.length,'assets,',info.links.length,'unbound actions,',info.hints.length,'review')
  await p.close()
 }
 fs.writeFileSync(path.join(out,'spec.json'),JSON.stringify({title:cfg.title||'Prototype',pages}))
 fs.writeFileSync(path.join(out,'sources.json'),JSON.stringify(meta,null,2))
 }finally{await b.close()}
}
main().catch(e=>{console.error(e.message);process.exitCode=1})
