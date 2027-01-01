// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using RibbonButton = Avalonia.Controls.Button;
using RibbonTextBox = Avalonia.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A reusable ribbon composed around a separate rich text editor.</summary>
[System.Diagnostics.DebuggerDisplay("RichTextEditorRibbon: {Editor}")]
public sealed class RichTextEditorRibbon : UserControl
{
    /// <summary>Identifies the <see cref="Editor"/> property.</summary>
    public static readonly StyledProperty<RichTextBox?> EditorProperty =
        AvaloniaProperty.Register<RichTextEditorRibbon, RichTextBox?>(nameof(Editor));

    /// <summary>The spacing between command groups.</summary>
    private const double GroupSpacing = 6;

    /// <summary>The space surrounding ribbon controls.</summary>
    private const double ButtonMargin = 2;

    /// <summary>The hyperlink address input width.</summary>
    private const double AddressWidth = 220;

    /// <summary>The default table row and column count.</summary>
    private const int DefaultTableDimension = 3;

    /// <summary>The body font size choice.</summary>
    private const double BodyFontSize = 12;

    /// <summary>The normal font size choice.</summary>
    private const double NormalFontSize = 16;

    /// <summary>The heading font size choice.</summary>
    private const double HeadingFontSize = 20;

    /// <summary>The title font size choice.</summary>
    private const double TitleFontSize = 28;

    /// <summary>The display font size choice.</summary>
    private const double DisplayFontSize = 36;

    /// <summary>The controls that insert document elements.</summary>
    private readonly List<Control> _insertionControls = [];

    /// <summary>The controls that require an editable selection.</summary>
    private readonly List<Control> _formattingControls = [];

    /// <summary>The values that change while the object is in use.</summary>
    private RichTextEditorRibbonState _state = new() { Status = new() };

    /// <summary>Initializes a new instance of the <see cref="RichTextEditorRibbon"/> class.</summary>
    public RichTextEditorRibbon() => BuildRibbon();

    /// <summary>Gets or sets the editor controlled by this ribbon.</summary>
    public RichTextBox? Editor
    {
        get => GetValue(EditorProperty);
        set => SetValue(EditorProperty, value);
    }

    /// <summary>Inserts the picture a person picks, when there is an editor for it and pictures can be picked.</summary>
    /// <param name="target">Where the picture goes, or <see langword="null"/> when no editor is attached.</param>
    /// <param name="canOpen">Whether the platform can show a file picker.</param>
    /// <param name="storage">Shows the picker.</param>
    /// <returns>A task that finishes when the picture is in the document, or nothing was to be done.</returns>
    internal static Task PickImageAsync(RibbonImageTarget? target, bool canOpen, IStorageProvider? storage) =>
        target is not { } place || !canOpen ? Task.CompletedTask : InsertPickedImageAsync(place, () => OpenImagePickerAsync(storage!));

    /// <summary>Puts the image file that the user picks in place of the text that was selected before picking.</summary>
    /// <param name="target">Where the picture goes. Nothing is inserted when the ribbon has moved to another editor by the time a file is picked.</param>
    /// <param name="pick">Asks the user for a file.</param>
    /// <returns>A task that completes when the image is inserted or refused.</returns>
    internal static async Task InsertPickedImageAsync(RibbonImageTarget target, Func<Task<IReadOnlyList<IStorageFile>>> pick)
    {
        var start = target.Editor.SelectionStart;
        var selection = new TextSlice(start, target.Editor.SelectionEnd - start);
        var files = await pick().ConfigureAwait(true);
        if (files.Count == 0 || !ReferenceEquals(target.Ribbon.Editor, target.Editor))
        {
            return;
        }

        await InsertImageAsync(target, selection, files[0].Name, files[0].OpenReadAsync).ConfigureAwait(true);
    }

    /// <summary>Puts an image file in place of a selection. A file that cannot be read is reported in the ribbon.</summary>
    /// <param name="target">Where the picture goes. Nothing is inserted when the ribbon has moved to another editor by the time the file is read.</param>
    /// <param name="selection">The text to replace.</param>
    /// <param name="name">The name of the file. Its extension gives the image type.</param>
    /// <param name="open">Opens the file.</param>
    /// <returns>A task that completes when the image is inserted or refused.</returns>
    internal static async Task InsertImageAsync(RibbonImageTarget target, TextSlice selection, string name, Func<Task<Stream>> open)
    {
        try
        {
            await using var stream = await open().ConfigureAwait(true);
            await using var bytes = new MemoryStream();
            await stream.CopyToAsync(bytes).ConfigureAwait(true);
            var editor = target.Editor;
            if (!ReferenceEquals(target.Ribbon.Editor, editor))
            {
                return;
            }

            _ = editor.Focus();
            editor.Select(selection.Start, selection.Length);
            editor.ReplaceSelectionWithHtml($"<img src=\"data:{RichTextBox.RichTextHelpers.GetImageMimeType(name)};base64,{Convert.ToBase64String(bytes.ToArray())}\" />");
            target.Status.Text = string.Empty;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            target.Status.Text = $"The image could not be read: {exception.Message}";
        }
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != EditorProperty)
        {
            return;
        }

