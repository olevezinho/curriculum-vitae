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

## Client-side PDF export

The Download CV button renders the current PortfolioData as a self-contained HTML document, then converts it to PDF with PeachPDF 0.10.2 in the existing browser WebAssembly runtime. No server, print dialog or pre-generated PDF is used.

- `src/Pdf.Abstractions`: dependency-free .NET Standard 2.0 conversion contract.
- `src/Pdf.Peach`: .NET 10 adapter with no Blazor dependency; reusable in other .NET apps.
- `Services/BrowserPdfConverter.cs`: downloads same-origin font files only when requested.
- `Services/CvHtmlTemplate.cs`: CV-specific, HTML-encoded A4 template.
- `wwwroot/js/cv-download.js`: browser download only; PDF bytes are generated in C#.

Font assets are Liberation Sans WOFF 1.0 from the PeachPDF v0.10.2 repository, distributed with their OFL notice. The renderer is BSD-3-Clause; see `wwwroot/licenses/` for accompanying notices. Portions of the font engine are based on the work of the FreeType Project (https://www.freetype.org/). All rights reserved.

The export runs on the browser UI thread; complex documents can briefly block interaction. The renderer assemblies are initially bundled with the app; lazy-loading them is a follow-up optimization. HTML must be self-contained (inline CSS and data URI resources); this example does not enable remote resource fetching or script execution.

## License

MIT — see LICENSE.md.

## Original project articles

- https://medium.com/@lfilipecosta3/c-convert-your-resume-to-html-with-blazor-wasm-and-chatgpt-cb32c2eb5115
- https://medium.com/@lfilipecosta3/c-converting-a-resume-to-html-with-blazor-wasm-and-chatgpt-pt-2-bdf7d0ea36e9

## Acknowledgments

The original CV was developed with the help of ChatGPT and .NET Conf 2022 inspiration.
