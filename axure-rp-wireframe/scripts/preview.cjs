const fs=require('fs'),path=require('path'),http=require('http'),pw=require(process.env.RP_PLAYWRIGHT||'playwright')
const folder=path.resolve(process.argv[2]),base=path.resolve(process.argv[3])
const reportPath=path.join(folder,'preview.json')
fs.writeFileSync(reportPath,JSON.stringify({incomplete:{errors:['incomplete'],broken:0,wrap:[]}}))
const spec=JSON.parse(fs.readFileSync(process.argv[5]||path.join(folder,'spec.json'),'utf8').replace(/^\uFEFF/,''))
if(!spec.pages?.length)throw Error('No pages')
if(new Set(spec.pages.map(q=>q.id.toLowerCase())).size!==spec.pages.length)throw Error('Duplicate screenshot IDs')
const tests=process.argv[4]?JSON.parse(fs.readFileSync(process.argv[4],"utf8").replace(/^\uFEFF/,"")):{}
if(!tests||Array.isArray(tests)||typeof tests!=='object')throw Error('Expected a page-to-steps object')
for(let key of Object.keys(tests)){
 if(!spec.pages.some(q=>q.id===key))throw Error("Unknown page "+key)
 if(!Array.isArray(tests[key])||!tests[key].length)throw Error('Expected nonempty steps on '+key)
}
const server=http.createServer((req,res)=>{
 let f;try{f=path.resolve(base,'.'+decodeURIComponent(req.url.split('?')[0]))}catch{res.writeHead(400).end();return}
 if(!f.startsWith(base+path.sep)||!fs.existsSync(f)||!fs.statSync(f).isFile()||!fs.realpathSync(f).startsWith(fs.realpathSync(base)+path.sep)){res.writeHead(404).end();return}
 res.setHeader('Content-Type',({'.js':'application/javascript','.html':'text/html','.css':'text/css','.svg':'image/svg+xml'})[path.extname(f)]||'application/octet-stream')
 fs.createReadStream(f).on('error',()=>res.destroy()).pipe(res)
})
server.listen(0,'127.0.0.1',async()=>{
 let b
 try{
 b=await pw.chromium.launch({executablePath:process.env.RP_BROWSER||undefined})
 let files=fs.readdirSync(base),report={}
 for(let q of spec.pages){
 if(!/^[A-Za-z_]\w*$/.test(q.id))throw Error('Unsafe page id')
 let f=files.find(n=>n.toLowerCase()===q.name.replace(/ /g,'_').toLowerCase()+'.html')
 if(!f)throw Error('Cannot find export '+q.name)
 let p=await b.newPage({viewport:{width:q.width,height:q.height}}),errors=[]
 p.on('pageerror',e=>errors.push(e.message))
 const response=await p.goto('http://127.0.0.1:'+server.address().port+'/'+encodeURIComponent(f))
 if(!response.ok())throw Error('Preview HTTP '+response.status()+' on '+q.id)
 await p.waitForTimeout(800)
 await p.screenshot({path:path.join(folder,q.id+'.rp.png')})
 let check=await p.evaluate(()=>({broken:[...document.images].filter(i=>!i.naturalWidth).length,wrap:[...document.querySelectorAll('.text')].filter(e=>e.clientWidth&&(e.scrollHeight>e.clientHeight+2||e.parentElement.classList.contains('shape')&&e.offsetHeight>e.parentElement.offsetHeight+4)).map(e=>e.parentElement.dataset.label)}))
 const steps=tests[q.id]||[]
 let passed=0,asserted=0,motion=[]
 for(const step of steps){
  try{
   for(const k of Object.keys(step))if(!'click hover repeat interval fill value scroll motion wait target inputValue textAt hidden text visible left expected shot hit shifted'.split(' ').includes(k))throw Error('Unknown key '+k)
   if(step.repeat!==undefined&&(!step.click||!Number.isInteger(step.repeat)||step.repeat<1))throw Error('repeat requires a click and a positive integer')
   const before=step.shifted?await p.locator(step.shifted.selector).evaluate(e=>e.getBoundingClientRect().top):0
   if(step.motion)await p.evaluate(({selector,property})=>{
    window.framesRP=[];let t=performance.now()
    function tick(){
     if(!window.samplingRP)return
     let e=document.querySelector(selector)
     if(e&&e.getClientRects().length&&getComputedStyle(e).visibility!=='hidden'){
      let v=property==='opacity'?+getComputedStyle(e).opacity:e.getBoundingClientRect()[property]
      const rect=e.getBoundingClientRect()
      if(Number.isFinite(v))window.framesRP.push([Math.round(performance.now()-t),+v.toFixed(3),rect.left+rect.width/2,rect.top+rect.height/2])
     }
     requestAnimationFrame(tick)
    }
    window.samplingRP=true;tick()
   },step.motion)
   if(step.hover)await p.mouse.move(...step.hover)
   if(step.click)for(let i=0;i<(step.repeat||1);i++){
    if(i)await p.waitForTimeout(step.interval??35)
    await p.mouse.click(...step.click)
   }
   if(step.fill){let el=p.locator(step.fill);await el.click({timeout:2400});await el.press('Control+a');if(step.value)await el.pressSequentially(step.value,{delay:40});else await el.press('Backspace');await el.press('Tab')}
   if(step.scroll){await p.mouse.move(...step.scroll.slice(0,2));await p.mouse.wheel(0,step.scroll[2])}
   await p.waitForTimeout(step.wait??300)
   if(step.motion){
    const frames=await p.evaluate(()=>{window.samplingRP=false;return window.framesRP})
    const {from,to,peak,center,tolerance=0.05}=step.motion
    let values=frames.map(x=>x[1]),end=values.at(-1)
    const mid=values.filter(v=>v>Math.min(from,peak??to)+tolerance&&v<Math.max(from,peak??to)-tolerance)
    motion.push({step:passed+1,frames:frames.length,between:new Set(mid).size,end,trace:frames.filter((_,i)=>i%3===0).slice(0,24)})
    const peakAt=values.findIndex(v=>Math.abs(v-peak)<=tolerance)
    const changed=peak===undefined?Math.abs(mid[0]-from)<Math.abs(mid.at(-1)-from):
      peakAt>0&&peakAt<values.length-1&&values.slice(0,peakAt).some(v=>mid.includes(v))&&values.slice(peakAt+1).some(v=>mid.includes(v))
    if(!(new Set(mid).size>=2&&Math.abs(end-to)<=tolerance&&changed))throw Error('Transition mismatch '+JSON.stringify(motion.at(-1)).slice(0,110))
    if(center&&frames.some(f=>Math.abs(f[2]-center[0])>1||Math.abs(f[3]-center[1])>1))throw Error('Center moved >1px')
   }
   if(step.hidden){
    const item=p.locator(step.hidden)
    if(await item.count()!==1)throw Error('Hidden target missing or ambiguous')
    await item.waitFor({state:'hidden',timeout:1500})
   }
   if('inputValue'in step||'textAt'in step){
    const el=p.locator(step.target)
    if('inputValue'in step&&await el.inputValue({timeout:1500})!==step.inputValue)throw Error('Wrong input value')
    if('textAt'in step&&(await el.innerText({timeout:1500})).trim()!==step.textAt)throw Error('Wrong text at target')
   }
   if(step.text)await p.getByText(step.text,{exact:true}).filter({visible:true}).first().waitFor({timeout:1500})
   if(step.visible)await p.locator(step.visible).first().waitFor({state:'visible',timeout:1500})
   if(step.hit){
    const result=await p.evaluate(({selector,x,y})=>{
     const el=document.elementFromPoint(x,y)
     return el&&el.closest(selector)?null:el?.closest('[data-label]')?.dataset.label||el?.tagName||'outside viewport'
    },step.hit)
    if(result)throw Error('Expected hit target '+step.hit.selector+' but found '+result)
   }
   if(step.shifted){
    const after=await p.locator(step.shifted.selector).evaluate(e=>e.getBoundingClientRect().top)
    const delta=before-after
    if(!(delta>=step.shifted.min&&delta<=step.shifted.max))throw Error('Unexpected scroll displacement '+delta)
   }
   if(step.left){
    let value=await p.locator(step.left).first().evaluate(e=>parseFloat(e.style.left))
    if(!(Math.abs(value-step.expected)<1.1))throw Error('left='+value+' expected '+step.expected)
   }
   if(step.shot&&/^[a-z0-9_-]+$/i.test(step.shot))await p.screenshot({path:path.join(folder,q.id+'.'+step.shot+'.png')})
   if(step.hit||step.shifted||step.text||step.visible||step.hidden||step.left||step.motion||'inputValue'in step||'textAt'in step)asserted++
   passed++
  }catch(e){errors.push('step '+(passed+1)+' '+e.message.slice(0,140));await p.screenshot({path:path.join(folder,q.id+'.failure.png')});break}
 }
 report[q.id]={...check,errors,passed,total:steps.length,asserted,motion}
 console.log(q.id,passed+'/'+steps.length,'executed',asserted,'asserted',errors.slice(0,2),check.broken,'broken',check.wrap.length,'possible overflow')

 if(errors.length||check.broken||check.wrap.length||steps.length&&!asserted)process.exitCode=1
 await p.close()
 }
 fs.writeFileSync(reportPath,JSON.stringify(report))
 }catch(e){console.error(e.message);process.exitCode=1}finally{if(b)await b.close();server.close()}
})
