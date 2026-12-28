using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using CurriculumVitae.Data;

if (args.Length != 1)
    throw new ArgumentException("Expected the published wwwroot directory.");

var root = Path.GetFullPath(args[0]);
var index = Path.Combine(root, "index.html");
var source = File.ReadAllText(index);
var html = ReplaceRegion(source, "seo-head", Head());
html = ReplaceRegion(html, "seo-body", Body());
File.WriteAllText(index, html, new UTF8Encoding(false));

XNamespace sitemap = "http://www.sitemaps.org/schemas/sitemap/0.9";
new XDocument(new XElement(sitemap + "urlset",
    new XElement(sitemap + "url", new XElement(sitemap + "loc", PortfolioData.SiteUrl))))
    .Save(Path.Combine(root, "sitemap.xml"));

// A one-page site uses anchors, not client-side routes. Unknown URLs must remain 404s.
File.WriteAllText(Path.Combine(root, "404.html"), $$"""
    <!doctype html><html lang="en"><head><meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <meta name="robots" content="noindex"><title>Page not found</title></head>
    <body><main><h1>Page not found</h1><p><a href="{{E(PortfolioData.SiteUrl)}}">Return to the portfolio</a></p></main></body></html>
    """);
Console.WriteLine("Generated indexable portfolio HTML, sitemap.xml and 404.html.");

static string E(string value) => WebUtility.HtmlEncode(value);

static string ReplaceRegion(string input, string name, string content)
{
    var startMarker = $"<!-- {name}:start -->";
    var endMarker = $"<!-- {name}:end -->";
    var start = input.IndexOf(startMarker, StringComparison.Ordinal);
    var end = input.IndexOf(endMarker, StringComparison.Ordinal);
    if (start < 0 || end < start || input.IndexOf(startMarker, start + startMarker.Length, StringComparison.Ordinal) >= 0)
        throw new InvalidOperationException($"Missing or ambiguous {name} markers in published index.html.");
    return input[..(start + startMarker.Length)] + "\n" + content + "\n" + input[end..];
}

static string Head()
{
    var url = PortfolioData.SiteUrl;
    var image = url + "curriculum-vitae/profile-pic.webp";
    var title = PortfolioData.SeoTitle;
    var description = PortfolioData.SeoDescription;
    var schema = new Dictionary<string, object>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "ProfilePage",
        ["@id"] = url + "#profile",
        ["url"] = url,
        ["name"] = title,
        ["description"] = description,
        ["mainEntity"] = new Dictionary<string, object>
        {
            ["@type"] = "Person",
            ["@id"] = url + "#person",
            ["name"] = PortfolioData.Name,
            ["jobTitle"] = PortfolioData.Role,
            ["url"] = url,
            ["image"] = image,
            ["description"] = PortfolioData.Intro,
            ["sameAs"] = new[] { PortfolioData.LinkedIn, PortfolioData.GitHub, PortfolioData.Linktree },
            ["knowsAbout"] = PortfolioData.CoreSkills
        }
    };
    return $$"""
        <title>{{E(title)}}</title>
        <meta name="description" content="{{E(description)}}">
        <link rel="canonical" href="{{E(url)}}">
        <meta name="robots" content="index, follow, max-image-preview:large">
        <meta property="og:type" content="profile">
        <meta property="og:title" content="{{E(title)}}">
        <meta property="og:description" content="{{E(description)}}">
        <meta property="og:url" content="{{E(url)}}">
        <meta property="og:image" content="{{E(image)}}">
        <meta property="og:image:alt" content="Portrait of {{E(PortfolioData.Name)}}">
        <meta name="twitter:card" content="summary">
        <meta name="twitter:title" content="{{E(title)}}">
        <meta name="twitter:description" content="{{E(description)}}">
        <meta name="twitter:image" content="{{E(image)}}">
        <meta name="twitter:image:alt" content="Portrait of {{E(PortfolioData.Name)}}">
        <script type="application/ld+json">{{JsonSerializer.Serialize(schema)}}</script>
        """;
}

