// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using InnerTextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box selection tests share.</summary>
internal static class RichTextBoxSelectionFixtures
{
    /// <summary>The text of the document.</summary>
    internal const string Words = "one two six";

    /// <summary>The position of the second word.</summary>
    internal const int SecondWord = 4;

    /// <summary>The length of the second word.</summary>
    internal const int WordLength = 3;

    /// <summary>Creates an editor that holds three words.</summary>
    /// <returns>The editor.</returns>
    internal static Editor CreateEditor()
    {
        var editor = new Editor();
        editor.SetPlainText(Words);
        return editor;
    }

    /// <summary>Finds the text box inside an editor.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The text box.</returns>
    /// <exception cref="InvalidOperationException">The editor has no text box.</exception>
    internal static InnerTextBox FindTextBox(Editor editor)
    {
        foreach (var visual in editor.GetVisualDescendants())
        {
            if (visual is InnerTextBox inner)
            {
                return inner;
            }
        }

        throw new InvalidOperationException("The editor has no text box.");
    }
}
