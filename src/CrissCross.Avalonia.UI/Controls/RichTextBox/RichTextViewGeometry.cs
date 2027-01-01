// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Finds text in the view that the editor shows: its pages, its formatted text, or the text of its text box.</summary>
internal static class RichTextViewGeometry
{
    /// <summary>The usual width of a letter, as a part of the font size.</summary>
    private const double LetterWidth = 0.6;

    /// <summary>The usual height of a line, as a part of the font size.</summary>
    private const double LineHeight = 1.4;

    /// <summary>Estimates the size of a letter before any text is shown.</summary>
    /// <param name="fontSize">The font size.</param>
    /// <returns>The size, at least 1 in each direction.</returns>
    internal static Size EstimateLetterSize(double fontSize) => new(Math.Max(1, fontSize * LetterWidth), Math.Max(1, fontSize * LineHeight));

    /// <summary>Estimates the position nearest a point before any text is shown.</summary>
    /// <param name="text">The text.</param>
    /// <param name="point">The point, from the start of the text.</param>
    /// <param name="fontSize">The font size.</param>
    /// <returns>The position, which is never inside a line ending.</returns>
    internal static int EstimatePosition(string text, Point point, double fontSize)
    {
        var letter = EstimateLetterSize(fontSize);
        var start = 0;
        for (var line = (int)(Math.Max(0, point.Y) / letter.Height); line > 0; line--)
        {
            var ending = text.IndexOf('\n', start);
            if (ending < 0)
            {
                return text.Length;
            }

            start = ending + 1;
        }

        var length = text.AsSpan(start).IndexOfAny('\r', '\n');
        var column = (int)Math.Round(Math.Max(0, point.X) / letter.Width, MidpointRounding.AwayFromZero);
        return start + Math.Min(column, length < 0 ? text.Length - start : length);
    }

    /// <summary>Finds the document position nearest a point.</summary>
    /// <param name="view">The view.</param>
    /// <param name="point">The point, in the coordinates of the view.</param>
    /// <returns>The position.</returns>
    internal static int GetPosition(Control view, Point point) => view switch
    {
        PagedDocumentPresenter pages => pages.GetDocumentPosition(point),
        FormattedTextPresenter formatted => formatted.GetDocumentPosition(point),
        _ => ((TextPresenter)view).TextLayout.HitTestPoint(point).TextPosition,
    };

    /// <summary>Finds the caret at a document position.</summary>
    /// <param name="view">The view.</param>
    /// <param name="offset">The position.</param>
    /// <returns>The caret, at least 1 wide, in the coordinates of the view.</returns>
    internal static Rect GetCaret(Control view, int offset)
    {
        var caret = view switch
        {
            PagedDocumentPresenter pages => pages.GetDocumentCaretRect(offset),
            FormattedTextPresenter formatted => formatted.GetDocumentCaretRect(offset),
            _ => ((TextPresenter)view).TextLayout.HitTestTextPosition(offset),
        };
        return caret.WithWidth(Math.Max(1, caret.Width));
    }

    /// <summary>Finds the places of a range of text.</summary>
    /// <param name="view">The view.</param>
    /// <param name="start">The first position.</param>
    /// <param name="length">The number of positions.</param>
    /// <returns>The rectangles, in the coordinates of the view.</returns>
    internal static IEnumerable<Rect> GetRange(Control view, int start, int length) => view switch
    {
        PagedDocumentPresenter pages => pages.GetDocumentRangeRectangles(start, length),
        FormattedTextPresenter formatted => formatted.GetDocumentRangeRectangles(start, length),
        _ => ((TextPresenter)view).TextLayout.HitTestTextRange(start, length),
    };

    /// <summary>Finds the positions where each line starts and ends.</summary>
    /// <param name="view">The view.</param>
    /// <returns>The lines, in reading order.</returns>
    internal static List<DocumentRange> GetLines(Control view)
    {
        if (view is PagedDocumentPresenter pages)
        {
            return pages.GetAutomationUnitRanges(pages: false);
        }

        if (view is FormattedTextPresenter formatted)
        {
            return formatted.GetAutomationLineRanges();
        }

        var lines = new List<DocumentRange>();
        var textLines = ((TextPresenter)view).TextLayout.TextLines;
        for (var index = 0; index < textLines.Count; index++)
        {
            var line = textLines[index];
            lines.Add(new(line.FirstTextSourceIndex, line.FirstTextSourceIndex + line.Length));
        }

        return lines;
    }
}
