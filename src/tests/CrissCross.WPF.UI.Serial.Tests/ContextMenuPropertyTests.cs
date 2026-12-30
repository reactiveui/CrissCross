// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using ContextMenu = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Styles.Controls.ContextMenu;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ContextMenu</c>.</summary>
public sealed class ContextMenuPropertyTests
{
    /// <summary>Nothing is added to a dictionary without the base menu style or the menu type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddEditorContextMenuDefaultStyle_WithoutItsStyleOrType_AddsNothing()
    {
        var empty = new ResourceDictionary();
        var styled = new ResourceDictionary { ["UiContextMenu"] = new Style(typeof(System.Windows.Controls.ContextMenu)) };
        ContextMenu.AddEditorContextMenuDefaultStyle(empty, typeof(Application).Assembly);
        ContextMenu.AddEditorContextMenuDefaultStyle(styled, typeof(string).Assembly);
        await Assert.That(empty.Count == 0 && styled.Count == 1).IsTrue();
    }
}
