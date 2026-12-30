// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the paged surface tests share.</summary>
internal static class PagedSurfacePropertyFixtures
{
    /// <summary>The number of documents sampled.</summary>
    internal const int Samples = 30;

    /// <summary>The most paragraphs in a document.</summary>
    internal const int Paragraphs = 14;

    /// <summary>The sheet width.</summary>
    internal const double PageWidth = 220;

    /// <summary>The sheet height.</summary>
    internal const double PageHeight = 140;

    /// <summary>The sheet margin.</summary>
    internal const double Margin = 30;

    /// <summary>A point far outside every sheet.</summary>
    internal const double Far = 100_000;

    /// <summary>Half of a caret's height.</summary>
    internal const double Half = 0.5;

    /// <summary>The most the weaker bytes of a blended colour are.</summary>
    internal const int Faded = 200;

    /// <summary>The most two weakened bytes of one colour differ by.</summary>
    internal const int Alike = 4;

    /// <summary>Where the third colour byte of a pixel is.</summary>
    internal const int LastColor = 2;

    /// <summary>The bytes in one pixel.</summary>
    internal const int BytesPerPixel = 4;

    /// <summary>Writes a number of short paragraphs.</summary>
    /// <param name="count">The number.</param>
    /// <returns>The markup.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string Body(int count) => string.Concat(Enumerable.Repeat("<p>abc def</p>", count));

    /// <summary>Lays out a document on small sheets.</summary>
    /// <param name="html">The markup.</param>
    /// <returns>The presenter.</returns>
    internal static PagedDocumentPresenter Show(string html)
    {
        var document = new FlowDocument();
        document.SetText(html);
        var presenter = new PagedDocumentPresenter { PageSize = new(PageWidth, PageHeight), PagePadding = new(Margin), Document = document };
        presenter.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
        presenter.Arrange(new(presenter.DesiredSize));
        return presenter;
    }

