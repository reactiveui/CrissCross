// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using TreeGrid = CrissCross.Reactive.WinUI.UI.Controls.TreeGrid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TreeGrid = CrissCross.WinUI.UI.Controls.TreeGrid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the headers of <c>TreeGrid</c> across templates.</summary>
public sealed partial class TreeGridPropertyTests
{
    /// <summary>A replaced template releases the headers, so that the next one can show them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_WithANewTemplate_ReleasesTheHeaders()
    {
        var grid = new TreeGrid();
        grid.Headers.Add(new() { Title = "Name" });
        ItemsControl? first = null;
        var released = false;
        await TestWindow.Show(grid, () =>
        {
            first = TestWindow.Find<ItemsControl>(grid, "PART_Headers");
            grid.Template = (ControlTemplate)XamlReader.Load(
                "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" TargetType=\"ListView\"><Grid/></ControlTemplate>");
            _ = grid.ApplyTemplate();
            grid.UpdateLayout();
            released = first is not null && first.ItemsSource is null;
        });

        await Assert.That(first).IsNotNull();
        await Assert.That(released).IsTrue();
    }
}
