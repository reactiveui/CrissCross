// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Resolves footnotes against their body reference positions.</summary>
internal static class RichDocumentFootnotes
{
    /// <summary>Reads rendered footnotes in a body section.</summary>
    /// <param name="html">The source document.</param>
    /// <param name="section">The section range.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The referenced note bodies.</returns>
    internal static List<Note> Read(string html, in RichDocumentStructure.Section section, ControlResourceLimits limits)
    {
        // The projection checks the limits, so it comes before the parse of the whole source.
        var projection = HtmlTextProjection.Create(html, limits);
        var document = HtmlDocumentParser.Parse(html);
        var bodies = ReadBodies(document);
        var notes = new List<Note>();
        foreach (var element in document.FindAll(new HtmlMatch("a", "href")))
        {
            var href = element.GetAttribute("href");
            if (href is not { Length: > 1 } || href[0] != '#' || element.SourceIndex < 0 || !bodies.TryGetValue(href[1..], out var body))
            {
                continue;
            }

            var offset = projection.GetTextOffset(element.SourceIndex);
            if (offset >= section.Start && offset < section.End)
            {
                notes.Add(new(offset, body));
            }
        }

        return notes;
    }

    /// <summary>Reads note bodies stored outside body coordinates.</summary>
    /// <param name="document">The parsed source.</param>
    /// <returns>The note bodies by identifier.</returns>
    private static Dictionary<string, string> ReadBodies(HtmlNode document)
    {
        var bodies = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var element in document.FindAll(new HtmlMatch("template", "data-note-kind")))
        {
            if (element.GetAttribute("data-note-kind") == "footnote" && element.Id is { Length: > 0 } id)
            {
                bodies[id] = element is { TemplateContent: not null } template ? template.TemplateContent!.ToHtml() : element.InnerHtml;
            }
        }

        return bodies;
    }

    /// <summary>A footnote and the insertion position of its reference.</summary>
    /// <param name="Offset">The reference body offset.</param>
    /// <param name="Html">The note body.</param>
    internal readonly record struct Note(int Offset, string Html);
}
