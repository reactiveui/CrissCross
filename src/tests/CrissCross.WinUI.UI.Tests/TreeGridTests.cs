// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="TreeGrid"/> while it is shown.</summary>
public sealed class TreeGridTests
{
    /// <summary>A loaded grid shows its headers and makes rows of its own type.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Loaded_ShowsTheHeadersAndItsOwnRows()
    {
        var grid = new TreeGrid();
        var header = new TreeGridHeader { Title = "Name" };
        grid.Headers.Add(header);
        grid.ItemsSource = new List<string> { "row" };

        await TestWindow.Show(grid, async () =>
        {
            var shown = TestWindow.Find<ItemsControl>(grid, "PART_Headers");

            await Assert.That(shown?.ItemsSource).IsSameReferenceAs(grid.Headers);
            await Assert.That(await TestWindow.WaitUntil(() => grid.ContainerFromIndex(0) is TreeGridItem)).IsTrue();
            await Assert.That(await TestWindow.WaitUntil(() => header.ActualWidth > 0D)).IsTrue();
        });
    }
}
