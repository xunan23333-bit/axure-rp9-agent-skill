const assert = require('node:assert/strict');
const path = require('node:path');
const { pathToFileURL } = require('node:url');
const { chromium } = require(process.env.AXURE_TEST_PLAYWRIGHT || 'playwright');

async function run(preview) {
  const launch = process.env.AXURE_TEST_BROWSER ? { executablePath: process.env.AXURE_TEST_BROWSER } : {};
  const browser = await chromium.launch(launch);
  try {
    const page = await browser.newPage();
    const errors = [];
    page.on('pageerror', error => errors.push(error.message));
    await page.route(/^https?:/, route => route.abort());
    await page.goto(pathToFileURL(path.join(preview, 'catalog.html')).href);
    const button = name => page.locator('div[data-label="' + name + '"]');
    const titles = button('Workshop title').filter({ visible: true });
    const levels = button('Workshop level').filter({ visible: true });
    const visibleRows = async (expectedTitles, expectedLevels) => {
      await page.waitForFunction(
        expected => {
          const actual = [...document.querySelectorAll('[data-label="Workshop title"]')]
            .filter(item => item.getClientRects().length && getComputedStyle(item).visibility === 'visible')
            .map(item => item.innerText.trim());
          return JSON.stringify(actual) === JSON.stringify(expected);
        },
        expectedTitles,
        { timeout: 3000 },
      );
      assert.deepEqual((await titles.allInnerTexts()).map(text => text.trim()), expectedTitles);
      assert.deepEqual((await levels.allInnerTexts()).map(text => text.trim()), expectedLevels);
    };
    const first = () => visibleRows(['陶艺 <入门>', 'Weaving'], ['Starter', 'Advanced']);
    const last = () => visibleRows(['Printmaking'], ['']);
    await first();
    const rowTops = await titles.evaluateAll(items => items.map(item => item.getBoundingClientRect().top));
    assert.equal(rowTops[1] - rowTops[0], 44);
    await button('Previous page').click();
    await first();
    await button('Next page').click();
    await last();
    await button('Next page').click();
    await last();
    await button('Previous page').click();
    await first();
    await button('Last page').click();
    await last();
    await button('First page').click();
    await first();

    await button('Apply level').click();
    await visibleRows(['陶艺 <入门>'], ['Starter']);
    const query = button('Level query').locator('input');
    await query.fill('Missing');
    await button('Apply level').click();
    await visibleRows([], []);
    await button('Remove level').click();
    await first();
    await query.fill('Advanced');
    await button('Apply level').click();
    await visibleRows(['Weaving'], ['Advanced']);
    await button('Clear all').click();
    await first();

    await page.goto(pathToFileURL(path.join(preview, 'empty.html')).href);
    assert.equal(await button('Empty list').count(), 1);
    assert.equal(await button('Empty row').filter({ visible: true }).count(), 0);
    assert.deepEqual(errors, []);
    console.log('Native repeater: persisted text, Unicode and empty cells, row gap, pagination, named filters, clearing and empty repeater');
  } finally {
    await browser.close();
  }
}

if (!process.argv[2]) throw new Error('Pass the directory exported from the repeater fixture.');
run(path.resolve(process.argv[2])).catch(error => { console.error(error); process.exitCode = 1; });
