// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box file tests share.</summary>
internal static class RichTextBoxFileFixtures
{
    /// <summary>The text of the document.</summary>
    internal const string Words = "Caf\u00E9 plan";

    /// <summary>The document.</summary>
    internal const string Content = "<p>Caf\u00E9 <strong>plan</strong></p>";

    /// <summary>Creates an editor with a document.</summary>
    /// <returns>The editor.</returns>
    internal static RichTextBox CreateEditor()
    {
        var editor = new RichTextBox();
        editor.SetHtml(Content);
        return editor;
    }
}
