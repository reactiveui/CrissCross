// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Point = Avalonia.Point;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the presenter mapping tests share.</summary>
internal static class PresenterMappingPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>The most lines.</summary>
    internal const int Lines = 4;

    /// <summary>A distance inside a letter from its left edge.</summary>
    internal const double Inside = 1;

    /// <summary>A width wide enough for every line.</summary>
    internal const double Wide = 600;

    /// <summary>Lines of one to six letters.</summary>
    internal static readonly Gen<string[]> Text = Gen.String[Gen.Char['a', 'z'], 1, 6].Array[1, Lines];

    /// <summary>Presses and releases the left button at a place on a control.</summary>
    /// <param name="host">The window.</param>
    /// <param name="control">The control.</param>
    /// <param name="point">The place on the control.</param>
    internal static void Click(ControlHost host, global::Avalonia.Controls.Control control, Point point)
    {
        var position = host.GetPosition(control, point.X, point.Y);
        host.Window.MouseDown(position, MouseButton.Left);
        host.Window.MouseUp(position, MouseButton.Left);
    }

    /// <summary>Compares every mapping of the continuous view.</summary>
    /// <param name="lines">The lines of the document.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool Maps(string[] lines)
    {
        var document = new FlowDocument();
        var presenter = new ExposedPresenter { Document = document, TextWrapping = TextWrapping.Wrap };
        using ControlHost host = new(presenter);
        document.SetText(string.Join('\n', lines));
        presenter.UpdateInlines();
        var narrow = presenter.MeasureDocument(Inside);
        var wide = presenter.MeasureDocument(Wide);
        host.Window.UpdateLayout();
        var text = document.PlainText;
        return Every.One(
            LettersMap(presenter, text),
            narrow.Height >= wide.Height,
            presenter.Measures > 0 && presenter.Changes > 0,
            presenter.GetDocumentRangeRectangles(0, text.Length).Count >= lines.Length);
    }

    /// <summary>Compares the mappings of every letter.</summary>
    /// <param name="presenter">The view, laid out.</param>
    /// <param name="text">The text it shows.</param>
    /// <returns><see langword="true"/> when each letter is found again and follows the one before.</returns>
    internal static bool LettersMap(FormattedTextPresenter presenter, string text)
    {
        Rect? previous = null;
        for (var offset = 0; offset < text.Length; offset++)
        {
            if (presenter.GetDocumentOffset(presenter.GetLayoutOffset(offset)) != offset)
            {
                return false;
            }

            if (!char.IsAsciiLetter(text[offset]))
            {
                previous = null;
                continue;
            }

            var caret = presenter.GetDocumentCaretRect(offset);
            var isAfter = previous is not { } before || (before.Y.CompareTo(caret.Y) == 0 && caret.X > before.X);
            if (!isAfter || !LetterMaps(presenter, offset, caret))
            {
                return false;
            }

            previous = caret;
        }

        return true;
    }

    /// <summary>Compares the point and rectangle of one letter.</summary>
    /// <param name="presenter">The view.</param>
    /// <param name="offset">The letter's place.</param>
    /// <param name="caret">The caret before it.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool LetterMaps(FormattedTextPresenter presenter, int offset, in Rect caret) =>
        presenter.GetDocumentPosition(new(caret.X + Inside, caret.Center.Y)) == offset
        && presenter.GetDocumentRangeRectangles(offset, 1) is [var rectangle]
        && rectangle.Width > 0;

    /// <summary>Follows a link and loads a picture.</summary>
    /// <param name="word">The linked word.</param>
    /// <param name="allows">Whether remote pictures are allowed.</param>
    /// <returns><see langword="true"/> when both behaved.</returns>
    internal static bool Follows(string word, bool allows)
    {
        var address = $"https://example.com/{word}";
        var picture = $"https://pictures.example/{word}/{allows}/{Guid.NewGuid():N}.png";
        const double dots = 96;
        using var bitmap = new WriteableBitmap(new(1, 1), new(dots, dots), PixelFormat.Bgra8888, AlphaFormat.Premul);
        List<Uri> asked = [];
        IImage Load(Uri uri)
        {
            asked.Add(uri);
            return bitmap;
        }

        var presenter = new ExposedPresenter { IsRemoteImageLoadingEnabled = allows, RemoteImageLoader = Load, Background = Brushes.White };
        var document = new FlowDocument();
        document.SetText($"<a href=\"{address}\">{word}</a><br><img src=\"{picture}\">");
        presenter.Document = document;
        List<string> followed = [];
        presenter.HyperlinkActivated += (_, e) => followed.Add(e.NavigationUri);
        using ControlHost host = new(presenter);
        var caret = presenter.GetDocumentCaretRect(0);
        Click(host, presenter, new(caret.X + Inside, caret.Center.Y));

        // Rebuilding the text does not ask again.
        return Every.One(
            followed is [var only] && only == address,
            presenter.Releases == 1,
            allows ? asked is [var loaded] && loaded.AbsoluteUri == picture : asked.Count == 0,
            presenter.RemoteImageLoader is not null);
    }

    /// <summary>Puts each line on its own sheet and compares the mappings.</summary>
    /// <param name="lines">The lines of the document.</param>
    /// <param name="pick">Chooses the line moved from.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool Paginates(string[] lines, int pick)
    {
        const double margin = 10;
        const double pageWidth = 220;
        const double lineRoom = 1.5;
        const double fontSize = 20;
        var sample = new FlowDocument();
        sample.SetText("x");
        var reference = new FormattedTextPresenter { Document = sample, FontSize = fontSize, TextWrapping = TextWrapping.Wrap };
        _ = reference.MeasureDocument(Wide);
        var lineHeight = reference.TextLayout.TextLines[0].Height;
        var document = new FlowDocument();
        var sheet = new Size(pageWidth, (lineHeight * lineRoom) + margin + margin);
        var presenter = new PagedDocumentPresenter { Document = document, DefaultFontSize = fontSize, PageSize = sheet, PagePadding = new(margin) };
        var paginations = new List<object?>();
        presenter.PaginationChanged += (sender, _) => paginations.Add(sender);
        using ControlHost host = new(presenter);
        document.SetText(string.Join('\n', lines));
        presenter.RefreshDocument();
        presenter.Measure(new(pageWidth, double.PositiveInfinity));
        presenter.Arrange(new(presenter.DesiredSize));
        host.Window.UpdateLayout();

        var bounds = presenter.CapturePageBounds();
        var starts = new int[lines.Length];
        var isTall = presenter.DesiredSize.Height >= sheet.Height * lines.Length;
        if (!isTall || !IsStacked(presenter, bounds) || !StartsMap(presenter, lines, starts))
        {
            return false;
        }

        var isMoved = Moves(presenter, starts, pick % lines.Length);
        var pages = presenter.PageCount;
        var isLaidOut = Every.One(pages == lines.Length, bounds.Count == pages, !presenter.HasOverflow, paginations.Count > 0);
        var isEmptied = host.Detach(presenter) && presenter.PageCount == 0 && presenter.GetDocumentPosition(default) == 0;
        return isLaidOut && isMoved && isEmptied;
    }

    /// <summary>Moves from a line to the next and back.</summary>
    /// <param name="presenter">The sheets.</param>
    /// <param name="starts">The start of each line.</param>
    /// <param name="chosen">The line moved from.</param>
    /// <returns><see langword="true"/> when each move lands on a line start.</returns>
    internal static bool Moves(PagedDocumentPresenter presenter, int[] starts, int chosen)
    {
        var next = Math.Min(chosen + 1, starts.Length - 1);
        return chosen == next
            || (presenter.GetVerticalDocumentPosition(starts[chosen], false) == starts[next]
                && presenter.GetVerticalDocumentPosition(starts[next], true) == starts[chosen]);
    }

    /// <summary>Checks the sheets follow one another with the spacing between.</summary>
    /// <param name="presenter">The sheets.</param>
    /// <param name="bounds">Their places.</param>
    /// <returns><see langword="true"/> when they are stacked.</returns>
    internal static bool IsStacked(PagedDocumentPresenter presenter, IReadOnlyList<Rect> bounds)
    {
        for (var page = 1; page < bounds.Count; page++)
        {
            var step = bounds[page].Top - bounds[page - 1].Top;
            if (Math.Abs(step - presenter.PageSize.Height - presenter.PageSpacing) >= 1)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Finds the start of each line again from its caret.</summary>
    /// <param name="presenter">The sheets.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="starts">Filled with the start of each line.</param>
    /// <returns><see langword="true"/> when each is found.</returns>
    internal static bool StartsMap(PagedDocumentPresenter presenter, string[] lines, int[] starts)
    {
        var start = 0;
        for (var line = 0; line < lines.Length; line++)
        {
            starts[line] = start;
            var caret = presenter.GetDocumentCaretRect(start);
            var found = presenter.GetDocumentPosition(new(caret.X + Inside, caret.Center.Y));
            if (found != start || presenter.GetDocumentRangeRectangles(start, lines[line].Length).Count == 0)
            {
                return false;
            }

            start += lines[line].Length + 1;
        }

        return true;
    }

    /// <summary>A presenter which counts what it is asked.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPresenter: {Measures}")]
    internal sealed class ExposedPresenter : FormattedTextPresenter
    {
        /// <summary>Gets the times measured.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets the changes of document.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the releases of the pointer.</summary>
        internal int Releases { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(global::Avalonia.Controls.TextBlock);

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            if (availableSize.Width > 0)
            {
                Measures++;
            }

            return base.MeasureOverride(availableSize);
        }

        /// <inheritdoc/>
        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            if (e is not null)
            {
                Releases++;
            }

            base.OnPointerReleased(e!);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == DocumentProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }
}
