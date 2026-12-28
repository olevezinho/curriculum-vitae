using System.Threading;
using System.Threading.Tasks;

namespace Port992.Pdf;

/// <summary>Converts self-contained HTML to PDF bytes, without a UI or transport dependency.</summary>
public interface IHtmlToPdfConverter
{
    Task<byte[]> ConvertAsync(string html, CancellationToken cancellationToken = default);
}
