// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Platform.Storage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the clipboard, drag and drop, save, load and template members of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>Copies the selection to the clipboard.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Copy() => CopyCommand.Execute(null);

    /// <summary>Copies the selection to the configured or platform clipboard.</summary>
    /// <returns>A task that completes when the clipboard write has finished.</returns>
    /// <remarks>
    /// Nothing happens when <c>CanCopy</c> is <see langword="false"/>.
    /// A clipboard adapter that you set takes priority. The control also uses an adapter when the platform clipboard is not available.
    /// </remarks>
    public async Task CopyToClipboardAsync()
    {
        if (!CanCopy)
        {
            return;
        }

        if (ClipboardAdapter is not null || !RichTextSystemClipboard.IsAvailable(GetSystemClipboard()))
        {
            CopyToAdapter(GetClipboardAdapter());
            return;
        }

        await WriteSelectionToSystemClipboardAsync().ConfigureAwait(true);
    }

    /// <summary>Cuts the selection to the clipboard.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Cut() => CutCommand.Execute(null);

    /// <summary>Cuts the selection to the configured or platform clipboard.</summary>
    /// <returns>A task that completes when the clipboard write has finished and the selection has been removed.</returns>
    /// <remarks>The selection is removed after the copy finishes. Nothing happens when <c>CanCut</c> is <see langword="false"/>.</remarks>
    public async Task CutToClipboardAsync()
    {
        if (!CanCut)
        {
            return;
        }

        await CopyToClipboardAsync().ConfigureAwait(true);
        ReplaceSelectionWithHtml(string.Empty);
    }

    /// <summary>Pastes from the clipboard.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Paste() => PasteCommand.Execute(null);

    /// <summary>Pastes from the configured or platform clipboard.</summary>
    /// <returns>A task that completes when clipboard content has been read and inserted.</returns>
    /// <remarks>
    /// Nothing happens when the control cannot be edited.
    /// A clipboard adapter that you set takes priority. The control also uses an adapter when the platform clipboard is not available.
    /// </remarks>
    public async Task PasteFromClipboardAsync()
    {
        if (IsReadOnlyInternal)
        {
            return;
        }

        if (ClipboardAdapter is not null || !RichTextSystemClipboard.IsAvailable(GetSystemClipboard()))
        {
            PasteFromAdapter(GetClipboardAdapter());
            return;
        }

        await PasteFromSystemClipboardAsync().ConfigureAwait(true);
    }

    /// <summary>Ensures that the RichTextBox context menu exists and returns it.</summary>
    /// <returns>The context menu used by the control.</returns>
    public ContextMenu EnsureContextMenu()
    {
        var nextContextMenu = _state.ContextMenu ?? CreateContextMenu();
        _state = _state with { ContextMenu = nextContextMenu };
        UpdateContextMenuState();
        return _state.ContextMenu;
    }

    /// <summary>Enables or disables the context menu items to match the current state. The menu is created if it does not exist.</summary>
    public void RefreshContextMenuState()
    {
        var nextContextMenu = _state.ContextMenu ?? CreateContextMenu();
        _state = _state with { ContextMenu = nextContextMenu };
        UpdateContextMenuState();
    }

    /// <summary>Replaces the selection with dropped text when drag and drop is enabled and the control can be edited.</summary>
    /// <param name="text">The dropped plain text, HTML or Rich Text Format (RTF) content. <see langword="null"/> or white space inserts nothing.</param>
    /// <returns><see langword="true"/> when the content was accepted; otherwise, <see langword="false"/>.</returns>
    public bool TryDropText(string? text)
    {
        if (!IsDragDropEnabled || IsReadOnlyInternal)
        {
            return false;
        }

        var limits = Limits;
        var textPayload = string.Empty;
        if (!TryEdit(() => textPayload = RichTextHelpers.NormalizeClipboardText(text, limits)) || string.IsNullOrWhiteSpace(textPayload))
        {
            return false;
        }

        if (textPayload.StartsWith("{\\rtf", StringComparison.Ordinal))
        {
            return RtfDocumentConverter.TryToHtml(textPayload, limits) is { } html && TryEdit(() => PasteHtml(html));
        }

        return TryEdit(RichTextHelpers.LooksLikeHtml(textPayload)
            ? () => PasteHtml(textPayload)
            : () => ReplaceSelection(textPayload));
    }

    /// <summary>Inserts a dropped image when drag and drop and image drop are enabled and the control can be edited.</summary>
    /// <param name="imageSource">A data URI for an image, or a URI or path that ends in .png, .jpg, .jpeg, .gif, .bmp or .webp.</param>
    /// <returns><see langword="true"/> when an image was accepted; otherwise, <see langword="false"/>.</returns>
    public bool TryDropImage(string? imageSource) =>
        imageSource is not null && TryInsertImage(imageSource, requireDragDrop: true);

    /// <summary>Undoes the last action.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Undo() => UndoCommand.Execute(null);

    /// <summary>Redoes the last undone action.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Redo() => RedoCommand.Execute(null);

    /// <summary>Saves the HTML content to a stream as UTF-8.</summary>
    /// <param name="stream">The stream to save to. It stays open.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Save(Stream stream) => Save(stream, null);

    /// <summary>Saves the HTML content to a stream using the requested encoding.</summary>
    /// <param name="stream">The stream to save to. It stays open.</param>
    /// <param name="encoding">The encoding to use, or <see langword="null"/> for UTF-8.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    public void Save(Stream stream, Encoding? encoding)
    {
        ArgumentExceptionHelper.ThrowIfNull(stream);
        encoding ??= Encoding.UTF8;
        var bytes = encoding.GetBytes(Text ?? string.Empty);
        stream.Write(bytes, 0, bytes.Length);
    }

    /// <summary>Saves content to a stream in the requested format. Text formats use UTF-8.</summary>
    /// <param name="stream">The stream to save to. It stays open.</param>
    /// <param name="format">The data format to save.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Save(Stream stream, RichTextDataFormat format) => Save(stream, format, null);

    /// <summary>Saves content to a stream in the requested format and encoding. An unknown format saves HTML.</summary>
    /// <param name="stream">The stream to save to. It stays open.</param>
    /// <param name="format">The data format to save. DOCX is the Microsoft Word document format.</param>
    /// <param name="encoding">The encoding for text formats, or <see langword="null"/> for UTF-8. DOCX ignores it.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    public void Save(Stream stream, RichTextDataFormat format, Encoding? encoding)
    {
        ArgumentExceptionHelper.ThrowIfNull(stream);
        if (format == RichTextDataFormat.Docx)
        {
            using var package = DocxDocumentConverter.WriteDocx(GetDocxExportHtml(), Limits);
            package.WriteTo(stream);
            return;
        }

        encoding ??= Encoding.UTF8;
        var content = format switch
        {
            RichTextDataFormat.PlainText => PlainText,
            RichTextDataFormat.Html => Html,
            RichTextDataFormat.Markdown => Markdown,
            RichTextDataFormat.Rtf => RtfDocumentConverter.ToRtf(Html, Limits),
            _ => Html,
        };
        var bytes = encoding.GetBytes(content);
        stream.Write(bytes, 0, bytes.Length);
    }

    /// <summary>Replaces the content with HTML read from a stream as UTF-8. The undo history is cleared.</summary>
    /// <param name="stream">The stream to load from. It is closed after reading.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Load(Stream stream) => Load(stream, null);

    /// <summary>Replaces the content with HTML read from a stream using the requested encoding. The undo history is cleared.</summary>
    /// <param name="stream">The stream to load from. It is closed after reading.</param>
    /// <param name="encoding">The encoding to use, or <see langword="null"/> for UTF-8.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    public void Load(Stream stream, Encoding? encoding)
    {
        ArgumentExceptionHelper.ThrowIfNull(stream);
        encoding ??= Encoding.UTF8;
        using var reader = new StreamReader(stream, encoding);
        SetHtml(reader.ReadToEnd());
    }

    /// <summary>Replaces the content from a stream in the requested format. RTF uses Latin-1 and other text formats use UTF-8.</summary>
    /// <param name="stream">The stream to load from.</param>
    /// <param name="format">The data format to load.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Load(Stream stream, RichTextDataFormat format) => Load(stream, format, null);

    /// <summary>Replaces the content from a stream in the requested format and encoding. An unknown format is read as HTML.</summary>
    /// <param name="stream">The stream to load from.</param>
    /// <param name="format">The data format to load.</param>
    /// <param name="encoding">The encoding for text formats, or <see langword="null"/> for Latin-1 with RTF and UTF-8 otherwise. DOCX ignores it.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidDataException">The DOCX document is damaged or too large.</exception>
    /// <exception cref="NotSupportedException">The DOCX document has macros, embedded objects, external resources or other content the editor cannot open.</exception>
    /// <remarks>The undo history is cleared. Text formats close the stream after reading.</remarks>
    public void Load(Stream stream, RichTextDataFormat format, Encoding? encoding)
    {
        ArgumentExceptionHelper.ThrowIfNull(stream);
        if (format == RichTextDataFormat.Docx)
        {
            SetHtml(DocxDocumentConverter.ToHtml(stream, Limits));
            return;
        }

        encoding ??= format == RichTextDataFormat.Rtf ? Encoding.Latin1 : Encoding.UTF8;
        using var reader = new StreamReader(stream, encoding);
        var content = reader.ReadToEnd();
        if (format == RichTextDataFormat.PlainText)
        {
            SetPlainText(content);
        }
        else if (format == RichTextDataFormat.Markdown)
        {
            SetMarkdown(content);
        }
        else if (format == RichTextDataFormat.Rtf)
        {
            SetHtml(RtfDocumentConverter.ToHtml(content, Limits));
        }
        else
        {
            SetHtml(content);
        }
    }

    /// <summary>Creates an embeddable image source from a dropped storage file.</summary>
    /// <param name="file">The dropped storage file.</param>
    /// <returns>
    /// A file URI for a valid local image, a data URI for a valid image with no local path, or the web address of an HTTP or HTTPS file that cannot be checked.
    /// Otherwise <see langword="null"/>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<string?> TryCreateDroppedImageSourceAsync(IStorageFile file) =>
        RichTextHelpers.TryCreateImageSourceAsync(file, ControlResourceLimits.Default.MaximumImageBytes);

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        InputClient.Cancel();

        if (e is null)
        {
            return;
        }

        // Unsubscribe from old controls
        if (_state.EditingTextBox is not null)
        {
            _state.EditingTextBox.TextChanged -= OnTextBoxTextChanged;
            _state.EditingTextBox.PropertyChanged -= OnTextBoxPropertyChanged;
            _state.EditingTextBox.GotFocus -= OnTextBoxGotFocus;
            _state.EditingTextBox.LostFocus -= OnTextBoxLostFocus;
        }

        // Find template parts
        DetachDocumentPresenters();

        FindTemplateParts(e.NameScope);
        AttachPagedPresenter();

        // Setup editing text box
        if (_state.EditingTextBox is not null)
        {
            _state.EditingTextBox.AcceptsReturn = AcceptsReturn;
            _state.EditingTextBox.AcceptsTab = AcceptsTab;
            _state.EditingTextBox.IsReadOnly = IsReadOnly || IsTextSelectionEnabled;
            _state.EditingTextBox.TextWrapping = TextWrapping;
            ScrollViewer.SetHorizontalScrollBarVisibility(
                _state.EditingTextBox,
                HorizontalScrollBarVisibility);
            ScrollViewer.SetVerticalScrollBarVisibility(
                _state.EditingTextBox,
                VerticalScrollBarVisibility);
            _state.EditingTextBox.CaretBrush = CaretBrush;
            _state.EditingTextBox.SelectionBrush = SelectionBrush;
            _state.EditingTextBox.Text = Document.PlainText;

            _state.EditingTextBox.TextChanged += OnTextBoxTextChanged;
            _state.EditingTextBox.PropertyChanged += OnTextBoxPropertyChanged;
            _state.EditingTextBox.GotFocus += OnTextBoxGotFocus;
            _state.EditingTextBox.LostFocus += OnTextBoxLostFocus;
            _state.EditingTextBox.ContextMenu = _state.ContextMenu;
            DragDrop.SetAllowDrop(_state.EditingTextBox, IsDragDropEnabled && !IsReadOnlyInternal);
        }

        if (_state.FormattedPresenter is not null)
        {
            _state.FormattedPresenter.HyperlinkActivated += OnDocumentHyperlinkActivated;
            _state.FormattedPresenter.TextWrapping = TextWrapping;
            _state.FormattedPresenter.ContextMenu = _state.ContextMenu;
            DragDrop.SetAllowDrop(_state.FormattedPresenter, IsDragDropEnabled && !IsReadOnlyInternal);
        }

        ApplyResourceLimits();

        // Initialize document. A document over a limit that has since been lowered stays as it was.
        _ = TryEdit(() => Document.SetText(Text));
        ClampSelectionToDocument();
        UpdateFormattedPresenter();
        UpdateDisplayMode();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        // The base method refuses a null change.
        base.OnPropertyChanged(change);
        if (change.Property == ResourceLimitsProperty)
        {
            ApplyResourceLimits();
        }

        if (_state.IsUpdating)
        {
            return;
        }

        if (IsPageProperty(change.Property))
        {
            UpdateFormattedPresenter();
            return;
        }

        if (change.Property == SelectionStartProperty || change.Property == SelectionEndProperty || change.Property == CaretIndexProperty)
        {
            UpdatePageSelection();
        }

        if (!_propertyChangedHandlers.TryGetValue(change.Property, out var handler))
        {
            return;
        }

        handler();
    }

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e is null)
        {
            base.OnKeyDown(e!);
            return;
        }

        if (TryHandleShortcut(e) || HandlePageKey(e))
        {
            return;
        }

        base.OnKeyDown(e);
    }

    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_state.IsSelectingPage)
        {
            return;
        }

        _state = _state with { IsSelectingPage = false };
        e.Pointer.Capture(null);
    }

    /// <inheritdoc/>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);

        if (!IsPageLayoutEnabled)
        {
            _ = _state.EditingTextBox?.Focus();
        }

        UpdatePageSelection();

        UpdateDisplayMode();
    }

    /// <summary>Determines whether a property affects paper layout.</summary>
    /// <param name="property">The changed property.</param>
    /// <returns>Whether pagination requires refresh.</returns>
    private static bool IsPageProperty(AvaloniaProperty property) => property == IsPageLayoutEnabledProperty
        || property == PageSizeProperty || property == PagePaddingProperty || property == PageSpacingProperty;

    /// <summary>Finds the parts of the control template, and makes the context menu when there is none yet.</summary>
    /// <param name="scope">The names of the template.</param>
    private void FindTemplateParts(INameScope scope)
    {
        _state = _state with
        {
            EditingTextBox = scope.Find<global::Avalonia.Controls.TextBox>("PART_TextBox"),
            FormattedPresenter = scope.Find<FormattedTextPresenter>("PART_FormattedPresenter"),
            DisplayScrollViewer = scope.Find<global::Avalonia.Controls.ScrollViewer>("PART_DisplayScrollViewer"),
            ImageOverlay = scope.Find<Canvas>("PART_ImageOverlay"),
            PagedPresenter = scope.Find<PagedDocumentPresenter>("PART_PagedPresenter"),
            PageScrollViewer = scope.Find<global::Avalonia.Controls.ScrollViewer>("PART_PageScrollViewer"),
        };

        // The menu is made first, because making it changes the state that the next line copies.
        var contextMenu = _state.ContextMenu ?? CreateContextMenu();
        _state = _state with { ContextMenu = contextMenu };
    }

    /// <summary>Detaches callbacks from the previous template presenters.</summary>
    private void DetachDocumentPresenters()
    {
        if (_state.FormattedPresenter is not null)
        {
            _state.FormattedPresenter.HyperlinkActivated -= OnDocumentHyperlinkActivated;
        }

        if (_state.PagedPresenter is null)
        {
            return;
        }

        _state.PagedPresenter.HyperlinkActivated -= OnDocumentHyperlinkActivated;
        _state.PagedPresenter.PaginationChanged -= OnPaginationChanged;
    }

    /// <summary>Attaches callbacks to the paged template presenter.</summary>
    private void AttachPagedPresenter()
    {
        if (_state.PagedPresenter is null)
        {
            return;
        }

        _state.PagedPresenter.HyperlinkActivated += OnDocumentHyperlinkActivated;
        _state.PagedPresenter.PaginationChanged += OnPaginationChanged;
    }
}
