import { chromium } from 'playwright';
import { readFile } from 'node:fs/promises';
import assert from 'node:assert/strict';

const browser = await chromium.launch({ headless: true });
try {
    const page = await browser.newPage({ acceptDownloads: true });
    page.on('console', message => console.log('browser:', message.text()));
    page.on('pageerror', error => console.error('page error:', error));
    const requests = [];
    page.on('request', request => requests.push(request.url()));
    await page.goto('http://127.0.0.1:8765/');
    const button = page.getByRole('button', { name: 'Download CV (PDF)' });
    await button.waitFor();
    await page.waitForLoadState('networkidle');
    assert.ok(await button.isEnabled(), 'download must be available before WASM boots');
    assert.ok(!requests.some(url => url.includes('/_framework/')), 'no .NET runtime or PDF assemblies before export');
    const hero = await page.locator('#top').elementHandle();
    const main = await page.locator('main').elementHandle();
    assert.ok(!requests.some(url => url.includes('/fonts/Liberation')), 'fonts must not load before export');
    const downloadPromise = page.waitForEvent('download', { timeout: 120000 });
    await button.click();
    const download = await downloadPromise;
    assert.ok(requests.some(url => url.includes('/_framework/')), 'export must start the runtime');
    assert.ok(requests.some(url => url.includes('/fonts/Liberation')), 'export must fetch the fonts');
    assert.ok(await page.evaluate(el => el === document.querySelector('#top'), hero), 'hero must not be remounted');
    assert.ok(await page.evaluate(el => el === document.querySelector('main'), main), 'CV must not be remounted');
    assert.equal(download.suggestedFilename(), 'Luis-Filipe-Costa-Brochado-CV.pdf');
    await download.saveAs('/tmp/cv-export.pdf');
    const bytes = await readFile('/tmp/cv-export.pdf');
    assert.equal(bytes.subarray(0, 5).toString(), '%PDF-');
    assert.ok(bytes.length > 1000, 'PDF should contain rendered content');
    assert.ok(requests.every(url => url.startsWith('http://127.0.0.1:8765/') || url.startsWith('blob:')), 'export must not contact remote services');
    // A second export reuses the already-started engine.
    await button.waitFor();
    const count = requests.filter(url => url.includes('/_framework/')).length;
    const repeat = page.waitForEvent('download', { timeout: 120000 });
    await button.click();
    assert.equal((await repeat).suggestedFilename(), download.suggestedFilename());
    assert.equal(requests.filter(url => url.includes('/_framework/')).length, count);
    console.log('PDF bytes:', bytes.length);
} finally {
    await browser.close();
}
