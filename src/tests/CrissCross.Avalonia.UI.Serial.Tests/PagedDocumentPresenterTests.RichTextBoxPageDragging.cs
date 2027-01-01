// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
using static CrissCross.Avalonia.UI.Tests.RichTextBoxPageInteractionFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PagedDocumentPresenter</c>.</summary>
public sealed partial class PagedDocumentPresenterTests
{
    /// <summary>Checks dragging reports a selection only when the pointer reaches another position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Dragging_WithinOnePosition_ReportsNoSelectionChange()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var pages = FindPages(editor);
        var changes = 0;
        host.Window.MouseDown(GetPoint(host, pages, Start), MouseButton.Left);
        editor.SelectionChanged += (_, _) => changes++;

        host.Window.MouseMove(GetPoint(host, pages, End));
        host.Window.MouseMove(GetPoint(host, pages, End));
        host.Window.MouseUp(GetPoint(host, pages, End), MouseButton.Left);

        await Assert.That(changes).IsEqualTo(1);
        await Assert.That(editor.SelectionStart).IsEqualTo(Start);
        await Assert.That(editor.SelectionEnd).IsEqualTo(End);
    }
}
