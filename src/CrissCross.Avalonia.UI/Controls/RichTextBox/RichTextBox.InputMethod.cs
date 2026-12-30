// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Connects paper editing to the platform input method.</summary>
public partial class RichTextBox
{
    /// <summary>Gets the input method client for the paper surface.</summary>
    /// <remarks>Made on first use, because properties change before the constructor has connected the input method.</remarks>
    private PagedInputMethodClient InputClient => field ??= new(this);

    /// <summary>Finds the start or end of the line a position is on, for Home and End on paper.</summary>
    /// <param name="text">The text.</param>
    /// <param name="caret">The position.</param>
    /// <param name="end">Whether to find the end.</param>
    /// <returns>The position of the start or end of the line.</returns>
    internal static int LineBoundary(string text, int caret, bool end)
    {
        if (!end)
        {
            return caret == 0 ? 0 : text.LastIndexOf('\n', caret - 1) + 1;
        }

        var index = text.IndexOf('\n', caret);
        if (index < 0)
        {
            return text.Length;
        }

        return index > 0 && text[index - 1] == '\r' ? index - 1 : index;
    }

    /// <summary>Gets the HTML a copy puts on the clipboard: the selection's markup, or its text when it has none.</summary>
    /// <param name="selectedHtml">The markup of the selection.</param>
    /// <param name="selectedText">The text of the selection.</param>
    /// <returns>The HTML.</returns>
    internal static string ClipboardHtml(string? selectedHtml, string selectedText) =>
        string.IsNullOrEmpty(selectedHtml) ? HtmlClipboardUtilities.EncodePlainText(selectedText) : selectedHtml;

    /// <summary>Moves a caret rectangle from the paper surface to the editor.</summary>
    /// <param name="caret">The rectangle on the paper surface.</param>
    /// <param name="transform">The transform to the editor, when the two share a tree.</param>
    /// <returns>The rectangle on the editor, or an empty one.</returns>
    internal static Rect PlaceCursorRectangle(in Rect caret, Matrix? transform) => transform is { } matrix ? caret.TransformToAABB(matrix) : default;

    /// <summary>Identifies properties that change platform text input availability.</summary>
    /// <param name="property">The changed property.</param>
    /// <returns>Whether the client must be requeried.</returns>
    private static bool IsInputMethodStateProperty(AvaloniaProperty property) => property == IsPageLayoutEnabledProperty
        || property == IsReadOnlyProperty || property == EditModeProperty || property == IsTextSelectionEnabledProperty
        || property == IsEnabledProperty || property == IsEffectivelyEnabledProperty;

    /// <summary>Installs input method lifecycle notifications.</summary>
    private void InitializeInputMethod()
    {
        AddHandler(TextInputMethodClientRequestedEvent, OnInputMethodClientRequested);
        LostFocus += (_, _) => InputClient.Cancel();
        DetachedFromVisualTree += (_, _) => InputClient.Cancel();
        LayoutUpdated += (_, _) => InputClient.NotifyGeometry();
        PropertyChanged += OnInputMethodPropertyChanged;
        Document.TextChanged += (_, _) => InputClient.NotifyText();
    }

    /// <summary>Supplies the client only while paper editing is available.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The client request.</param>
    private void OnInputMethodClientRequested(object? sender, TextInputMethodClientRequestedEventArgs e)
    {
        if (!CanUsePagedInputMethod())
        {
            return;
        }

        e.Client = InputClient;
        e.Handled = true;
    }

