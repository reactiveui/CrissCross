// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box shortcut tests share.</summary>
internal static class RichTextBoxShortcutFixtures
{
    /// <summary>The text of the document.</summary>
    internal const string Words = "one two";

    /// <summary>The length of the first word.</summary>
    internal const int WordLength = 3;

    /// <summary>The modifiers that Windows reports for AltGr, which types letters such as a with ogonek (U+0105) on many keyboards.</summary>
    internal const RawInputModifiers AltGr = RawInputModifiers.Control | RawInputModifiers.Alt;

    /// <summary>Creates an editor.</summary>
    /// <returns>The editor.</returns>
    internal static Editor CreateEditor()
    {
        var editor = new Editor { ClipboardAdapter = new RichTextMemoryClipboardAdapter(), IsDragDropEnabled = true };
        editor.SetHtml(Words);
        return editor;
    }
}
