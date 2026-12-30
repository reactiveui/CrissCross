// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Net;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Preserves editor paper settings in native Word exports.</summary>
public partial class RichTextBox
{
    /// <summary>Supplies default section geometry when the body has no explicit sections.</summary>
    /// <returns>The body and its Word paper settings.</returns>
    private string GetDocxExportHtml()
    {
        var document = HtmlDocumentParser.Parse(HtmlDocumentNormalizer.Normalize(Html, normalizeWhitespace: false, Limits));
        if (document.Head is { } head && document.Body is { } body)
        {
            var definitions = head.FindAll(
                new HtmlMatch(TemplateElementName, "data-note-kind"),
                new HtmlMatch(TemplateElementName, PageRegionAttribute),
                new HtmlMatch(TemplateElementName, "data-docx-package"));
            foreach (var definition in definitions)
            {
                _ = body.AppendChild(definition);
            }
        }

        if (document.FindFirst(new HtmlMatch("section", "data-section-id")) is not null)
        {
            return document.DocumentElement!.OuterHtml;
        }

        RichDocumentStructure.ValidateGeometry(PageSize, PagePadding);
        var padding = string.Create(CultureInfo.InvariantCulture, $"{PagePadding.Left},{PagePadding.Top},{PagePadding.Right},{PagePadding.Bottom}");
        var width = PageSize.Width.ToString(CultureInfo.InvariantCulture);
        var height = PageSize.Height.ToString(CultureInfo.InvariantCulture);

        // A parsed HTML document always has a body or a frameset.
        var style = document.Body!.GetAttribute("style");
        var styleAttribute = style is null ? string.Empty : $" style=\"{WebUtility.HtmlEncode(style)}\"";
        return $"<section data-section-id=\"document\" data-page-width=\"{width}\" data-page-height=\"{height}\" data-page-padding=\"{padding}\"{styleAttribute}>"
            + $"{document.Body.InnerHtml}</section>";
    }
}
