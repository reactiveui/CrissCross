// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box formatting tests share.</summary>
internal static class RichTextBoxFormattingFixtures
{
    /// <summary>The text of the document.</summary>
    internal const string Words = "one two six";

    /// <summary>The position of the second word.</summary>
    internal const int SecondWord = 4;

    /// <summary>The length of a word.</summary>
    internal const int WordLength = 3;

    /// <summary>The font size to set.</summary>
    internal const double FontSize = 12.5;

    /// <summary>Gets the methods that format the selection, by name.</summary>
    internal static IReadOnlyDictionary<string, Action<Editor>> Formats => new Dictionary<string, Action<Editor>>(StringComparer.Ordinal)
    {
        ["italic"] = static editor => editor.ToggleItalic(),
        ["underline"] = static editor => editor.ToggleUnderline(),
        ["strikethrough"] = static editor => editor.ToggleStrikethrough(),
        ["font"] = static editor => editor.SetSelectionFontFamily("Arial"),
        ["size"] = static editor => editor.SetSelectionFontSize(FontSize),
        ["foreground"] = static editor => editor.SetSelectionForeground(Colors.Red),
        ["highlight"] = static editor => editor.SetSelectionHighlight(Colors.Lime),
    };

    /// <summary>Creates an editor with text.</summary>
    /// <returns>The editor.</returns>
    internal static Editor CreateEditor()
    {
        var editor = new Editor();
        editor.SetHtml(Words);
        return editor;
    }
}
