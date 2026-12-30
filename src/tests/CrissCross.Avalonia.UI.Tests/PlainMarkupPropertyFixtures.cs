// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the plain markup tests share.</summary>
internal static class PlainMarkupPropertyFixtures
{
    /// <summary>The number of documents.</summary>
    internal const int Samples = 20_000;

    /// <summary>The most pieces in a row of pieces.</summary>
    internal const int MostPieces = 4;

    /// <summary>How deep elements are nested.</summary>
    internal const int Depth = 3;

    /// <summary>The most pieces of broken markup.</summary>
    internal const int MostScraps = 12;

    /// <summary>Text, references, breaks and pictures.</summary>
    internal static readonly Gen<string> Leaves = Gen.OneOf(
        Gen.OneOf(Gen.Const("a"), Gen.Const("b c"), Gen.Const(" "), Gen.Const("\n"), Gen.Const("\t"), Gen.Const("\u00E9"), Gen.Const("\U0001F600"), Gen.Const(">")), // e acute
        Gen.OneOf(Gen.Const("&amp;"), Gen.Const("&lt;"), Gen.Const("&gt;"), Gen.Const("&quot;"), Gen.Const("&nbsp;")),
        Gen.OneOf(Gen.Const("<br>"), Gen.Const("<br/>"), Gen.Const("<img src='p.png'>"), Gen.Const("<IMG alt=\"x>y\" src=\"a b\" />")));

    /// <summary>Properly nested markup.</summary>
    internal static readonly Gen<string> Flow = MakeFlow(Depth, holdsBlocks: true);

    /// <summary>Scraps which together make markup of any shape.</summary>
    internal static readonly Gen<string> Broken = Gen.OneOf(
        Leaves,
        Gen.OneOf(Gen.Const("<p>"), Gen.Const("</p>"), Gen.Const("<b>"), Gen.Const("</b>"), Gen.Const("<a href='u'>"), Gen.Const("</a>")),
        Gen.OneOf(Gen.Const("<table>"), Gen.Const("</table>"), Gen.Const("<tr>"), Gen.Const("</tr>"), Gen.Const("<td>"), Gen.Const("</td>"), Gen.Const("<ul>"), Gen.Const("<li>")),
        Gen.OneOf(Gen.Const("<div/>"), Gen.Const("<br style='page-break-before:always'>"), Gen.Const("<svg>"), Gen.Const("<!-- n -->"), Gen.Const("&copy;"), Gen.Const("\r\n")),
        Gen.OneOf(Gen.Const("<"), Gen.Const("&"), Gen.Const("<p x=y>"), Gen.Const("<img>"), Gen.Const("<style>p{}</style>"), Gen.Const("</br>"), Gen.Const("<h1>"), Gen.Const("</h1>")))
        .Array[0, MostScraps].Select(string.Concat);

    /// <summary>Reads markup both ways.</summary>
    /// <param name="html">The markup.</param>
    /// <param name="mustBePlain">Whether the one pass reading must give positions.</param>
    /// <returns>True when the one pass reading gives nothing where it may, or the same positions.</returns>
    internal static bool ReadsAsMarked(string html, bool mustBePlain)
    {
        var limits = ControlResourceLimits.Default;
        string drawn;
        try
        {
            drawn = HtmlDrawnTextMap.GetText(HtmlContentParser.Parse(html, limits));
        }
        catch (InvalidDataException)
        {
            // A table over a limit is never drawn, so it has no positions.
            return !mustBePlain;
        }

        if (HtmlDrawnTextMap.TryReadPlain(html, drawn) is not { } plain)
        {
            return !mustBePlain;
        }

        var marked = HtmlDrawnTextMap.MapMarked(html, drawn, limits);
        if (plain.Count != marked.Count)
        {
            return false;
        }

        for (var index = 0; index < plain.Count; index++)
        {
            if (plain[index] != marked[index])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Makes a row of properly nested elements.</summary>
    /// <param name="depth">How much deeper they may go.</param>
    /// <param name="holdsBlocks">Whether paragraphs, lists and tables may be written here.</param>
    /// <returns>The markup.</returns>
    internal static Gen<string> MakeFlow(int depth, bool holdsBlocks)
    {
        if (depth == 0)
        {
            return Leaves.Array[0, MostPieces].Select(string.Concat);
        }

        // A link is left out of the inline elements, because one link cannot be written inside another.
        var inline = Gen.Select(Gen.OneOf(Gen.Const("b"), Gen.Const("em"), Gen.Const("span"), Gen.Const("Strong")), MakeFlow(depth - 1, holdsBlocks: false), Drawn.Of)
            .Select(static (name, inside) => $"<{name}>{inside}</{name}>");
        var piece = Gen.OneOf(Leaves, inline);
        if (holdsBlocks)
        {
            var paragraph = Gen.Select(Gen.OneOf(Gen.Const("p"), Gen.Const("h2")), MakeFlow(depth - 1, holdsBlocks: false), Drawn.Of)
                .Select(static (name, inside) => $"<{name} style=\"text-align:left\">{inside}</{name}>");
            var division = MakeFlow(depth - 1, holdsBlocks: true).Select(static inside => $"<div>{inside}</div>");
            var list = MakeFlow(depth - 1, holdsBlocks: true).Array[0, MostPieces].Select(static items => Wrap("<ul>", "<li>", items, "</li>", "</ul>"));
            var rows = MakeFlow(depth - 1, holdsBlocks: true).Array[0, Depth].Select(static cells => Wrap("<tr>", "<td>", cells, "</td>", "</tr>")).Array[0, Depth];
            var table = Gen.Select(Gen.Bool, rows, Drawn.Of).Select(static (isSectioned, all) =>
                isSectioned ? $"<table><tbody>{string.Concat(all)}</tbody></table>" : $"<table>{string.Concat(all)}</table>");
            var link = MakeFlow(0, holdsBlocks: false).Select(static inside => $"<a href=\"u?a=1&amp;b=2\">{inside}</a>");
            piece = Gen.OneOf(piece, paragraph, division, list, table, link);
        }

        return piece.Array[0, MostPieces].Select(string.Concat);
    }

    /// <summary>Writes parts inside an element, each inside its own.</summary>
    /// <param name="open">The start of the outer element.</param>
    /// <param name="start">The start of each inner element.</param>
    /// <param name="parts">The parts.</param>
    /// <param name="end">The end of each inner element.</param>
    /// <param name="close">The end of the outer element.</param>
    /// <returns>The markup.</returns>
    internal static string Wrap(string open, string start, string[] parts, string end, string close)
    {
        var html = new StringBuilder(open);
        foreach (var part in parts)
        {
            _ = html.Append(start).Append(part).Append(end);
        }

        return html.Append(close).ToString();
    }
}
