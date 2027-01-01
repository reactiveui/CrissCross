// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the presenter edge tests share.</summary>
internal static class PresenterEdgePropertyFixtures
{
    /// <summary>The number of documents sampled.</summary>
    internal const int Samples = 30;

    /// <summary>The most blocks in a document.</summary>
    internal const int Blocks = 4;

    /// <summary>The number of kinds of block.</summary>
    internal const int Kinds = 5;

    /// <summary>The width of the asset image.</summary>
    internal const double AssetWidth = 3;

    /// <summary>The height of the asset image.</summary>
    internal const double AssetHeight = 2;

    /// <summary>The width documents are measured at.</summary>
    internal const double Width = 400;

    /// <summary>Makes a presenter over a document.</summary>
    /// <param name="blocks">The kind of each block.</param>
    /// <returns>The presenter.</returns>
    internal static FormattedTextPresenter Create(int[] blocks)
    {
        var html = new System.Text.StringBuilder();
        foreach (var block in blocks)
        {
            _ = html.Append(Block(block));
        }

        var document = new FlowDocument();
        document.SetText(html.ToString());
        var presenter = new FormattedTextPresenter { Document = document };
        presenter.UpdateInlines();
        return presenter;
    }

    /// <summary>Writes one kind of block.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The markup.</returns>
    internal static string Block(int kind)
    {
        string[] blocks =
        [
            "<p>one two</p>",
            "<p style=\"text-align:center\">three</p>",
            "<p style=\"text-align:right\"><a href=\"https://example.com/\">four</a></p>",
            "<table><tr><td>five</td><td style=\"text-align:right\"><a href=\"https://example.com/\">six</a></td></tr></table>",
            "<p><img src=\"nothing\" width=\"10\" height=\"10\"></p>",
        ];
        return blocks[kind];
    }

    /// <summary>Compares each run of "a", bold "b", italic "c" and large red "d" with the formatting it was written with.</summary>
    /// <param name="presenter">The presenter that shows them.</param>
    /// <returns><see langword="true"/> when all four are there and none has the formatting of the presenter instead.</returns>
    internal static bool HasFormatting(FormattedTextPresenter presenter)
    {
        var plain = Describe(presenter.DefaultForeground ?? presenter.Foreground);
        var shown = new System.Text.StringBuilder();
        foreach (var inline in presenter.Inlines!)
        {
            if (inline is Run { Text: "a" or "b" or "c" or "d" } run)
            {
                _ = shown.Append(System.Globalization.CultureInfo.InvariantCulture, $"{run.Text} {run.FontWeight} {run.FontStyle} {run.FontSize} {Describe(run.Foreground)};");
            }
        }

        return shown.ToString() == $"a Normal Normal 14 {plain};b Bold Normal 14 {plain};c Normal Italic 14 {plain};d Normal Normal 20 {Describe(Brushes.Red)};";
    }

    /// <summary>Gets the color of a brush.</summary>
    /// <param name="brush">The brush.</param>
    /// <returns>The color, or an empty string.</returns>
    internal static string Describe(IBrush? brush) => (brush as ISolidColorBrush)?.Color.ToString() ?? string.Empty;

    /// <summary>Compares the measured line ranges with the document.</summary>
    /// <param name="blocks">The kind of each block.</param>
    /// <returns><see langword="true"/> when they are ordered and stay inside it.</returns>
    internal static bool RangesAreOrdered(int[] blocks)
    {
        var presenter = Create(blocks);
        var unplaced = presenter.GetDocumentCaretRect(1);
        _ = presenter.MeasureDocument(Width);
        var size = presenter.MeasureDocument(double.PositiveInfinity);
        presenter.Arrange(new(size));
        var length = presenter.Document!.Segments[^1].EndIndex;
        var ranges = presenter.GetAutomationLineRanges();
        var previous = 0;
        foreach (var (start, end) in ranges)
        {
            if (start < previous || end < start || end > length)
            {
                return false;
            }

            previous = start;
        }

        var measured = presenter.GetMeasuredDocumentLines();
        return ranges.Count > 0 && ranges[0].Start == 0 && measured.Count > 0 && unplaced.Height > 0;
    }
}
