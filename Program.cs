using CurriculumVitae;
using CurriculumVitae.Services;
using CurriculumVitae.Components;
using Port992.Pdf;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.RegisterForJavaScript<App>("portfolio");
        builder.RootComponents.RegisterForJavaScript<CvDownload>("cv-download", "portfolioRendererReady");

        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
        builder.Services.AddScoped<IHtmlToPdfConverter, BrowserPdfConverter>();
        await builder.Build().RunAsync();
    }
}