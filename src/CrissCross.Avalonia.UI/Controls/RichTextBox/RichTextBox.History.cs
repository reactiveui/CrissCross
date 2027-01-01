// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Windows.Input;
using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the undo history, clipboard command and formatting helper members of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>Gets the limits of an operation that starts now.</summary>
    private ControlResourceLimits Limits => ResourceLimits ?? ControlResourceLimits.Default;

    /// <summary>Creates the selected HTML fragment.</summary>
    /// <returns>The selected HTML fragment.</returns>
    private string CreateSelectedHtml()
    {
        if (!HasSelection || string.IsNullOrEmpty(Text))
        {
            return string.Empty;
        }

        var start = Math.Min(SelectionStart, SelectionEnd);
        var end = Math.Max(SelectionStart, SelectionEnd);
        return HtmlSelectionFragment.Create(Document.Text, start, end - start, Limits);
    }

    /// <summary>Saves the current document, selection and caret.</summary>
    /// <returns>The saved state.</returns>
    private RichTextHistory.State CaptureHistory() =>
        new(Document.Text, SelectionStart, SelectionEnd, CaretIndex);

    /// <summary>Adds an undo step, clears the redo history and raises the text changed event when the document has changed. Command states are refreshed.</summary>
    /// <param name="before">The state saved before the change.</param>
    private void CommitHistory(RichTextHistory.State before)
    {
        if (string.Equals(before.Html, Document.Text, StringComparison.Ordinal))
        {
            NotifyCommandStateChanged();
            return;
        }

        _history.Record(before, Limits);
        NotifyCommandStateChanged();

        // A handler may change the text again, so the change must be complete before the event.
        RaiseEvent(new TextChangedEventArgs(TextChangedEvent));
    }

    /// <summary>Raises the text changed event when the document is no longer what it was, for changes that keep no undo step.</summary>
    /// <param name="previous">The document source before the change.</param>
    private void RaiseTextChangedIfDifferent(string? previous)
    {
        if (string.Equals(previous, Document.Text, StringComparison.Ordinal))
        {
            return;
        }

        RaiseEvent(new TextChangedEventArgs(TextChangedEvent));
    }

    /// <summary>Restores a saved state and raises the selection changed and text changed events.</summary>
    /// <param name="entry">The state to restore.</param>
    private void RestoreHistory(RichTextHistory.State entry)
    {
        // The document refuses content over a limit, which may have been lowered, before anything else changes.
        Document.SetText(entry.Html);
        _state = _state with { IsUpdating = true };
        Text = entry.Html;
        if (_state.EditingTextBox is not null)
        {
            _state.EditingTextBox.Text = Document.PlainText;
        }

        _state = _state with { IsUpdating = false };
        var max = Document.Length;
        SetSelectionIndexes(Math.Clamp(entry.SelectionStart, 0, max), Math.Clamp(entry.SelectionEnd, 0, max), Math.Clamp(entry.CaretIndex, 0, max));
        ApplySelectionToTextBox();
        SynchronizeSelectionFromIndexes(raiseEvent: true);
        UpdateFormattedPresenter();
        RaiseEvent(new TextChangedEventArgs(TextChangedEvent));
        NotifyCommandStateChanged();
    }

    /// <summary>Undoes the last change. The command checks that there is one.</summary>
    private void UndoCore()
    {
        var current = CaptureHistory();
        var previous = _history.PeekUndo();
        _history.CompleteUndo(current, Limits);
        RestoreHistory(previous);
    }

    /// <summary>Redoes the last undone change. The command checks that there is one.</summary>
    private void RedoCore()
    {
        var current = CaptureHistory();
        var next = _history.PeekRedo();
        _history.CompleteRedo(current, Limits);
        RestoreHistory(next);
    }

    /// <summary>Copies the selection. The command checks that there is one. A platform clipboard write is started but not awaited.</summary>
    private void CopyCore()
    {
        if (ClipboardAdapter is not null || !RichTextSystemClipboard.IsAvailable(GetSystemClipboard()))
        {
            CopyToAdapter(GetClipboardAdapter());
        }
        else
        {
            _ = WriteSelectionToSystemClipboardAsync();
        }

        NotifyCommandStateChanged();
    }

    /// <summary>Copies the current selection into a deterministic clipboard adapter.</summary>
    /// <param name="clipboard">The target clipboard adapter.</param>
    private void CopyToAdapter(IRichTextClipboardAdapter clipboard)
    {
        var selectedText = SelectedText;
        clipboard.SetPlainText(selectedText);
        clipboard.SetImage(null);
        if (!IsRichClipboardEnabled)
        {
            clipboard.SetHtml(null);
            if (clipboard is IRichTextRtfClipboardAdapter plainAdapter)
            {
                plainAdapter.RtfText = null;
            }

            return;
        }

        var selectedHtml = TryGetSelectedHtml();
        clipboard.SetHtml(selectedHtml is null ? null : ClipboardHtml(selectedHtml, selectedText));
        if (clipboard is not IRichTextRtfClipboardAdapter rtfAdapter)
        {
            return;
        }

        rtfAdapter.RtfText = selectedHtml is null ? null : RtfDocumentConverter.TryToClipboardRtf(selectedHtml, Limits);
    }

    /// <summary>Gets the markup of the selection for a clipboard.</summary>
    /// <returns>The markup, or <see langword="null"/> when it is over a limit, so that only the words are copied.</returns>
    private string? TryGetSelectedHtml()
    {
        try
        {
            return SelectedHtml;
        }
        catch (Exception exception) when (IsRefusal(exception))
        {
            return null;
        }
    }

    /// <summary>Copies the current selection into the platform clipboard.</summary>
    /// <returns>A task that completes when the clipboard write has finished.</returns>
    private async Task WriteSelectionToSystemClipboardAsync()
    {
        var limits = Limits;
        var selectedText = SelectedText;
        string? selectedHtml = null;

        if (IsRichClipboardEnabled)
        {
            try
            {
                selectedHtml = await RichTextClipboardImages.EmbedLocalImagesAsync(
                    HtmlDocumentNormalizer.Normalize(ClipboardHtml(SelectedHtml, selectedText), normalizeWhitespace: false, limits),
                    limits,
                    CancellationToken.None).ConfigureAwait(true);
            }
            catch (Exception exception) when (IsRefusal(exception))
            {
                // The plain text is still copied.
                selectedHtml = null;
            }
        }

        await RichTextSystemClipboard.WriteAsync(GetSystemClipboard(), selectedText, selectedHtml, limits).ConfigureAwait(true);
    }

    /// <summary>Copies the selection and then removes it. The command checks that cutting is allowed.</summary>
    private void CutCore()
    {
        CopyCore();
        ReplaceSelectionWithHtml(string.Empty);
    }

    /// <summary>Pastes from a clipboard adapter or the platform clipboard when the control can be edited. A platform paste is not awaited.</summary>
    private void PasteCore()
    {
        if (ClipboardAdapter is null && RichTextSystemClipboard.IsAvailable(GetSystemClipboard()))
        {
            _ = PasteFromSystemClipboardAsync();
            return;
        }

        PasteFromAdapter(GetClipboardAdapter());
    }

    /// <summary>Pastes data from a deterministic clipboard adapter.</summary>
    /// <param name="clipboard">The source clipboard adapter.</param>
    private void PasteFromAdapter(IRichTextClipboardAdapter clipboard) => _ = TryEdit(() => PasteContent(clipboard));

    /// <summary>Puts the best content of a clipboard in place of the selection.</summary>
    /// <param name="clipboard">The source clipboard adapter.</param>
    private void PasteContent(IRichTextClipboardAdapter clipboard)
    {
        if (IsReadOnlyInternal || !HasPasteContent(clipboard))
        {
            return;
        }

        if (TryPasteHtml(clipboard))
        {
            return;
        }

        if (
            IsRichClipboardEnabled
            && clipboard is IRichTextRtfClipboardAdapter { RtfText: { Length: > 0 } rtf }
            && RtfDocumentConverter.TryToHtml(rtf, Limits) is { } html)
        {
            PasteHtml(html);
            return;
        }

        if (TryPasteImage(clipboard))
        {
            return;
        }

        if (!clipboard.ContainsPlainText)
        {
            return;
        }

        ReplaceSelection(clipboard.PlainText ?? string.Empty);
    }

    /// <summary>Reads and pastes content from the platform clipboard.</summary>
    /// <returns>A task that completes when the clipboard read has finished.</returns>
    private async Task PasteFromSystemClipboardAsync()
    {
        var content = await RichTextSystemClipboard.ReadAsync(GetSystemClipboard()).ConfigureAwait(true);
        var html = content.HtmlText;
        if (!string.IsNullOrEmpty(html))
        {
            try
            {
                var limits = Limits;
                html = await RichTextClipboardImages.EmbedLocalImagesAsync(
                    HtmlDocumentNormalizer.Normalize(HtmlClipboardUtilities.ExtractFragment(html, limits), normalizeWhitespace: true, limits),
                    limits,
                    CancellationToken.None).ConfigureAwait(true);
            }
            catch (Exception exception) when (IsRefusal(exception))
            {
                // The HTML is over a limit, so the other formats of the clipboard are pasted instead.
                html = null;
            }
        }

        var clipboard = new RichTextMemoryClipboardAdapter { PlainText = content.PlainText, HtmlText = html, ImageSource = content.ImageSource, RtfText = content.RtfText, };

        PasteFromAdapter(clipboard);
    }

    /// <summary>Tries to paste HTML clipboard content.</summary>
    /// <param name="clipboard">The clipboard adapter.</param>
    /// <returns><see langword="true"/> when HTML was pasted.</returns>
    private bool TryPasteHtml(IRichTextClipboardAdapter clipboard)
    {
        if (
            !IsRichClipboardEnabled
            || !clipboard.ContainsHtml
            || string.IsNullOrEmpty(clipboard.HtmlText))
        {
            return false;
        }

        var limits = Limits;
        var fragment = HtmlClipboardUtilities.ExtractFragment(clipboard.HtmlText, limits);
        PasteHtml(HtmlDocumentNormalizer.Normalize(fragment, normalizeWhitespace: true, limits));
        return true;
    }

    /// <summary>Puts pasted or dropped markup over the selection.</summary>
    /// <param name="html">The markup.</param>
    private void PasteHtml(string html)
    {
        var start = Math.Min(SelectionStart, SelectionEnd);
        var length = Math.Abs(SelectionEnd - SelectionStart);
        var projection = HtmlTextProjection.Create(Document.Text, Limits);
        ReplaceSelectionWithHtml(HtmlSelectionFragment.MergeIntoParagraph(projection, start, length, html));
    }

    /// <summary>Tries to paste image clipboard content.</summary>
    /// <param name="clipboard">The clipboard adapter.</param>
    /// <returns><see langword="true"/> when an image was pasted.</returns>
    private bool TryPasteImage(IRichTextClipboardAdapter clipboard) =>
        IsImagePasteEnabled
        && clipboard.ContainsImage
        && TryInsertImage(clipboard.ImageSource, requireDragDrop: false);

    /// <summary>Tries to replace the selection with an image.</summary>
    /// <param name="imageSource">The image data URI, URI or path.</param>
    /// <param name="requireDragDrop"><see langword="true"/> to apply the drag and drop settings; <see langword="false"/> to apply the image paste setting.</param>
    /// <returns><see langword="true"/> when insertion is allowed and the source is supported.</returns>
    private bool TryInsertImage(string? imageSource, bool requireDragDrop)
    {
        if (!CanInsertImage(requireDragDrop))
        {
            return false;
        }

        if (!RichTextHelpers.IsSupportedImageSource(imageSource))
        {
            return false;
        }

        return TryEdit(() => ReplaceSelectionWithHtml(RichTextHelpers.CreateImageHtml(imageSource!.Trim())));
    }

    /// <summary>Determines whether image insertion is available for the current mode.</summary>
    /// <param name="requireDragDrop">Whether drag and drop state is required. Pasting checks its own setting before it gets here.</param>
    /// <returns><see langword="true"/> when image insertion is enabled.</returns>
    private bool CanInsertImage(bool requireDragDrop) =>
        !IsReadOnlyInternal
        && (!requireDragDrop || (IsDragDropEnabled && IsImageDropEnabled));

    /// <summary>Tells the editor commands to check again whether they can run.</summary>
    private void NotifyCommandStateChanged()
    {
        // This runs on every move of a selection drag, so the list stays on the stack.
        ReadOnlySpan<ICommand> commands =
        [
            CopyCommand,
            CutCommand,
            PasteCommand,
            UndoCommand,
            RedoCommand,
            SelectAllCommand,
            ToggleBoldCommand,
            ToggleItalicCommand,
            ToggleUnderlineCommand,
            ToggleStrikethroughCommand,
            ClearFormattingCommand,
            SetFontFamilyCommand,
            SetFontSizeCommand,
            SetForegroundCommand,
            SetHighlightCommand,
        ];
        foreach (var command in commands)
        {
            if (command is RichTextCommand richTextCommand)
            {
                richTextCommand.RaiseCanExecuteChanged();
            }
        }
    }

    /// <summary>Gives the limits of the editor to its document and presenters.</summary>
    private void ApplyResourceLimits()
    {
        var limits = ResourceLimits;
        Document.ResourceLimits = limits;
        if (_state.FormattedPresenter is not null)
        {
            _state.FormattedPresenter.ResourceLimits = limits;
        }

        if (_state.PagedPresenter is null)
        {
            return;
        }

        _state.PagedPresenter.ResourceLimits = limits;
    }

    /// <summary>Determines whether the document has any formatting or images.</summary>
    /// <returns><see langword="true"/> when at least one segment is formatted or is an image.</returns>
    private bool HasAnyFormatting()
    {
        var segments = Document.Segments;
        for (var index = 0; index < segments.Count; index++)
        {
            var segment = segments[index];
            if (RichTextHelpers.HasFormatting(segment))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Toggles a format on the selection, or on text typed next when there is no selection.</summary>
    /// <param name="formatType">The format to toggle.</param>
    /// <remarks>The commands check that formatting is allowed.</remarks>
    private void ApplyFormattingToSelection(TextFormatType formatType)
    {
        if (!HasSelection)
        {
            ToggleTypingFormat(formatType);
            return;
        }

        var start = Math.Min(SelectionStart, SelectionEnd);
        var length = Math.Abs(SelectionEnd - SelectionStart);
        var before = CaptureHistory();

        _ = Document.ToggleFormatting(start, length, formatType);
        SyncTextFromDocument();
        CommitHistory(before);

        RaiseEvent(new FormattingEventArgs(FormattingAppliedEvent, this, formatType, SelectedText));
    }

    /// <summary>Applies a CSS style to the selection, or to text typed next when there is no selection.</summary>
    /// <param name="style">The CSS declarations to apply.</param>
    /// <exception cref="ArgumentNullException"><paramref name="style"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="style"/> is empty or white space.</exception>
    /// <remarks>Nothing happens when formatting is disabled or the control cannot be edited.</remarks>
    private void ApplySpanStyleToSelection(string style)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(style);

        if (!IsFormattingEnabled || IsReadOnlyInternal)
        {
            return;
        }

        if (!HasSelection)
        {
            SetTypingStyle(style);
            return;
        }

        // Each run of selected text takes its own span, so that no span holds a paragraph or other block.
        var safeStyle = style.Replace("\"", "'", StringComparison.Ordinal);
        WrapStructureSelection($"<span style=\"{safeStyle}\">", "</span>");
    }
}
