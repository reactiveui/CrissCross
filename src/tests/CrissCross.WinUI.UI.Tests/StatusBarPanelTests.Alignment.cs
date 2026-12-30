// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Border = Microsoft.UI.Xaml.Controls.Border;

#if REACTIVE_SHIM
using StatusBarPanel = CrissCross.Reactive.WinUI.UI.Controls.StatusBarPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using StatusBarPanel = CrissCross.WinUI.UI.Controls.StatusBarPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which items <see cref="StatusBarPanel"/> puts at the right end.</summary>
public sealed partial class StatusBarPanelTests
{
    /// <summary>The width of the row.</summary>
    private const double Row = 500D;

    /// <summary>The height of the row.</summary>
    private const double Height = 30D;

    /// <summary>The width of each item.</summary>
    private const double Item = 40D;

    /// <summary>An item, or content, with a right alignment stands at the end. Everything else starts from the left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrangeOverride_PutsRightAlignedItemsAndContentAtTheEnd()
    {
        var panel = new StatusBarPanel();
        var text = new ContentControl { Width = Item, Content = "text" };
        var leftContent = new ContentControl { Width = Item, Content = new Border { HorizontalAlignment = HorizontalAlignment.Left } };
        var rightContent = new ContentControl { Width = Item, Content = new Border { HorizontalAlignment = HorizontalAlignment.Right } };
        var rightItem = new Border { Width = Item, HorizontalAlignment = HorizontalAlignment.Right };
        var fill = new Border { Width = Item };
        FrameworkElement[] children = [text, leftContent, rightContent, rightItem, fill];
        foreach (var child in children)
        {
            panel.Children.Add(child);
        }

        panel.Measure(new(Row, Height));
        panel.Arrange(new(0D, 0D, Row, Height));

        await Assert.That(Start(rightItem)).IsGreaterThan(Start(rightContent));
        await Assert.That(Start(rightContent)).IsGreaterThan(Start(fill));
        await Assert.That(Start(text)).IsLessThan(Start(leftContent));
        await Assert.That(Start(leftContent)).IsLessThan(Start(fill));
    }

    /// <summary>Gets where a child of the panel was placed.</summary>
    /// <param name="child">The child.</param>
    /// <returns>The left edge of its slot.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static double Start(FrameworkElement child) =>
        Microsoft.UI.Xaml.Controls.Primitives.LayoutInformation.GetLayoutSlot(child).X;
}
