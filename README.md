# Curriculum Vitae — Blazor WebAssembly

Personal CV and engineering portfolio, built with C# and standalone Blazor WebAssembly.

- Production: https://olevezinho.github.io/curriculum-vitae/
- V2 development is isolated on the develop branch.

## Development

Requires the .NET 8 SDK for this initial refactor; the .NET 10 upgrade is tracked separately in #29.

```sh
dotnet restore
dotnet run
dotnet publish -c Release -o release
```

The application uses native HTML, CSS and first-party Razor components. No third-party UI package is needed. The existing GitHub Pages deployment remains the production mechanism.

- Portfolio content: Data/PortfolioData.cs
- Reusable components: Components/
- Theme tokens: wwwroot/css/tokens.css
- Application styles: wwwroot/css/app.css

The original HTML template under Templates/ is historical and not used by the running application.

## License

MIT — see LICENSE.md.

## Original project articles

- https://medium.com/@lfilipecosta3/c-convert-your-resume-to-html-with-blazor-wasm-and-chatgpt-cb32c2eb5115
- https://medium.com/@lfilipecosta3/c-converting-a-resume-to-html-with-blazor-wasm-and-chatgpt-pt-2-bdf7d0ea36e9

## Acknowledgments

The original CV was developed with the help of ChatGPT and .NET Conf 2022 inspiration.
