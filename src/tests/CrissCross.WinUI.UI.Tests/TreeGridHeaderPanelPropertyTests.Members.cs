// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using LayoutInformation = Microsoft.UI.Xaml.Controls.Primitives.LayoutInformation;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using TreeGridHeaderPanel = CrissCross.Reactive.WinUI.UI.Controls.TreeGridHeaderPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using LayoutInformation = Microsoft.UI.Xaml.Controls.Primitives.LayoutInformation;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using TreeGridHeaderPanel = CrissCross.WinUI.UI.Controls.TreeGridHeaderPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TreeGridHeaderPanel</c>.</summary>
public sealed class TreeGridHeaderPanelPropertyTests
{
    /// <summary>More room than the columns need.</summary>
    private const float Room = 1000F;

    /// <summary>Columns without a group keep their widths and follow each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureOverrideAndArrangeOverride_PlaceTheColumnsSideBySide() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[1, 40], Gen.Int[1, 40], Drawn.Of).Array[0, 5],
            static (_, sizes) =>
            {
                var panel = new TreeGridHeaderPanel();
                var width = 0D;
                foreach (var (itemWidth, itemHeight) in sizes)
                {
                    panel.Children.Add(new NativeBorder { Width = itemWidth, Height = itemHeight });
                    width += itemWidth;
                }

                panel.Measure(new(Room, Room));
                var desired = panel.DesiredSize;
                panel.Arrange(new(0D, 0D, Room, Room));
                var left = 0D;
                foreach (var child in panel.Children)
                {
                    var slot = LayoutInformation.GetLayoutSlot((Microsoft.UI.Xaml.FrameworkElement)child);
                    if (!DoubleComparison.AreClose(slot.X, left))
                    {
                        return false;
                    }

                    left += slot.Width;
                }

                return DoubleComparison.AreClose(desired.Width, width);
            })).IsTrue();
}