    /// <summary>Follows each letter's caret back to its offset.</summary>
    /// <param name="count">The number of paragraphs.</param>
    /// <param name="broken">Whether the document ends with a sheet after a page break.</param>
    /// <returns><see langword="true"/> when every letter leads back.</returns>
    internal static bool PlacesRoundTrip(int count, bool broken)
    {
        var presenter = Show(Body(count) + (broken ? "<p style=\"page-break-before:always\">ghi</p>" : string.Empty));
        var text = presenter.Document!.PlainText;
        for (var index = 0; index < text.Length; index++)
        {
            if (!char.IsLetter(text[index]))
            {
                continue;
            }

            var caret = presenter.GetDocumentCaretRect(index);
            if (presenter.GetDocumentPosition(new(caret.X + Half, caret.Y + (caret.Height * Half))) != index)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Compares sheets, lines and the ends of the document.</summary>
    /// <param name="count">The number of paragraphs.</param>
    /// <param name="broken">Whether the document ends with a sheet after a page break.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool RunsThrough(int count, bool broken)
    {
        var presenter = Show(Body(count) + (broken ? "<p style=\"page-break-before:always\">ghi</p>" : string.Empty));
        var length = presenter.Document!.Length;
        var sheets = presenter.GetAutomationUnitRanges(true);
        var lines = presenter.GetAutomationUnitRanges(false);
        var first = presenter.GetDocumentCaretRect(0);

        // Above the text of the first sheet is its start, and below the text of a sheet is its end.
        return Every.One(
            sheets.Count == presenter.PageCount,
            Ordered(sheets, length),
            Ordered(lines, length),
            lines.Count >= count,
            presenter.GetDocumentPosition(new(first.X, 0)) == 0,
            presenter.GetDocumentPosition(new(first.X, Margin + PageHeight - Margin - Half)) == sheets[0].End,
            presenter.GetDocumentPosition(new(first.X, Far)) <= length,
            presenter.GetVerticalDocumentPosition(0, true) == 0,
            presenter.GetVerticalDocumentPosition(length, false) == length,
            presenter.GetDocumentCaretRect(length).Height > 0,
            StepsThrough(presenter, length));
    }

    /// <summary>Moves down line by line to the end, and back up to the start.</summary>
    /// <param name="presenter">The presenter.</param>
    /// <param name="length">The document length.</param>
    /// <returns><see langword="true"/> when both ends are reached without going backwards.</returns>
    internal static bool StepsThrough(PagedDocumentPresenter presenter, int length)
    {
        var offset = 0;
        for (var step = 0; step < length && offset < length; step++)
        {
            var next = presenter.GetVerticalDocumentPosition(offset, false);
            if (next <= offset)
            {
                return false;
            }

            offset = next;
        }

        for (var step = 0; step < length && offset > 0; step++)
        {
            var next = presenter.GetVerticalDocumentPosition(offset, true);
            if (next >= offset)
            {
                return false;
            }

            offset = next;
        }

        return offset == 0;
    }

    /// <summary>Determines whether ranges start at the beginning, never go back and stay inside the document.</summary>
    /// <param name="ranges">The ranges.</param>
    /// <param name="length">The document length.</param>
    /// <returns><see langword="true"/> when they do.</returns>
    internal static bool Ordered(List<DocumentRange> ranges, int length)
    {
        var previous = 0;
        foreach (var (start, end) in ranges)
        {
            if (start < previous || end < start || end > length)
            {
                return false;
            }

            previous = end;
        }

        return ranges.Count > 0 && ranges[0].Start == 0;
    }

    /// <summary>Draws a caret or a composition and looks for its colour.</summary>
    /// <param name="hasCaret">Whether a caret brush is set.</param>
    /// <param name="hasText">Whether a text brush is set.</param>
    /// <param name="composing">Whether text is being composed.</param>
    /// <returns><see langword="true"/> when only the chosen colour is drawn.</returns>
    internal static bool DrawsCaret(bool hasCaret, bool hasText, bool composing)
    {
        var document = new FlowDocument();
        document.SetText("<p></p>");
        var presenter = new PagedDocumentPresenter { Document = document, ShowCaret = true, CaretBrush = hasCaret ? Brushes.Red : null, DefaultForeground = hasText ? Brushes.Lime : null };
        if (composing)
        {
            presenter.SetPreedit("mm", null, 0);
        }

        // Windows smooths each colour of a pixel on its own unless told not to, which leaves no pixel of composed text
        // in its own colour.
        TextOptions.SetTextRenderingMode(presenter, TextRenderingMode.Antialias);
        using var host = new ControlHost(presenter);
        Dispatcher.UIThread.RunJobs();
        using var frame = host.Window.CaptureRenderedFrame()!;
        using var pixels = frame.Lock();
        var bytes = new byte[pixels.RowBytes * pixels.Size.Height];
        Marshal.Copy(pixels.Address, bytes, 0, bytes.Length);

        // A thin line blends with the white sheet, so a colour is one full byte with the other two weakened alike.
        // The fringes of smoothed black text weaken them unalike.
        var red = Count(bytes, static (first, second, third) => Math.Max(first, third) == byte.MaxValue && IsWeakPair(second, Math.Min(first, third)));
        var green = Count(bytes, static (first, second, third) => second == byte.MaxValue && IsWeakPair(first, third));

        // Green is composed text, or the caret where the text brush stands in for a missing caret brush.
        return (red > 0) == hasCaret && (green > 0) == (hasText && (composing || !hasCaret));
    }

    /// <summary>Determines whether two colour bytes are both weak and alike.</summary>
    /// <param name="one">A byte.</param>
    /// <param name="other">The other byte.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    internal static bool IsWeakPair(byte one, byte other) => one < Faded && other < Faded && Math.Abs(one - other) <= Alike;

    /// <summary>Counts the pixels of a colour.</summary>
    /// <param name="pixels">The bytes of the pixels.</param>
    /// <param name="matches">Tells the colour from its three colour bytes.</param>
    /// <returns>The number of pixels.</returns>
    internal static int Count(byte[] pixels, Func<byte, byte, byte, bool> matches)
    {
        var count = 0;
        for (var index = 0; index < pixels.Length; index += BytesPerPixel)
        {
            if (matches(pixels[index], pixels[index + 1], pixels[index + LastColor]))
            {
                count++;
            }
        }

        return count;
    }
}
