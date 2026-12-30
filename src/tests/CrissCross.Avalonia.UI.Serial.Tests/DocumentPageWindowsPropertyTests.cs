// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="DocumentPageWindows"/> and of the sheets that lay out only their window.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class DocumentPageWindowsPropertyTests
{
    /// <summary>The number of documents each property is given.</summary>
    private const int Samples = 40;

    /// <summary>The sheet width.</summary>
    private const double SheetWidth = 260;

    /// <summary>The sheet margin.</summary>
    private const double Margin = 10;

    /// <summary>The text size.</summary>
    private const double TextSize = 14;

    /// <summary>How far two measurements of one position may differ.</summary>
    private const double Tolerance = 0.01;

    /// <summary>How far layout rounding may move a paragraph laid out from another starting height: one pixel.</summary>
    private const double Rounding = 1.01;

    /// <summary>How far inside a caret a point is taken.</summary>
    private const double Inside = 0.25;

    /// <summary>Half of a caret's height.</summary>
    private const double Half = 0.5;

    /// <summary>Checks a window holds every paragraph the sheet shows, and one more on each side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Select_HoldsTheShownParagraphsAndOneMoreOnEachSide()
    {
        var paragraphs = Gen.Select(Gen.Int[1, 30], Gen.Int[1, 4], Drawn.Of).Array[1, 12];
        Gen.Select(paragraphs, Gen.Int[0, 500], Gen.Int[1, 200], Drawn.Of).Sample(
            static (shape, top, height) =>
            {
                var segments = new List<TextSegment>();
                var lines = new List<DocumentPageLayout.MeasuredLine>();
                var offsets = new List<int>();
                var tops = new List<double>();
                var offset = 0;
                var y = 0;
                foreach (var (length, count) in shape)
                {
                    offsets.Add(offset);
                    tops.Add(y);
                    segments.Add(new(new('a', length), offset));
                    segments.Add(new(Environment.NewLine, offset + length) { IsParagraphBreak = true });
                    for (var line = 0; line < count; line++)
                    {
                        var end = line == count - 1 ? offset + length + Environment.NewLine.Length : offset;
                        lines.Add(new(offset, end, length));
                        y += length;
                    }

                    offset += length + Environment.NewLine.Length;
                }

                var bottom = top + height;
                var firstShown = 0;
                var lastShown = 0;
                for (var index = 0; index < tops.Count; index++)
                {
                    firstShown = tops[index] <= top ? index : firstShown;
                    lastShown = tops[index] < bottom ? index : lastShown;
                }

                var from = Math.Max(0, firstShown - 1);
                var to = Math.Min(shape.Length - 1, Math.Max(firstShown, lastShown) + 1);
                var segmentsPerParagraph = segments.Count / shape.Length;

                var boundaries = DocumentPageWindows.FindBoundaries(segments, lines);
                var window = DocumentPageWindows.Select(boundaries, segments.Count, top, bottom, false);
                var taken = DocumentPageWindows.Take(segments, window.First, window.Count);

                return window.First == from * segmentsPerParagraph
                    && window.Count == (to - from + 1) * segmentsPerParagraph
                    && window.Start == offsets[from]
                    && window.End == (to == shape.Length - 1 ? int.MaxValue : offsets[to + 1])
                    && Math.Abs(window.Top - tops[from]) <= Tolerance
                    && taken.AsSpan().SequenceEqual(segments.GetRange(window.First, window.Count).ToArray());
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DocumentPageWindows.Take([new(string.Empty, 0)], 1, 1)).IsEmpty();
    }

    /// <summary>Checks the sheets place, hit and list every position as one presenter of the whole document does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Sheets_PlaceEveryPositionAsTheWholeDocumentDoes()
    {
        var words = Gen.Int[1, 30].Select(static count => new StringBuilder().Insert(0, "pump ", count).ToString());
        var block = Gen.OneOf(
            words.Select(static text => $"<p>{text}</p>"),
            words.Select(static text => $"<p style=\"text-align:right\">{text}</p>"),
            words.Select(static text => $"<h2>{text}</h2>"),
            words.Select(static text => $"<ul><li>{text}</li><li>valve</li></ul>"),
            words.Select(static text => $"<table><tbody><tr><td>{text}</td><td>alarm</td></tr></tbody></table>"),
            words.Select(static text => $"<p>{text}<br>{text}</p>"));
        Gen.Select(block.Array[1, 14], Gen.Int[120, 320], Drawn.Of).Sample(
            static (blocks, height) => CompareWithWholeDocument(string.Concat(blocks), height),
            iter: Samples,
            threads: 1);

        await Assert.That(CompareWithWholeDocument(string.Empty, SheetWidth)).IsTrue();
    }

    /// <summary>Checks a presenter covers the offsets of its window, and every offset without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Covers_TakesOnlyTheOffsetsOfTheWindow()
    {
        Gen.Select(Gen.Int[0, Samples], Gen.Int[0, Samples], Gen.Int[0, Samples], Drawn.Of).Sample(
            static (start, length, offset) =>
            {
                var windowed = new FormattedTextPresenter();
                windowed.Prepare(SheetWidth, new(0, 0, start, start + length, 0, false));
                return windowed.Covers(offset) == (offset >= start && offset < start + length) && new FormattedTextPresenter().Covers(offset);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new FormattedTextPresenter().Covers(0)).IsTrue();
    }

    /// <summary>Lays a document out on sheets and in one presenter, and compares them.</summary>
    /// <param name="html">The document.</param>
    /// <param name="height">The sheet height.</param>
    /// <returns>Whether every position agrees.</returns>
    private static bool CompareWithWholeDocument(string html, double height)
    {
        var document = new FlowDocument();
        document.SetText(html);
        var sheets = new PagedDocumentPresenter { Document = document, PageSize = new(SheetWidth, height), PagePadding = new(Margin), DefaultFontSize = TextSize };
        sheets.Measure(new(SheetWidth, double.PositiveInfinity));
        sheets.Arrange(new(sheets.DesiredSize));

        var whole = new FormattedTextPresenter
        {
            DefaultFontSize = TextSize,
            FontSize = TextSize,
            FontFamily = FontFamily.Default,
            DefaultForeground = Brushes.Black,
            Foreground = Brushes.Black,
            TextWrapping = TextWrapping.Wrap,
            Document = document,
        };
        const double ContentWidth = SheetWidth - Margin - Margin;
        var size = whole.MeasureDocument(ContentWidth);
        whole.Arrange(new(0, 0, ContentWidth, size.Height));

        var pages = sheets.GetAutomationUnitRanges(true);
        var bounds = sheets.CapturePageBounds();
        for (var page = 0; page < pages.Count; page++)
        {
            if (!ComparePage(sheets, whole, pages[page], bounds[page]))
            {
                return false;
            }
        }

        // A line that crosses two sheets is listed on both, so compare each distinct line once.
        var listed = Distinct(sheets.GetAutomationUnitRanges(false), int.MaxValue);

        // The empty line after a closing paragraph break starts at the end of the document, which no sheet covers.
        return listed.AsSpan().SequenceEqual(Distinct(whole.GetAutomationLineRanges(), document.Length));
    }

    /// <summary>Removes repeated lines, keeping their order.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="end">Lines from this offset on are left out.</param>
    /// <returns>Each line once.</returns>
    private static DocumentRange[] Distinct(List<DocumentRange> lines, int end)
    {
        var seen = new HashSet<DocumentRange>();
        var result = new List<DocumentRange>();
        foreach (var line in lines)
        {
            if (line.Start < end && seen.Add(line))
            {
                result.Add(line);
            }
        }

        return [.. result];
    }

    /// <summary>Compares the positions of one sheet.</summary>
    /// <param name="sheets">The sheets.</param>
    /// <param name="whole">The presenter of the whole document.</param>
    /// <param name="page">The offsets on the sheet.</param>
    /// <param name="bounds">The sheet.</param>
    /// <returns>Whether every position agrees.</returns>
    private static bool ComparePage(PagedDocumentPresenter sheets, FormattedTextPresenter whole, in DocumentRange page, in Rect bounds)
    {
        Vector? shift = null;
        for (var offset = page.Start; offset < page.End; offset++)
        {
            var expected = whole.GetDocumentCaretRect(offset);
            var actual = sheets.GetDocumentCaretRect(offset);
            var moved = actual.Position - expected.Position;
            shift ??= moved;
            if (Math.Abs(moved.X - shift.Value.X) > Tolerance || Math.Abs(moved.Y - shift.Value.Y) > Rounding
                || Math.Abs(actual.Height - expected.Height) > Tolerance || actual.Y < bounds.Y)
            {
                return false;
            }

            var hit = sheets.GetDocumentPosition(new(actual.X + Inside, actual.Y + (actual.Height * Half)));
            var wholeHit = whole.GetDocumentPosition(new(expected.X + Inside, expected.Y + (expected.Height * Half)));
            if (hit != Math.Clamp(wholeHit, page.Start, page.End))
            {
                return false;
            }
        }

        return shift is not { } distance || CompareSelection(sheets, whole, page, bounds, distance);
    }

    /// <summary>Compares the selection rectangles of one sheet.</summary>
    /// <param name="sheets">The sheets.</param>
    /// <param name="whole">The presenter of the whole document.</param>
    /// <param name="page">The offsets on the sheet.</param>
    /// <param name="bounds">The sheet.</param>
    /// <param name="distance">How far the sheet moves the document.</param>
    /// <returns>Whether the rectangles agree.</returns>
    private static bool CompareSelection(PagedDocumentPresenter sheets, FormattedTextPresenter whole, in DocumentRange page, in Rect bounds, Vector distance)
    {
        var selected = sheets.GetDocumentRangeRectangles(page.Start, page.End - page.Start);
        var wholeSelected = whole.GetDocumentRangeRectangles(page.Start, page.End - page.Start);
        var area = 0.0;
        foreach (var rectangle in selected)
        {
            area += rectangle.Width;
        }

        var wholeArea = 0.0;
        foreach (var rectangle in wholeSelected)
        {
            wholeArea += Math.Max(0, Math.Min(rectangle.Right, bounds.Width - Margin - Margin) - rectangle.X);
        }

        return Math.Abs(area - wholeArea) <= Tolerance
            && (selected.Count == 0 || Math.Abs(selected[0].X - wholeSelected[0].X - distance.X) <= Tolerance);
    }
}
