using AngleSharp.Dom;
using Ganss.Xss;

namespace BunnyJobs.Infrastructure.Sources;

/// <summary>
/// Limpia el HTML de las descripciones para evitar XSS. Usa una lista de lo permitido:
/// todo lo demás (scripts, estilos, imágenes, eventos como onclick) se elimina.
/// </summary>
public static class JobHtmlSanitizer
{
    private static readonly HtmlSanitizer Sanitizer = CreateSanitizer();

    public static string Sanitize(string html) => Sanitizer.Sanitize(html);

    private static HtmlSanitizer CreateSanitizer()
    {
        var sanitizer = new HtmlSanitizer(new HtmlSanitizerOptions
        {
            AllowedTags = new HashSet<string>
            {
                "p", "br", "div", "span", "h2", "h3", "h4", "ul", "ol", "li",
                "strong", "b", "em", "i", "u", "sup", "sub", "blockquote", "pre", "code", "a"
            },
            AllowedAttributes = new HashSet<string> { "href" },
            AllowedSchemes = new HashSet<string> { "http", "https", "mailto" }
        });

        sanitizer.PostProcessNode += (_, e) =>
        {
            if (e.Node is IElement { LocalName: "a" } link)
            {
                link.SetAttribute("target", "_blank");
                link.SetAttribute("rel", "noopener noreferrer nofollow");
            }
        };

        return sanitizer;
    }
}
