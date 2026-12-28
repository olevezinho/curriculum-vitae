# V2 performance baseline (partial)

Issue #27. The existing production website was inspected before the redesign. These are repository artifact sizes, not browser transfer sizes or Lighthouse measurements. Source branch main at 2525db68166ed844356c9038ae3661839402195b.

| Published asset | Raw bytes |
|---|---:|
| MudBlazor.min.css | 540935 |
| MudBlazor.wasm | 206101 |
| MudBlazor.min.js | 47409 |
| Bootstrap CSS | 162720 |
| Open Iconic CSS | 9395 |
| Framework (raw files) | 6309871 |
| Framework (.br variants) | 1999625 |
| Framework (.gz variants) | 2411157 |

The existing page is approximately 6850 CSS pixels high at the inspected desktop viewport and has 9 H1 headings. Its initial HTML depends on Blazor startup for CV content.

## Remaining baseline work

Capture repeatable mobile and desktop Lighthouse runs against the original production deployment, with browser and throttling settings, actual transferred resource sizes and compression headers. Record screenshots and median LCP, CLS, FCP, TBT and scores. No lab scores or transfer savings are claimed here. Do this before deploying V2.

The technical changes are isolated on develop; production remains the comparison baseline.
