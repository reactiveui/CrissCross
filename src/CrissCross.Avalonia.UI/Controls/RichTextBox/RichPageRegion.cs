// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Resolves page region variants and dynamic page fields.</summary>
internal sealed class RichPageRegion
{
    /// <summary>The attribute that names the page region a template holds.</summary>
    private const string RegionAttribute = "data-page-region";

    /// <summary>The attribute that names the section a template belongs to.</summary>
    private const string SectionAttribute = "data-section-id";

    /// <summary>The variant content.</summary>
    private readonly Dictionary<string, string> _variants = [with(StringComparer.Ordinal)];

    /// <summary>Reads a section's page region variants with document fallbacks.</summary>
    /// <param name="document">The parsed source.</param>
    /// <param name="id">The section identifier.</param>
    /// <param name="kind">The header or footer region kind.</param>
    /// <returns>The resolved variants.</returns>
    internal static RichPageRegion Read(HtmlNode document, string id, string kind)
    {
        var region = new RichPageRegion();
        var templates = document.FindAll(new HtmlMatch("template", RegionAttribute));
        foreach (var element in templates)
        {
            if (element.GetAttribute(RegionAttribute) == kind && string.IsNullOrEmpty(element.GetAttribute(SectionAttribute)))
            {
                region.Add(element);
            }
        }

        foreach (var element in templates)
        {
            if (element.GetAttribute(RegionAttribute) == kind && element.GetAttribute(SectionAttribute) == id)
            {
                region.Add(element);
            }
        }

        return region;
    }

    /// <summary>Renders dynamic fields into a standalone page region.</summary>
    /// <param name="html">The region source.</param>
    /// <param name="page">The one-based physical sheet number.</param>
    /// <param name="total">The measured total sheet count.</param>
    /// <returns>The resolved HTML.</returns>
    internal static string RenderFields(string html, int page, int total)
    {
        var document = HtmlDocumentParser.Parse(html);
        foreach (var field in document.FindAll(new HtmlMatch(null, "data-page-field")))
        {
            var number = field.GetAttribute("data-page-field") switch
            {
                "PAGE" => page,
                "NUMPAGES" => total,
                _ => 0,
            };
            if (number > 0)
            {
                field.TextContent = number.ToString(CultureInfo.InvariantCulture);
            }
        }

        // A parsed document always has a body or a frameset.
        return document.Body!.InnerHtml;
    }

    /// <summary>Selects the first-page or parity variant, falling back to default.</summary>
    /// <param name="page">The one-based physical sheet number.</param>
    /// <param name="first">Whether this is the section's first sheet.</param>
    /// <returns>The selected region HTML.</returns>
    internal string Select(int page, bool first)
    {
        if (first && _variants.TryGetValue("first", out var firstHtml))
        {
            return firstHtml;
        }

        return _variants.TryGetValue((page & 1) == 0 ? "even" : "odd", out var html) ? html : _variants.GetValueOrDefault("default") ?? string.Empty;
    }

    /// <summary>Adds one variant, treating unmarked templates as default.</summary>
    /// <param name="element">The region template.</param>
    private void Add(HtmlNode element) => _variants[element.GetAttribute("data-page-variant") ?? "default"] =
        element is { TemplateContent: not null } template ? template.TemplateContent!.ToHtml() : element.InnerHtml;
}
