// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Templates;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using EditingTextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box continuous editing tests share.</summary>
internal static class RichTextBoxContinuousEditingFixtures
{
    /// <summary>Applies the same composed editing part used by the production template.</summary>
    /// <param name="input">The native Avalonia input control.</param>
    /// <returns>The initialized rich editor.</returns>
    internal static RichTextBox CreateEditor(EditingTextBox input)
    {
        var template = new FuncControlTemplate<RichTextBox>((_, scope) =>
            {
                scope.Register("PART_TextBox", input);
                return input;
            });
        var editor = new RichTextBox { Template = template };
        editor.ApplyTemplate();
        return editor;
    }
}
