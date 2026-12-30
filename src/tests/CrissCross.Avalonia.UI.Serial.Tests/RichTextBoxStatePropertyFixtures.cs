// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using Avalonia;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using MenuItem = Avalonia.Controls.MenuItem;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box state tests share.</summary>
internal static class RichTextBoxStatePropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 200;

    /// <summary>A format which has no name.</summary>
    internal const int UnknownFormat = 99;

    /// <summary>A context menu action which has no name.</summary>
    internal const int UnknownAction = 99;

    /// <summary>A document with a link, then plain text.</summary>
    internal const string Linked = "<p><a href='https://example.com/'>link</a> text</p><p>more</p>";

    /// <summary>Opens the menu over an editor and compares each item with what is possible.</summary>
    /// <param name="isReadOnly">Whether the editor is read only.</param>
    /// <param name="isFormatting">Whether formatting is enabled.</param>
    /// <param name="isSelected">Whether a character is selected.</param>
    /// <param name="isOnLink">Whether the selection starts on the link.</param>
    /// <param name="isUnnamed">Whether the first item has no header.</param>
    /// <returns><see langword="true"/> when every item agrees.</returns>
    internal static bool MenuAgrees(bool isReadOnly, bool isFormatting, bool isSelected, bool isOnLink, bool isUnnamed)
    {
        var editor = new RichTextBox { Text = Linked, IsReadOnly = isReadOnly, IsFormattingEnabled = isFormatting, ClipboardAdapter = new ScriptedClipboard() };
        var window = new Window { Content = editor };
        window.Show();
        try
        {
            window.UpdateLayout();
            var menu = editor.ContextMenu!;
            var items = Array.ConvertAll(Array.FindAll((object[])menu.ItemsSource!, static item => item is MenuItem), static item => (MenuItem)item);
            if (isUnnamed)
            {
                items[0].Header = null;
            }

            editor.Select(isOnLink ? 0 : editor.Document.Length - 1, isSelected ? 1 : 0);
            menu.Open(editor);
            var canEdit = !isReadOnly && isFormatting;
            var result = true;
            foreach (var item in items)
            {
                var header = item.Header?.ToString();
                var expected = header == "Clear Formatting"
                    ? editor.ClearFormattingCommand.CanExecute(null)
                    : IsPossible(header, canEdit, isSelected, isOnLink, isReadOnly);
                result &= item.IsEnabled == expected;
            }

            menu.Close();
            return result;
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Gets whether what a menu item does is possible.</summary>
    /// <param name="header">The item's header.</param>
    /// <param name="canEdit">Whether formatting can change.</param>
    /// <param name="isSelected">Whether a character is selected.</param>
    /// <param name="isOnLink">Whether the selection starts on the link.</param>
    /// <param name="isReadOnly">Whether the editor is read only.</param>
    /// <returns>Whether the item should be enabled.</returns>
    internal static bool IsPossible(string? header, bool canEdit, bool isSelected, bool isOnLink, bool isReadOnly) => header switch
    {
        null or "Select All" => true,
        "Cut" => isSelected && !isReadOnly,
        "Copy" => isSelected,
        "Paste" => !isReadOnly,
        "Undo" or "Redo" => false,
        "Open Hyperlink" => isOnLink,
        "Edit Hyperlink" or "Remove Hyperlink" => canEdit && isOnLink,
        _ => canEdit,
    };

    /// <summary>A clipboard whose flags are set apart from its values.</summary>
    internal sealed class ScriptedClipboard : IRichTextClipboardAdapter
    {
        /// <inheritdoc/>
        public bool ContainsPlainText { get; init; }

        /// <inheritdoc/>
        public bool ContainsHtml { get; init; }

        /// <inheritdoc/>
        public bool ContainsImage => false;

        /// <inheritdoc/>
        public string? PlainText { get; set; }

        /// <inheritdoc/>
        public string? HtmlText { get; set; }

        /// <inheritdoc/>
        public string? ImageSource { get; set; }

        /// <inheritdoc/>
        public void SetPlainText(string? text) => PlainText = text;

        /// <inheritdoc/>
        public void SetHtml(string? html) => HtmlText = html;

        /// <inheritdoc/>
        public void SetImage(string? imageSource) => ImageSource = imageSource;
    }

    /// <summary>An editor which lets a test call what a subclass can.</summary>
    internal sealed class OpenEditor : RichTextBox
    {
        /// <summary>Calls each override with no arguments.</summary>
        internal void CallNothing()
        {
            OnApplyTemplate(null!);
            OnKeyDown(null!);
        }

        /// <summary>Opens a link.</summary>
        /// <param name="address">The address.</param>
        /// <returns>Whether it opened.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task<bool> Launch(Uri address) => LaunchHyperlinkAsync(address);
    }
}
