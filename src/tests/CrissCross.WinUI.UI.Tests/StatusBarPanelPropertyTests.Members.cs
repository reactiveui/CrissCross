// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.Foundation;
#if REACTIVE_SHIM
using LayoutInformation = Microsoft.UI.Xaml.Controls.Primitives.LayoutInformation;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using StatusBarPanel = CrissCross.Reactive.WinUI.UI.Controls.StatusBarPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using LayoutInformation = Microsoft.UI.Xaml.Controls.Primitives.LayoutInformation;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using StatusBarPanel = CrissCross.WinUI.UI.Controls.StatusBarPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>StatusBarPanel</c>.</summary>
public sealed class StatusBarPanelPropertyTests
{
    /// <summary>More room than the items need.</summary>
    private const float Room = 1000F;

    /// <summary>The panel asks for the width of all items and the height of the tallest, and lays them side by side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureOverrideAndArrangeOverride_PlaceTheItemsSideBySide() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[1, 40], Gen.Int[1, 40], Drawn.Of).Array[0, 5],
            static (_, sizes) =>
            {
                var panel = new StatusBarPanel();
                var width = 0D;
                var height = 0D;
                foreach (var (itemWidth, itemHeight) in sizes)
                {
                    panel.Children.Add(new NativeBorder { Width = itemWidth, Height = itemHeight });
                    width += itemWidth;
                    height = Math.Max(height, itemHeight);
                }

                panel.Measure(new(Room, Room));
                var desired = panel.DesiredSize;
                panel.Arrange(new(0D, 0D, Room, Room));
                var end = 0D;
                foreach (var child in panel.Children)
                {
                    var slot = LayoutInformation.GetLayoutSlot((Microsoft.UI.Xaml.FrameworkElement)child);
                    if (slot.X < end - 1D)
                    {
                        return false;
                    }

                    end = slot.X + slot.Width;
                }

                return DoubleComparison.AreClose(desired.Width, width) && DoubleComparison.AreClose(desired.Height, height) && end <= Room + 1D;
            })).IsTrue();
}
