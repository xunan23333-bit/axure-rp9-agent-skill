const assert = require('node:assert/strict');
const path = require('node:path');
const {pathToFileURL} = require('node:url');
const {chromium} = require(process.env.AXURE_TEST_PLAYWRIGHT || 'playwright');

async function run(dir) {
  const browser = await chromium.launch(process.env.AXURE_TEST_BROWSER ? {executablePath: process.env.AXURE_TEST_BROWSER} : {});
  try {
    const page = await browser.newPage({viewport:{width:360,height:430}});
    const errors = [];
    page.setDefaultTimeout(3500);
    page.on('pageerror', e => errors.push(e.message));
    await page.route(/^https?:/, r => r.abort());
    await page.goto(pathToFileURL(path.resolve(dir,'edit.html')).href);
    const el = id => page.locator('[data-label="'+id+'"]:visible');
    const click = id => el(id).click();
    async function rows(keys, values) {
      await page.waitForFunction(expected => {
        const read = name => [...document.querySelectorAll('[data-label="'+name+'"]')]
          .filter(e=>e.getClientRects().length).map(e=>e.innerText.trim());
        return JSON.stringify([read('key'),read('label')]) === JSON.stringify(expected);
      }, [keys,values]);
    }
    await rows(['A','B'],['Amber','Blue']);
    await click('Append');
    await rows(['A','B','C'],['Amber','Blue','Coral']);
    await el('change').nth(1).click();
    await rows(['A','B','C'],['Amber','Updated','Coral']);
    await click('EditA');
    await rows(['A','B','C'],['Changed','Updated','Coral']);
    await el('remove').nth(1).click();
    await rows(['A','C'],['Changed','Coral']);
    await click('DropC');
    await rows(['A'],['Changed']);
    for (const key of ['mark','clear']) {
      await click(key);
      assert.equal(await el('flag').locator('input').isChecked(),key==='mark');
    }
    await click('Open');
    await click('close');
    await el('dialog').waitFor({state:'hidden'});
    const box = () => el('chip').boundingBox();
    const start = await box();
    const drag = async (x,y,expectedX,expectedY) => {
      const b = await box();
      await page.mouse.move(b.x+15,b.y+15);
      await page.mouse.down();
      await page.mouse.move(x,y,{steps:16});
      const moved = await box();
      await page.mouse.up();
      assert.deepEqual([moved.x,moved.y],[expectedX,expectedY]);
    };
    await drag(353,415,280,338);
    await drag(80,195,190,250);
    await click('reset');
    await page.waitForFunction(([x,y]) => {
      const rect = document.querySelector('[data-label="chip"]').getBoundingClientRect();
      return rect.x===x && rect.y===y;
    }, [start.x,start.y]);
    await el('viewport').hover();
    await page.mouse.wheel(0,340);
    await page.waitForFunction(() => {
      const rect = id => document.querySelector('[data-label="'+id+'"]').getBoundingClientRect();
      return rect('bottom').bottom <= rect('viewport').bottom && rect('top').top < rect('viewport').top;
    });
    assert.deepEqual(errors,[]);
    console.log('Passed row isolation, rule mutations, selection, lightbox, bounded drag, reset and scroll.');
  } finally { await browser.close(); }
}
run(process.argv[2]).catch(e=>{ console.error(e); process.exitCode=1; });
