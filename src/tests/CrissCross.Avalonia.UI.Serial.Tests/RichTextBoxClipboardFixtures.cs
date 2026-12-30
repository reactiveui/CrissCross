// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box clipboard tests share.</summary>
internal static class RichTextBoxClipboardFixtures
{
    /// <summary>The text of the document.</summary>
    internal const string Words = "one two";

    /// <summary>The length of the first word.</summary>
    internal const int WordLength = 3;

    /// <summary>The plain text on the clipboard.</summary>
    internal const string Plain = "plain";

    /// <summary>A picture that needs no file.</summary>
    internal const string Picture = "data:image/gif;base64,R0lGODlhAQABAAAAACw=";

    /// <summary>Gets the commands that change the document, by name.</summary>
    internal static IReadOnlyDictionary<string, Action<Editor>> Changes => new Dictionary<string, Action<Editor>>(StringComparer.Ordinal)
    {
        ["cut"] = static editor => editor.Cut(),
        ["paste"] = static editor => editor.Paste(),
        ["undo"] = static editor => editor.Undo(),
        ["redo"] = static editor => editor.Redo(),
        ["bold"] = static editor => editor.ToggleBold(),
        ["size"] = static editor => editor.SetSelectionFontSize(WordLength),
    };

    /// <summary>Creates an editor whose first word is selected.</summary>
    /// <param name="clipboard">The clipboard it uses.</param>
    /// <returns>The editor.</returns>
    internal static Editor CreateEditor(RichTextMemoryClipboardAdapter clipboard)
    {
        var editor = new Editor { ClipboardAdapter = clipboard };
        editor.SetHtml(Words);
        editor.Select(0, WordLength);
        return editor;
    }
}
