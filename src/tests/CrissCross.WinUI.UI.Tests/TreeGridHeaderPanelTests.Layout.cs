// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;
using NativeContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="TreeGridHeaderPanel"/> places its headers.</summary>
public sealed partial class TreeGridHeaderPanelTests
{
    /// <summary>The height of the narrow header.</summary>
    private const double Low = 20D;

    /// <summary>The height of the wide header.</summary>
    private const double High = 30D;

    /// <summary>The width of the narrow header.</summary>
    private const double Narrow = 40D;

    /// <summary>The width of the wide header.</summary>
    private const double Wide = 70D;

    /// <summary>The room offered to the panel.</summary>
    private const float Room = 500F;

    /// <summary>Headers stand side by side, and those of one group share the widest width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_PlacesHeadersSideBySide()
    {
        var panel = new TreeGridHeaderPanel();
        var empty = default(Size);
        Size desired = default;
        var places = new HeaderPlaces(0D, 0D);
        await TestWindow.Show(panel, () =>
        {
            panel.Measure(new(Room, Room));
            empty = panel.DesiredSize;
            var first = new TreeGridHeader { Group = "a", Width = Narrow, Height = Low };
            var second = new NativeContentPresenter { Content = new TreeGridHeader { Group = "a", Width = Wide, Height = High } };
            panel.Children.Add(first);
            panel.Children.Add(second);
            panel.UpdateLayout();
            desired = panel.DesiredSize;
            places = new (first.ActualOffset.X, second.ActualOffset.X);
        });

        await Assert.That(empty.Width).IsEqualTo(0D);
        await Assert.That(new DesiredExtent(desired.Width, desired.Height)).IsEqualTo(new(Wide + Wide, High));
        await Assert.That(places.SecondX).IsGreaterThanOrEqualTo(places.FirstX + Narrow);
    }
}
