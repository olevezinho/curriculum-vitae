using PeachPDF;
using PeachDrawing.Core;

namespace Port992.Pdf.Peach;

/// <summary>Managed HTML renderer. Supply font bytes explicitly on browser hosts.</summary>
public sealed class PeachHtmlToPdfConverter(IEnumerable<byte[]> fonts) : IHtmlToPdfConverter
{
    public async Task<byte[]> ConvertAsync(string html, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(html);
        cancellationToken.ThrowIfCancellationRequested();

        var generator = new PdfGenerator();
        foreach (var font in fonts)
        {
            using var fontStream = new MemoryStream(font, writable: false);
            await generator.AddFontFromStream(fontStream);
            cancellationToken.ThrowIfCancellationRequested();
        }

        // Do not let template content read the host's files or fetch remote assets.
        var config = new PdfGenerateConfig
        {
            PageSize = PageSize.A4,
            PageOrientation = PageOrientation.Portrait,
            AllowLocalFileAccess = false
        };

        // PeachPDF's renderer is synchronous once layout begins; cancellation is
        // cooperative at the boundaries rather than a promise to interrupt layout.
        var document = await generator.GeneratePdf(html, config);
        cancellationToken.ThrowIfCancellationRequested();
        using var output = new MemoryStream();
        document.Save(output);
        return output.ToArray();
    }
}
