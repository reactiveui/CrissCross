// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using InnerTextBox = Avalonia.Controls.TextBox;
using NativeScrollViewer = Avalonia.Controls.ScrollViewer;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box template tests share.</summary>
internal static class RichTextBoxTemplateFixtures
{
    /// <summary>The name of the text box in the template.</summary>
    internal const string TextBoxPart = "PART_TextBox";

    /// <summary>The name of the formatted view in the template.</summary>
    internal const string PresenterPart = "PART_FormattedPresenter";

    /// <summary>Clicks a letter with the right mouse button.</summary>
    /// <param name="host">The window.</param>
    /// <param name="presenter">The view that shows the letter.</param>
    /// <param name="offset">The position of the letter.</param>
    internal static void RightClick(ControlHost host, FormattedTextPresenter presenter, int offset)
    {
        var caret = presenter.GetDocumentCaretRect(offset);
        var point = host.GetPosition(presenter, caret.X + 1, caret.Center.Y);
        host.Window.MouseDown(point, MouseButton.Right);
        host.Window.MouseUp(point, MouseButton.Right);
    }
}
