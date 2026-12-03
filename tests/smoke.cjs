const assert=require('node:assert/strict');
const path=require('node:path');
const {pathToFileURL}=require('node:url');
const {chromium}=require('playwright');
(async()=>{
 const browser=await chromium.launch(process.env.AXURE_TEST_BROWSER ? {executablePath:process.env.AXURE_TEST_BROWSER} : {});
 try{
  const page=await browser.newPage({viewport:{width:420,height:400}});
  const label=(name)=>page.locator('[data-label="'+name+'"]');
  assert(process.argv[2], 'Pass the generated HTML directory.');
  const view=path.resolve(process.argv[2]);
  await page.goto(pathToFileURL(path.join(view,'工作区.html')).href);
  assert.equal(await label('搜索框').locator('input').inputValue(),'初始值');
  await label('搜索框').locator('input').fill('Native input');
  assert.equal(await label('搜索框').locator('input').inputValue(),'Native input');
  await label('备注框').locator('textarea').click();
  await label('备注框').locator('textarea').fill('Editable');
  assert.equal(await label('备注框').locator('textarea').inputValue(),'Editable');
  assert(await label('素材图').locator('img').evaluate(img=>img.complete && img.naturalWidth>0));
  assert.equal(await label('模式列表').locator('select').locator('option:checked').innerText(),'编辑');
  assert.equal(await label('选择提示').isVisible(),false);
  await label('模式列表').locator('select').selectOption({label:'预览'});
  await label('选择提示').waitFor({state:'visible'});
  assert.equal(await label('开启复选').locator('input').isChecked(),true);
  await label('开启复选').locator('img').click();
  assert.equal(await label('开启复选').locator('input').isChecked(),false);
  await label('窄视图').locator('img').click();
  assert.equal(await label('宽视图').locator('input').isChecked(),false);
  await label('功能列表').locator('select').selectOption({label:'通知'});
  assert.equal(await label('功能列表').locator('select').locator('option:checked').innerText(),'通知');
  await label('就绪文字').waitFor({state:'visible'});
  await label('运行文字').waitFor({state:'visible',timeout:2400});
  const b=await label('状态面板').boundingBox();
  await page.mouse.move(b.x+128,b.y+19);
  await page.mouse.down();
  await page.mouse.move(b.x+30,b.y+19,{steps:8});
  await page.mouse.up();
  await label('就绪文字').waitFor({state:'visible',timeout:600});
  await page.mouse.move(b.x+24,b.y+19);
  await page.mouse.down();
  await page.mouse.move(b.x+125,b.y+19,{steps:8});
  await page.mouse.up();
  await label('运行文字').waitFor({state:'visible',timeout:600});
  await label('关闭自动切换').click();
  await page.waitForTimeout(1400);
  assert(await label('运行文字').isVisible());
  await label('打开设置').click();
  await label('等待移动').waitFor({state:'visible'});
  const pos=()=>label('移动对象').boundingBox();
  for(const [dx,valid] of [[157,false],[158,true],[160,true],[162,true],[163,false]]){
   await label('重置对象').click();
   const initial=await pos();
   await page.mouse.move(initial.x+24,initial.y+24);
   await page.mouse.down();
   await page.mouse.move(initial.x+24+dx,initial.y+37,{steps:12});
   const moving=await pos();
   assert.equal(moving.y,initial.y);
   assert.equal(await label('移动通过').isVisible(),false);
   await page.mouse.up();
   await (valid?label('移动通过'):label('等待移动')).waitFor({state:'visible'});
   const landed=await pos();
   assert.equal(landed.x,initial.x+(valid?160:0));
  }
  for(const [end,bound] of [[-120,32],[390,220]]) {
   await label('重置对象').click();
   const initial=await pos();
   await page.mouse.move(initial.x+20,initial.y+18);
   await page.mouse.down();
   await page.mouse.move(end,initial.y+18,{steps:15});
   assert.equal((await pos()).x,initial.x+bound-32);
   await page.mouse.up();
  }
  console.log('Passed native RP9: 2-page link, embedded image, native fields and selectors, text inputs, visibility, timed panels, left/right swipe, wait, horizontal movement, snap/reject and reset.');
 } finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});