        ObserveEditor();
        BuildRibbon();
    }

    /// <inheritdoc/>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _state = _state with { Attached = true };
        ObserveEditor();
    }

    /// <inheritdoc/>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _state = _state with { Attached = false };
        ObserveEditor();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>Shows the system file picker for pictures.</summary>
    /// <param name="storage">The platform storage.</param>
    /// <returns>The picked files.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task<IReadOnlyList<IStorageFile>> OpenImagePickerAsync(IStorageProvider storage) =>
        storage.OpenFilePickerAsync(new() { Title = "Insert image", AllowMultiple = false, FileTypeFilter = [FilePickerFileTypes.ImageAll] });

    /// <summary>Adds a command button that preserves editor focus.</summary>
    /// <param name="panel">The command group.</param>
    /// <param name="label">The button label.</param>
    /// <param name="command">The editor command.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AddCommand(Panel panel, string label, ICommand? command) => panel.Children.Add(new RibbonButton
    {
        Content = label,
        Command = command,
        IsEnabled = command is not null,
        Focusable = false,
        Margin = new(ButtonMargin),
    });

    /// <summary>Adds a selection menu using the editor command's availability.</summary>
    /// <param name="panel">The group.</param>
    /// <param name="label">The menu label.</param>
    /// <param name="values">The command values.</param>
    /// <param name="command">The editor command.</param>
    private void AddChoices(Panel panel, string label, object[] values, ICommand? command)
    {
        var button = new RibbonButton { Content = label, Focusable = false, Margin = new(ButtonMargin), IsEnabled = command is not null };
        var menu = new ContextMenu();
        foreach (var value in values)
        {
            _ = menu.Items.Add(new MenuItem { Header = value is Color color ? color.ToString() : value.ToString(), Command = command, CommandParameter = value });
        }

        button.Click += (_, _) => menu.Open(button);
        panel.Children.Add(button);
        _formattingControls.Add(button);
    }

    /// <summary>Updates the editor subscription when the target or attachment changes.</summary>
    private void ObserveEditor()
    {
        if (_state.ObservedEditor is not null)
        {
            _state.ObservedEditor.PropertyChanged -= OnEditorPropertyChanged;
        }

        _state = _state with { ObservedEditor = _state.Attached ? Editor : null };
        if (_state.ObservedEditor is not null)
        {
            _state.ObservedEditor.PropertyChanged += OnEditorPropertyChanged;
        }

        RefreshInsertionState();
    }

    /// <summary>Updates insertion availability when the target changes mode.</summary>
    /// <param name="sender">The editor.</param>
    /// <param name="e">The property change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnEditorPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e) => RefreshInsertionState();

    /// <summary>Refreshes document insertion availability.</summary>
    private void RefreshInsertionState()
    {
        var enabled = Editor is { IsReadOnly: false, IsTextSelectionEnabled: false } editor && editor.EditMode != RichTextEditMode.Display;
        foreach (var control in _insertionControls)
        {
            control.IsEnabled = enabled;
        }

        foreach (var control in _formattingControls)
        {
            control.IsEnabled = Editor?.CanApplyFormatting == true;
        }
    }

    /// <summary>Builds command groups for the current editor.</summary>
    private void BuildRibbon()
    {
        _insertionControls.Clear();
        _formattingControls.Clear();
        _state = _state with { Status = new() };
        var panel = new global::Avalonia.Controls.StackPanel { Spacing = GroupSpacing };
        var commands = new WrapPanel();
        panel.Children.Add(commands);
        if (Editor is not { } editor)
        {
            Content = panel;
            return;
        }

        AddCommand(commands, "Undo", editor.UndoCommand);
        AddCommand(commands, "Redo", editor.RedoCommand);
        AddCommand(commands, "Cut", editor.CutCommand);
        AddCommand(commands, "Copy", editor.CopyCommand);
        AddCommand(commands, "Paste", editor.PasteCommand);
        AddCommand(commands, "Select all", editor.SelectAllCommand);
        AddCommand(commands, "Bold", editor.ToggleBoldCommand);
        AddCommand(commands, "Italic", editor.ToggleItalicCommand);
        AddCommand(commands, "Underline", editor.ToggleUnderlineCommand);
        AddCommand(commands, "Strike", editor.ToggleStrikethroughCommand);
        AddCommand(commands, "Clear", editor.ClearFormattingCommand);
        var formatting = new WrapPanel();
        panel.Children.Add(formatting);
        AddChoices(formatting, "Font", ["Arial", "Calibri", "Georgia", "Consolas"], editor.SetFontFamilyCommand);
        AddChoices(formatting, "Size", [BodyFontSize, NormalFontSize, HeadingFontSize, TitleFontSize, DisplayFontSize], editor.SetFontSizeCommand);
        AddChoices(formatting, "Text color", [Colors.Black, Colors.DarkBlue, Colors.DarkRed, Colors.DarkGreen], editor.SetForegroundCommand);
        AddChoices(formatting, "Highlight", [Colors.Transparent, Colors.Yellow, Colors.LightBlue, Colors.LightGreen], editor.SetHighlightCommand);
        panel.Children.Add(CreateParagraphGroup());
        var insert = new WrapPanel();
        panel.Children.Add(insert);
        var address = new RibbonTextBox { PlaceholderText = "https://example.com", Width = AddressWidth, Margin = new(ButtonMargin) };
        insert.Children.Add(address);
        _insertionControls.Add(address);
        AddInsertion(insert, "Link", () =>
        {
            if (Uri.TryCreate(address.Text, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeMailto))
            {
                Editor?.InsertHyperlink(uri);
                _state.Status.Text = string.Empty;
            }
            else
            {
                _state.Status.Text = "Enter an absolute HTTP, HTTPS, or mail address.";
            }
        });
        AddInsertion(insert, "Table 3 \u00D7 3", () => Editor?.InsertTable(DefaultTableDimension, DefaultTableDimension)); // multiplication sign
        AddInsertion(insert, "Page break", () => Editor?.InsertPageBreak());
        var image = new RibbonButton { Content = "Image\u2026", Focusable = false, Margin = new(ButtonMargin) }; // ellipsis
        image.Click += OnImageClick;
        insert.Children.Add(image);
        _insertionControls.Add(image);
        panel.Children.Add(_state.Status);
        Content = panel;
        RefreshInsertionState();
    }

    /// <summary>Creates paragraph alignment and list controls.</summary>
    /// <returns>The paragraph command group.</returns>
    private WrapPanel CreateParagraphGroup()
    {
        var paragraphs = new WrapPanel();
        AddInsertion(paragraphs, "Align left", () => Editor?.SetSelectionParagraphAlignment(TextAlignment.Left));
        AddInsertion(paragraphs, "Center", () => Editor?.SetSelectionParagraphAlignment(TextAlignment.Center));
        AddInsertion(paragraphs, "Align right", () => Editor?.SetSelectionParagraphAlignment(TextAlignment.Right));
        AddInsertion(paragraphs, "Justify", () => Editor?.SetSelectionParagraphAlignment(TextAlignment.Justify));
        AddInsertion(paragraphs, "Bullets", () => Editor?.ToggleBulletedList());
        AddInsertion(paragraphs, "Numbering", () => Editor?.ToggleNumberedList());
        _formattingControls.AddRange(paragraphs.Children);

        return paragraphs;
    }

    /// <summary>Adds a document insertion action.</summary>
    /// <param name="panel">The group.</param>
    /// <param name="label">The button label.</param>
    /// <param name="action">The insertion action.</param>
    private void AddInsertion(Panel panel, string label, Action action)
    {
        var button = new RibbonButton { Content = label, Focusable = false, Margin = new(ButtonMargin) };
        button.Click += (_, _) =>
        {
            action();
            _ = Editor?.Focus();
        };
        panel.Children.Add(button);
        _insertionControls.Add(button);
    }

    /// <summary>Loads an image selected through the platform file picker.</summary>
    /// <param name="sender">The image button.</param>
    /// <param name="e">The click event.</param>
    private async void OnImageClick(object? sender, RoutedEventArgs e)
    {
        var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
        RibbonImageTarget? target = Editor is { } editor ? new(editor, this, _state.Status) : null;
        await PickImageAsync(target, storage?.CanOpen == true, storage).ConfigureAwait(true);
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct RichTextEditorRibbonState
    {
        /// <summary>Gets the text that reports insertion failures without interrupting the document.</summary>
        public global::Avalonia.Controls.TextBlock Status { get; init; }

        /// <summary>Gets the currently subscribed editor.</summary>
        public RichTextBox? ObservedEditor { get; init; }

        /// <summary>Gets a value indicating whether the ribbon is attached to a visual tree.</summary>
        public bool Attached { get; init; }
    }
}
