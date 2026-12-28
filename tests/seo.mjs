import { chromium } from 'playwright';
import assert from 'node:assert/strict';

const url = 'http://127.0.0.1:8766/curriculum-vitae/';
const canonical = 'https://olevezinho.github.io/curriculum-vitae/';
const browser = await chromium.launch({ headless: true });
try {
    const context = await browser.newContext({ javaScriptEnabled: false });
    const page = await context.newPage();
    await page.goto(url);
    assert.equal(await page.locator('h1').count(), 1);
    assert.equal(await page.locator('h1').innerText(), 'Luís Filipe Costa Brochado');
    assert.equal(await page.locator('link[rel="canonical"]').getAttribute('href'), canonical);
    assert.match(await page.title(), /Angular/);
    assert.equal(await page.locator('meta[name="description"]').count(), 1);
    assert.equal(await page.locator('meta[property="og:url"]').getAttribute('content'), canonical);
    const schema = JSON.parse(await page.locator('script[type="application/ld+json"]').textContent());
    assert.equal(schema['@type'], 'ProfilePage');
    assert.equal(schema.mainEntity['@type'], 'Person');
    assert.ok(schema.mainEntity.knowsAbout.includes('Angular'));
    const experience = await page.locator('#experience').innerText();
    for (const word of ['Fuze Health / LetsGetChecked', 'Angular', 'Terraform', 'Kiro', 'GitHub Copilot'])
        assert.ok(experience.includes(word), word);
    assert.ok(await page.locator('#education').isVisible());
    assert.ok(await page.locator('#contact').isVisible());
    assert.equal(await page.locator('.static-pdf').isVisible(), false);
    const staticText = (await page.locator('main').innerText()).replace(/\s+/g, ' ').trim();
    const sitemap = await (await page.request.get(url + 'sitemap.xml')).text();
    assert.ok(sitemap.includes(canonical));
    const missing = await (await page.request.get(url + '404.html')).text();
    assert.match(missing, /noindex/);
    const ogImage = await page.locator('meta[property="og:image"]').getAttribute('content');
    assert.ok((await page.request.get(url + ogImage.slice(canonical.length))).ok());
    await context.close();

    const live = await browser.newPage();
    const requests = [];
    live.on('request', request => requests.push(request.url()));
    await live.goto(url);
    await live.waitForLoadState('networkidle');
    await live.getByRole('button', { name: 'Download CV (PDF)' }).waitFor({ timeout: 120000 });
    assert.equal(await live.locator('h1').count(), 1);
    assert.equal(await live.locator('.static-pdf').count(), 1);
    assert.ok(!requests.some(request => request.includes('/_framework/')), 'no runtime on initial load');
    assert.equal((await live.locator('main').innerText()).replace(/\s+/g, ' ').trim(), staticText);
    assert.equal(await live.locator('link[rel="canonical"]').count(), 1);
    const downloadPromise = live.waitForEvent('download', { timeout: 120000 });
    await live.getByRole('button', { name: 'Download CV (PDF)' }).click();
    assert.equal((await downloadPromise).suggestedFilename(), 'Luis-Filipe-Costa-Brochado-CV.pdf');
    assert.equal(await live.locator('h1').count(), 1);
    assert.equal((await live.locator('main').innerText()).replace(/\s+/g, ' ').trim(), staticText);
    assert.equal(await live.locator('link[rel="canonical"]').count(), 1);
    assert.ok(requests.some(request => request.includes('/curriculum-vitae/_framework/')));
    console.log('SEO and on-demand PDF validated at the GitHub Pages subpath.');
} finally {
    await browser.close();
}