    /// <summary>Updates or resets the platform composition after editor state changes.</summary>
    /// <param name="sender">The editor.</param>
    /// <param name="e">The changed property.</param>
    private void OnInputMethodPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == SelectionStartProperty || e.Property == SelectionEndProperty || e.Property == CaretIndexProperty)
        {
            InputClient.NotifySelection();
        }
        else if (IsInputMethodStateProperty(e.Property))
        {
            InputClient.Cancel();

            // The platform's handler casts to this type.
            RaiseEvent(new TextInputMethodClientRequeryRequestedEventArgs { RoutedEvent = InputMethod.TextInputMethodClientRequeryRequestedEvent });
        }
    }

    /// <summary>Determines whether the paper surface can accept platform input.</summary>
    /// <returns>Whether platform input is available.</returns>
    private bool CanUsePagedInputMethod() => IsPageLayoutEnabled && !IsReadOnlyInternal && IsEffectivelyEnabled;

    /// <summary>Encodes preview text without advancing the pending insertion styles.</summary>
    /// <param name="text">The transient input.</param>
    /// <returns>The preview fragment.</returns>
    private string EncodePreeditText(string text)
    {
        var encoded = HtmlClipboardUtilities.EncodePlainText(text);
        if (_typingStyles.Count == 0 || _typingStylePosition != Math.Min(SelectionStart, SelectionEnd))
        {
            return encoded;
        }

        var style = new StringBuilder();
        foreach (var declaration in _typingStyles)
        {
            _ = style.Append(declaration.Key).Append(':').Append(declaration.Value).Append(';');
        }

        return $"<span style=\"{WebUtility.HtmlEncode(style.ToString())}\">{encoded}</span>";
    }

    /// <summary>Provides the platform IME contract without changing committed document content.</summary>
    /// <param name="owner">The paper editor.</param>
    private sealed class PagedInputMethodClient(RichTextBox owner) : TextInputMethodClient
    {
        /// <summary>The composition selection anchor.</summary>
        private int _compositionStart;

        /// <summary>The composition selection endpoint.</summary>
        private int _compositionEnd;

        /// <summary>Whether an uncommitted composition is active.</summary>
        private bool _composing;

        /// <inheritdoc/>
        public override Visual TextViewVisual => owner;

        /// <inheritdoc/>
        public override bool SupportsPreedit => true;

        /// <inheritdoc/>
        public override bool SupportsSurroundingText => true;

        /// <inheritdoc/>
        public override string SurroundingText => owner.Document.PlainText;

        /// <inheritdoc/>
        public override Rect CursorRectangle => owner._pagedPresenter is { } presenter
            ? PlaceCursorRectangle(presenter.GetInputMethodCursorRectangle(), presenter.TransformToVisual(owner))
            : default;

        /// <inheritdoc/>
        public override global::Avalonia.Input.TextInput.TextSelection Selection
        {
            get => new(owner.SelectionStart, owner.SelectionEnd);
            set => owner.SetPageSelection(Math.Clamp(value.Start, 0, owner.Document.Length), Math.Clamp(value.End, 0, owner.Document.Length));
        }

        /// <inheritdoc/>
        public override void ExecuteContextMenuAction(ContextMenuAction action)
        {
            var command = action switch
            {
                ContextMenuAction.Copy => owner.CopyCommand,
                ContextMenuAction.Cut => owner.CutCommand,
                ContextMenuAction.Paste => owner.PasteCommand,
                ContextMenuAction.SelectAll => owner.SelectAllCommand,
                _ => null,
            };
            _ = CommandExecution.TryExecute(command, null);
        }

        /// <inheritdoc/>
        public override void SetPreeditText(string? preeditText) => SetPreeditText(preeditText, null);

        /// <inheritdoc/>
        public override void SetPreeditText(string? preeditText, int? cursorPos)
        {
            if (!owner.CanUsePagedInputMethod())
            {
                PrepareCommit();
                return;
            }

            if (!_composing && !string.IsNullOrEmpty(preeditText))
            {
                _compositionStart = owner.SelectionStart;
                _compositionEnd = owner.SelectionEnd;
                _composing = true;
            }

            owner._pagedPresenter?.SetPreedit(
                preeditText,
                cursorPos,
                Math.Min(_compositionStart, _compositionEnd),
                Math.Abs(_compositionEnd - _compositionStart),
                owner.EncodePreeditText(preeditText ?? string.Empty));
            if (string.IsNullOrEmpty(preeditText))
            {
                _composing = false;
            }

            RaiseCursorRectangleChanged();
            owner._pagedPresenter?.UpdateLayout();
            owner._pagedPresenter?.BringIntoView(owner._pagedPresenter.GetInputMethodCursorRectangle());
        }

        /// <summary>Clears preedit before the document commits its single undoable replacement.</summary>
        public void PrepareCommit()
        {
            owner._pagedPresenter?.SetPreedit(null, null, 0);
            _composing = false;
        }

        /// <summary>Cancels transient input and requests a platform reset.</summary>
        public void Cancel()
        {
            PrepareCommit();
            RequestReset();
            RaiseCursorRectangleChanged();
        }

        /// <summary>Notifies the platform after the document changes.</summary>
        public void NotifyText()
        {
            if (_composing)
            {
                Cancel();
            }

            RaiseSurroundingTextChanged();
            RaiseSelectionChanged();
        }

        /// <summary>Notifies the platform after the selection changes.</summary>
        public void NotifySelection()
        {
            if (_composing && (owner.SelectionStart != _compositionStart || owner.SelectionEnd != _compositionEnd))
            {
                Cancel();
            }

            RaiseSelectionChanged();
            RaiseCursorRectangleChanged();
        }

        /// <summary>Notifies the platform after scrolling or page layout changes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void NotifyGeometry() => RaiseCursorRectangleChanged();
    }
}