static string Body()
{
    var html = new StringBuilder($$"""
        <a class="skip-link" href="#main-content">Skip to content</a>
        <nav class="site-nav" aria-label="Main navigation"><div class="container nav-content">
        <a class="brand" href="#top" aria-label="Back to top">LC<span>.</span></a>
        <ul class="nav-links"><li><a href="#experience">Experience</a></li><li><a href="#skills">Skills</a></li>
        <li><a href="#education">Education</a></li><li><a href="#about">About</a></li><li><a href="#contact">Contact</a></li></ul></div></nav>
        <header class="hero" id="top"><div class="container hero-grid"><div class="hero-copy">
        <div class="hero-identity"><img class="hero-portrait" src="curriculum-vitae/profile-pic.webp" alt="Portrait of {{E(PortfolioData.Name)}}" width="400" height="400" fetchpriority="high">
        <p class="eyebrow">{{E(PortfolioData.Headline)}}</p></div>
        <h1>{{E(PortfolioData.Name)}}</h1>
        <p class="hero-role">{{E(PortfolioData.Role)}}<span class="hero-cursor" aria-hidden="true">_</span></p>
        <p class="hero-intro">{{E(PortfolioData.Intro)}}</p>
        <div class="hero-actions"><div id="pdf-island"><button type="button" class="button button-primary cv-download static-pdf" id="pdf-trigger"><svg class="loading-progress" aria-hidden="true"><circle r="40%" cx="50%" cy="50%"></circle><circle r="40%" cx="50%" cy="50%"></circle></svg><span>Download CV (PDF)</span></button><p id="pdf-startup-status" class="cv-download-status" role="status" hidden></p><div id="pdf-component"></div></div>
        <a class="button button-secondary" href="#experience">Explore experience</a>
        <a class="button button-secondary" href="#contact">Get in touch</a></div>
        </div></div></header>
        <main id="main-content" class="container main-content" tabindex="-1">
        """);
    Entries(html, "experience", "Professional experience", PortfolioData.Experience);
    html.Append("<section class=\"section\" id=\"skills\" aria-labelledby=\"skills-heading\"><h2 id=\"skills-heading\">Technical expertise</h2>");
    Tags(html, PortfolioData.CoreSkills);
    html.Append("</section>");
    Entries(html, "education", "Education", PortfolioData.Education);
    Entries(html, "academic-projects", "Academic projects", PortfolioData.AcademicProjects);
    Entries(html, "volunteering", "Volunteering", PortfolioData.Volunteering);
    html.Append($$"""
        <section class="section" id="about" aria-labelledby="about-heading"><h2 id="about-heading">About me</h2>
        <p>{{E(PortfolioData.About)}}</p><div class="about-grid"><div><h3>Languages</h3>
        """);
    Tags(html, PortfolioData.Languages, "Languages");
    html.Append("</div><div><h3>Interests</h3>");
    Tags(html, PortfolioData.Interests, "Interests");
    html.Append($$"""
        </div></div></section>
        <section class="section contact-section" id="contact" aria-labelledby="contact-heading">
        <div><h2 id="contact-heading">Get in touch</h2><p>Find me on GitHub, LinkedIn or send me an email.</p></div>
        <ul class="contact-links"><li><a class="button button-primary" href="mailto:{{E(PortfolioData.Email)}}">Email</a></li>
        <li><a class="button button-secondary" href="{{E(PortfolioData.LinkedIn)}}">LinkedIn</a></li>
        <li><a class="button button-secondary" href="{{E(PortfolioData.GitHub)}}">GitHub</a></li>
        <li><a class="button button-secondary" href="{{E(PortfolioData.Linktree)}}">More links</a></li></ul>
        </section></main>
        <footer class="site-footer"><div class="container footer-content"><span>{{E(PortfolioData.Name)}}</span>
        <a href="https://github.com/olevezinho/curriculum-vitae">Built with .NET and Blazor WebAssembly · Source code</a></div></footer>
        """);
    return html.ToString();
}

static void Entries(StringBuilder html, string id, string title, PortfolioEntry[] entries)
{
    html.Append($"<section class=\"section\" id=\"{E(id)}\" aria-labelledby=\"{E(id)}-heading\"><div class=\"section-header\"><h2 id=\"{E(id)}-heading\">{E(title)}</h2></div><div class=\"entry-list\">");
    foreach (var entry in entries)
    {
        html.Append($"<article class=\"entry\"><p class=\"entry-period\">{E(entry.Period)}</p><div class=\"entry-content\"><h3>{E(entry.Title)}</h3>");
        if (entry.Details.Length > 0)
        {
            html.Append("<ul class=\"entry-roles\">");
            foreach (var detail in entry.Details) html.Append($"<li>{E(detail)}</li>");
            html.Append("</ul>");
        }
        html.Append($"<p class=\"entry-description\">{E(entry.Description)}</p>");
        Tags(html, entry.Tags);
        html.Append("</div></article>");
    }
    html.Append("</div></section>");
}

static void Tags(StringBuilder html, string[] tags, string label = "Technologies and skills")
{
    if (tags.Length == 0) return;
    html.Append($"<ul class=\"tag-list\" aria-label=\"{E(label)}\">");
    foreach (var tag in tags) html.Append($"<li>{E(tag)}</li>");
    html.Append("</ul>");
}
