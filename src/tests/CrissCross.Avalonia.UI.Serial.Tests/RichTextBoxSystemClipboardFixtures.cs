// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input.Platform;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box system clipboard tests share.</summary>
internal static class RichTextBoxSystemClipboardFixtures
{
    /// <summary>The document.</summary>
    internal const string Content = "<p>Hello <strong>world</strong></p>";

    /// <summary>The word that is copied.</summary>
    internal const string Word = "world";

    /// <summary>The offset of the word that is copied.</summary>
    internal const int WordStart = 6;

    /// <summary>The longest time to wait for the clipboard.</summary>
    internal static readonly TimeSpan ClipboardTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Creates an editor with one word selected.</summary>
    /// <returns>The editor.</returns>
    internal static RichTextBox CreateEditor()
    {
        var editor = new RichTextBox();
        editor.SetHtml(Content);
        editor.Select(WordStart, Word.Length);
        return editor;
    }
}
