// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides measured page layout and document-position input.</summary>
public partial class RichTextBox
{
    /// <summary>Identifies the measured sheet count.</summary>
    public static readonly DirectProperty<RichTextBox, int> PageCountProperty = AvaloniaProperty.RegisterDirect<RichTextBox, int>(
        nameof(PageCount),
        static editor => editor.PageCount);

    /// <summary>Identifies the paged layout option.</summary>
    public static readonly StyledProperty<bool> IsPageLayoutEnabledProperty = AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsPageLayoutEnabled));

    /// <summary>Identifies the paper dimensions.</summary>
    public static readonly StyledProperty<Size> PageSizeProperty = AvaloniaProperty.Register<RichTextBox, Size>(
        nameof(PageSize),
        new(794, 1123),
        validate: static value => double.IsFinite(value.Width) && double.IsFinite(value.Height) && value.Width > 0 && value.Height > 0);

    /// <summary>Identifies the paper margins.</summary>
    public static readonly StyledProperty<Thickness> PagePaddingProperty = AvaloniaProperty.Register<RichTextBox, Thickness>(
        nameof(PagePadding),
        new(48),
        validate: static value => double.IsFinite(value.Left) && double.IsFinite(value.Top) && double.IsFinite(value.Right)
            && double.IsFinite(value.Bottom) && value.Left >= 0 && value.Top >= 0 && value.Right >= 0 && value.Bottom >= 0);

    /// <summary>Identifies the distance between sheets.</summary>
    public static readonly StyledProperty<double> PageSpacingProperty = AvaloniaProperty.Register<RichTextBox, double>(
        nameof(PageSpacing),
        20,
        validate: static value => double.IsFinite(value) && value >= 0);

    /// <summary>Occurs before a hyperlink opens. Set Handled to prevent default platform navigation.</summary>
    public event EventHandler<RichTextHyperlinkEventArgs>? HyperlinkActivated;

    /// <summary>Gets or sets whether the document is edited on paper sheets.</summary>
    public bool IsPageLayoutEnabled { get => GetValue(IsPageLayoutEnabledProperty); set => SetValue(IsPageLayoutEnabledProperty, value); }

    /// <summary>Gets or sets the paper size in device independent pixels.</summary>
    public Size PageSize { get => GetValue(PageSizeProperty); set => SetValue(PageSizeProperty, value); }

    /// <summary>Gets or sets the paper margins.</summary>
    public Thickness PagePadding { get => GetValue(PagePaddingProperty); set => SetValue(PagePaddingProperty, value); }

    /// <summary>Gets or sets the distance between paper sheets.</summary>
    public double PageSpacing { get => GetValue(PageSpacingProperty); set => SetValue(PageSpacingProperty, value); }

    /// <summary>Gets the measured number of paper sheets.</summary>
    public int PageCount => _state.PagedPresenter?.PageCount ?? 0;

    /// <summary>Finds the Unicode text element boundary next to a position, without splitting a grapheme.</summary>
    /// <param name="text">The text.</param>
    /// <param name="caret">The position.</param>
    /// <param name="back">Whether to seek backward.</param>
    /// <param name="end">The position to give when no boundary lies ahead.</param>
    /// <returns>The adjacent text element boundary.</returns>
    internal static int AdjacentTextElement(string text, int caret, bool back, int end)
    {
        // A line feed always ends a text element, so the walk can start after one instead of at the beginning.
        // The element before the caret starts no earlier than the line that holds the character two back.
        const int lookBehind = 2;
        var offset = caret >= lookBehind && text.Length > 0 ? text.LastIndexOf('\n', Math.Min(caret - lookBehind, text.Length - 1)) + 1 : 0;
        var previous = 0;
        while (offset < text.Length)
        {
            if (offset > caret && !back)
            {
                return offset;
            }

            if (offset >= caret && back)
            {
                break;
            }

            previous = offset;
            offset += StringInfo.GetNextTextElementLength(text.AsSpan(offset));
        }

        return back ? previous : end;
    }

    /// <inheritdoc/>
    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);
        if (!IsPageLayoutEnabled || IsReadOnlyInternal || e.Handled || e.Text is not { Length: > 0 } text)
        {
            return;
        }

        InputClient.PrepareCommit();
        _ = TryEdit(() => ReplaceSelection(text));
        e.Handled = true;
        BringPageCaretIntoView();
    }

    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsPageLayoutEnabled || _state.PagedPresenter is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        if ((e.KeyModifiers & KeyModifiers.Control) != 0)
        {
            return;
        }

        _ = Focus();
        InputClient.Cancel();
        _state.PagedPresenter.UpdateLayout();
        var offset = _state.PagedPresenter.GetDocumentPosition(e.GetPosition(_state.PagedPresenter));
        var nextPageSelectionAnchor = (e.KeyModifiers & KeyModifiers.Shift) != 0 ? SelectionStart : offset;
        _state = _state with { PageSelectionAnchor = nextPageSelectionAnchor };
        SetPageSelection(_state.PageSelectionAnchor, offset);
        _state = _state with { IsSelectingPage = true };
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!_state.IsSelectingPage || _state.PagedPresenter is null)
        {
            return;
        }

        e.Handled = true;
        var anchor = _state.PageSelectionAnchor;
        var caret = _state.PagedPresenter.GetDocumentPosition(e.GetPosition(_state.PagedPresenter));

        // Most moves stay within one letter, and there is then nothing to select again or to report.
        if (SelectionStart == anchor && SelectionEnd == caret && CaretIndex == caret)
        {
            return;
        }

        SetPageSelection(anchor, caret);
    }

    /// <summary>Routes page editing keys through document positions.</summary>
    /// <param name="e">The keyboard event.</param>
    /// <returns>Whether the key was handled.</returns>
    private bool HandlePageKey(KeyEventArgs e)
    {
        if (!IsPageLayoutEnabled || e.Handled)
        {
            return false;
        }

        var caret = Math.Clamp(CaretIndex, 0, Document.Length);
        if (e.Key == Key.Escape)
        {
            InputClient.Cancel();
            e.Handled = true;
            return true;
        }

        if (HandlePageMutation(e, caret))
        {
            e.Handled = true;
            BringPageCaretIntoView();
            return true;
        }

        CancelCompositionForNavigation(e.Key);
        var next = GetPageNavigationOffset(e, caret);
        if (next is null)
        {
            return false;
        }

        SetPageSelection((e.KeyModifiers & KeyModifiers.Shift) != 0 ? SelectionStart : next.Value, next.Value);
        e.Handled = true;
        BringPageCaretIntoView();
        return true;
    }

    /// <summary>Restores committed geometry before navigating the document.</summary>
    /// <param name="key">The navigation key.</param>
    private void CancelCompositionForNavigation(Key key)
    {
        if (key is not (Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End))
        {
            return;
        }

        InputClient.Cancel();
        _state.PagedPresenter?.UpdateLayout();
    }

    /// <summary>Gets the document offset for a navigation gesture.</summary>
    /// <param name="e">The key event.</param>
    /// <param name="caret">The current caret.</param>
    /// <returns>The destination or null for a non-navigation gesture.</returns>
    private int? GetPageNavigationOffset(KeyEventArgs e, int caret) => e.Key switch
    {
        Key.Left => GetAdjacentTextElement(caret, true),
        Key.Right => GetAdjacentTextElement(caret, false),
        Key.Home => (e.KeyModifiers & KeyModifiers.Control) != 0 ? 0 : LineBoundary(Document.PlainText, caret, false),
        Key.End => (e.KeyModifiers & KeyModifiers.Control) != 0 ? Document.Length : LineBoundary(Document.PlainText, caret, true),
        Key.Up or Key.Down => GetVerticalPageOffset(caret, e.Key == Key.Up),
        _ => null,
    };

    /// <summary>Gets the insertion position on the adjacent visual line.</summary>
    /// <param name="caret">The current caret.</param>
    /// <param name="up">Whether to move upward.</param>
    /// <returns>The destination position.</returns>
    private int GetVerticalPageOffset(int caret, bool up) => _state.PagedPresenter?.GetVerticalDocumentPosition(caret, up) ?? caret;

    /// <summary>Applies document mutations for a page editing gesture.</summary>
    /// <param name="e">The key event.</param>
    /// <param name="caret">The current caret.</param>
    /// <returns>Whether the gesture was recognized.</returns>
    private bool HandlePageMutation(KeyEventArgs e, int caret)
    {
        if (e.Key is Key.Back or Key.Delete)
        {
            DeletePageSelection(caret, e.Key == Key.Back);
            return true;
        }

        if (IsReadOnlyInternal)
        {
            return false;
        }

        if (e.Key == Key.Enter && AcceptsReturn)
        {
            InsertPageReturn((e.KeyModifiers & KeyModifiers.Control) != 0);
            return true;
        }

        if (e.Key != Key.Tab || !AcceptsTab)
        {
            return false;
        }

        _ = TryEdit(() => ReplaceSelection("\t"));
        return true;
    }

    /// <summary>Deletes a selection or the adjacent character.</summary>
    /// <param name="caret">The current caret.</param>
    /// <param name="back">Whether to delete backward.</param>
    private void DeletePageSelection(int caret, bool back)
    {
        if (IsReadOnlyInternal)
        {
            return;
        }

        if (!HasSelection)
        {
            var adjacent = GetAdjacentTextElement(caret, back);
            Select(Math.Min(caret, adjacent), Math.Abs(caret - adjacent));
        }

        _ = TryEdit(() => ReplaceSelection(string.Empty));
    }

    /// <summary>Moves to a Unicode text element boundary without splitting a grapheme.</summary>
    /// <param name="caret">The current insertion position.</param>
    /// <param name="back">Whether to seek backward.</param>
    /// <returns>The adjacent text element boundary.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetAdjacentTextElement(int caret, bool back) =>
        AdjacentTextElement(Document.PlainText, caret, back, Document.Length);

    /// <summary>Inserts a line or page break.</summary>
    /// <param name="page">Whether to insert a page break.</param>
    private void InsertPageReturn(bool page) => _ = TryEdit(page ? InsertPageBreak : () => ReplaceSelection(Environment.NewLine));

    /// <summary>Updates selection without changing its direction.</summary>
    /// <param name="anchor">The anchor.</param>
    /// <param name="caret">The active endpoint.</param>
    private void SetPageSelection(int anchor, int caret)
    {
        SetSelectionIndexes(anchor, caret, caret);
        SynchronizeSelectionFromIndexes(raiseEvent: true);
        NotifyCommandStateChanged();
        UpdatePageSelection();
    }

    /// <summary>Updates the paged selection and caret decoration.</summary>
    private void UpdatePageSelection()
    {
        if (_state.PagedPresenter is null)
        {
            return;
        }

        _state.PagedPresenter.SelectionStart = SelectionStart;
        _state.PagedPresenter.SelectionEnd = SelectionEnd;
        _state.PagedPresenter.CaretIndex = CaretIndex;
        _state.PagedPresenter.ShowCaret = IsFocused && !IsReadOnlyInternal;
    }

    /// <summary>Scrolls the paged caret into the visible document area.</summary>
    private void BringPageCaretIntoView()
    {
        _state.PagedPresenter?.UpdateLayout();
        if (_state.PagedPresenter is null)
        {
            return;
        }

        _state.PagedPresenter.BringIntoView(_state.PagedPresenter.GetDocumentCaretRect(CaretIndex));
    }

    /// <summary>Notifies bindings after pagination changes.</summary>
    /// <param name="sender">The paged presenter.</param>
    /// <param name="e">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPaginationChanged(object? sender, EventArgs e) => RaisePropertyChanged(PageCountProperty, 0, PageCount);
}
