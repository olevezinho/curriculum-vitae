using Port992.Pdf;
using Port992.Pdf.Peach;

namespace CurriculumVitae.Services;

/// <summary>Browser adapter: fetches only same-origin fonts on demand, then renders locally.</summary>
public sealed class BrowserPdfConverter(HttpClient http) : IHtmlToPdfConverter
{
    private byte[][]? fonts;

    public async Task<byte[]> ConvertAsync(string html, CancellationToken cancellationToken = default)
    {
        fonts ??= await Task.WhenAll(
            http.GetByteArrayAsync("fonts/LiberationSans-Regular.woff", cancellationToken),
            http.GetByteArrayAsync("fonts/LiberationSans-Bold.woff", cancellationToken));

        return await new PeachHtmlToPdfConverter(fonts).ConvertAsync(html, cancellationToken);
    }
}
