using System.Net;
using System.Text;
using CurriculumVitae.Data;

namespace CurriculumVitae.Services;

public static class CvHtmlTemplate
{
    public static string Render()
    {
        var html = new StringBuilder("""
            <!DOCTYPE html>
            <html lang="en"><head><meta charset="utf-8">
            <title>Curriculum Vitae</title>
            <style>
            @page { size: A4; margin: 15mm; }
            body { font-family: "Liberation Sans", sans-serif; font-size: 10pt; line-height: 1.35; color: #182529; margin: 0; }
            h1 { font-size: 23pt; color: #102928; margin: 0 0 3pt; }
            h2 { font-size: 13pt; color: #12675e; border-bottom: 1px solid #97c4bc; margin: 14pt 0 6pt; break-after: avoid; }
            h3 { font-size: 11pt; margin: 0 0 1pt; }
            p { margin: 0 0 4pt; }
            .role { font-size: 12pt; font-weight: bold; color: #12675e; }
            .contact { color: #394b50; font-size: 9pt; }
            a { color: #12675e; text-decoration: none; }
            .entry { margin: 0 0 9pt; break-inside: avoid; page-break-inside: avoid; }
            .period { color: #526368; font-size: 9pt; }
            .tags { color: #365951; font-size: 9pt; }
            ul { margin: 2pt 0 4pt; padding-left: 15pt; }
            </style></head><body>
            """);
        html.Append("<h1>").Append(E(PortfolioData.Name)).Append("</h1>")
            .Append("<p class=\"role\">").Append(E(PortfolioData.Role)).Append("</p>")
            .Append("<p>").Append(E(PortfolioData.Intro)).Append("</p>")
            .Append("<p class=\"contact\">").Append(Link("mailto:" + PortfolioData.Email, PortfolioData.Email))
            .Append(" · ").Append(Link(PortfolioData.LinkedIn, "LinkedIn"))
            .Append(" · ").Append(Link(PortfolioData.GitHub, "GitHub"))
            .Append("</p><h2>Core skills</h2><p>").Append(E(string.Join(" · ", PortfolioData.CoreSkills))).Append("</p>");

        AppendEntries(html, "Professional experience", PortfolioData.Experience);
        AppendEntries(html, "Education", PortfolioData.Education);
        AppendEntries(html, "Academic projects", PortfolioData.AcademicProjects);
        AppendEntries(html, "Volunteering", PortfolioData.Volunteering);
        html.Append("<h2>Languages</h2><p>").Append(E(string.Join(" · ", PortfolioData.Languages)))
            .Append("</p><h2>Interests</h2><p>").Append(E(string.Join(" · ", PortfolioData.Interests)))
            .Append("</p></body></html>");
        return html.ToString();
    }

    private static void AppendEntries(StringBuilder html, string heading, IEnumerable<PortfolioEntry> entries)
    {
        html.Append("<h2>").Append(E(heading)).Append("</h2>");
        foreach (var entry in entries)
        {
            html.Append("<div class=\"entry\"><h3>").Append(E(entry.Title))
                .Append("</h3><p class=\"period\">").Append(E(entry.Period))
                .Append("</p><p>").Append(E(entry.Description)).Append("</p>");
            if (entry.Details.Length > 0)
            {
                html.Append("<ul>");
                foreach (var detail in entry.Details)
                    html.Append("<li>").Append(E(detail)).Append("</li>");
                html.Append("</ul>");
            }
            if (entry.Tags.Length > 0)
                html.Append("<p class=\"tags\">").Append(E(string.Join(" · ", entry.Tags))).Append("</p>");
            html.Append("</div>");
        }
    }

    private static string E(string value) => WebUtility.HtmlEncode(value);
    private static string Link(string uri, string label) => $"<a href=\"{E(uri)}\">{E(label)}</a>";
}
