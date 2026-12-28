# Curriculum Vitae — Blazor WebAssembly

Personal CV and engineering portfolio, built with C# and standalone Blazor WebAssembly.

- Production: https://olevezinho.github.io/curriculum-vitae/
- V2 development is isolated on the develop branch.

## Development

Requires the .NET 10 SDK.

```sh
dotnet restore CurriculumVitae.csproj
dotnet run --project CurriculumVitae.csproj
dotnet publish CurriculumVitae.csproj -c Release -o release
```

The application uses native HTML, CSS and first-party Razor components. No third-party UI package is needed. The existing GitHub Pages deployment remains the production mechanism.

- Portfolio content: Data/PortfolioData.cs
- Reusable components: Components/
- Theme tokens: wwwroot/css/tokens.css
- Application styles: wwwroot/css/app.css

The original HTML template under Templates/ is historical and not used by the running application.

## Search engine optimisation

Release publishing runs the dependency-free .NET 10 static-site generator in `src/Portfolio.StaticSite`.
It reads the same `PortfolioData.cs` used by Blazor and PDF export, creates a complete visible
HTML CV in the published index, and emits canonical, Open Graph, Twitter and ProfilePage/Person JSON-LD metadata, sitemap.xml and a genuine 404 page. The published HTML remains the permanent visible page. Blazor WebAssembly and PeachPDF start only when the visitor clicks Download CV (PDF). The first click generates the PDF automatically; subsequent exports reuse the same runtime.

The static renderer shares content and styles with the Razor development preview, but its HTML structure is maintained separately. Update both if changing the layout. `dotnet run` renders the Razor preview; publish and serve `release/wwwroot` to test the production static-first loading behavior. GitHub Pages serves the site at the repository subpath; the deployment rewrites the base href. Submit the production sitemap in Google Search Console after deployment. A robots.txt file under a project subpath is not authoritative for the host, so this site relies on the page-level robots directive and sitemap instead.

## Client-side PDF export

The Download CV button renders the current PortfolioData as a self-contained HTML document, then converts it to PDF with PeachPDF 0.10.2 in an on-demand browser WebAssembly runtime. No server, print dialog or pre-generated PDF is used.

- `src/Pdf.Abstractions`: dependency-free .NET Standard 2.0 conversion contract.
- `src/Pdf.Peach`: .NET 10 adapter with no Blazor dependency; reusable in other .NET apps.
- `Services/BrowserPdfConverter.cs`: downloads same-origin font files only when requested.
- `Services/CvHtmlTemplate.cs`: CV-specific, HTML-encoded A4 template.
- `wwwroot/js/portfolio.js`: starts the runtime and mounts only the PDF Razor component on demand.
- `wwwroot/js/cv-download.js`: browser download only; PDF bytes are generated in C#.

Font assets are Liberation Sans WOFF 1.0 from the PeachPDF v0.10.2 repository, distributed with their OFL notice. The renderer is BSD-3-Clause; see `wwwroot/licenses/` for accompanying notices. Portions of the font engine are based on the work of the FreeType Project (https://www.freetype.org/). All rights reserved.

The export runs on the browser UI thread; complex documents can briefly block interaction. The runtime and renderer assemblies are published with the app but are not requested before export. The first export therefore includes runtime startup time; reading the CV does not. HTML must be self-contained (inline CSS and data URI resources); this example does not enable remote resource fetching or script execution.

## License

MIT — see LICENSE.md.

## Original project articles

- https://medium.com/@lfilipecosta3/c-convert-your-resume-to-html-with-blazor-wasm-and-chatgpt-cb32c2eb5115
- https://medium.com/@lfilipecosta3/c-converting-a-resume-to-html-with-blazor-wasm-and-chatgpt-pt-2-bdf7d0ea36e9

## Acknowledgments

The original CV was developed with the help of ChatGPT and .NET Conf 2022 inspiration.
