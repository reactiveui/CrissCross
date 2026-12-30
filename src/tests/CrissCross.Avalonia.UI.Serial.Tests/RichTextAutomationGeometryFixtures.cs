// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text automation geometry tests share.</summary>
internal static class RichTextAutomationGeometryFixtures
{
    /// <summary>The number of lines in a long document.</summary>
    internal const int LineCount = 60;

    /// <summary>A line that is not at either end.</summary>
    internal const int MiddleLine = 30;

    /// <summary>A place in the left half of a letter, as a part of its width.</summary>
    internal const double LeftPart = 0.25;

    /// <summary>The text of a line, without its number.</summary>
    internal const string Line = "line ";

    /// <summary>The space above the editor.</summary>
    internal const double Space = 30;

    /// <summary>The size of the editor.</summary>
    internal const double Size = 200;

    /// <summary>Creates an editor with more lines than it can show.</summary>
    /// <param name="mode">The view of the editor.</param>
    /// <returns>The editor.</returns>
    internal static Editor CreateLongEditor(RichTextEditMode mode)
    {
        var html = new System.Text.StringBuilder();
        for (var index = 0; index < LineCount; index++)
        {
            _ = html.Append(index == 0 ? string.Empty : "<br>").Append(Line).Append(index);
        }

        var editor = new Editor { EditMode = mode, Width = Size, Height = Size };
        editor.SetHtml(html.ToString());
        return editor;
    }
}
