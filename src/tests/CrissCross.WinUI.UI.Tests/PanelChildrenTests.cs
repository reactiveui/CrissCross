// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Border = Microsoft.UI.Xaml.Controls.Border;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>PanelChildren</c> reads the children of a panel.</summary>
public sealed class PanelChildrenTests
{
    /// <summary>The children are read in order, into the kept array when it has the right length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_FillsTheKeptArrayInOrder()
    {
        var panel = Filled();
        var kept = new UIElement[panel.Children.Count];

        var read = PanelChildren.Read(panel.Children, kept);

        await Assert.That(ReferenceEquals(read, kept)).IsTrue();
        await Assert.That(ReferenceEquals(read[0], panel.Children[0]) && ReferenceEquals(read[1], panel.Children[1])).IsTrue();
    }

    /// <summary>A panel with no children gives an empty array.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_WithoutChildren_IsEmpty() =>
        await Assert.That(PanelChildren.Read(new StackPanel().Children, new UIElement[1]).Length).IsEqualTo(0);

    /// <summary>The children of the measure pass serve until there are more or fewer of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Current_ReadsAgainOnlyWhenTheCountChanges()
    {
        var panel = Filled();
        var measured = PanelChildren.Read(panel.Children, []);
        var same = PanelChildren.Current(panel.Children, measured);
        panel.Children.Add(new Border());

        var grown = PanelChildren.Current(panel.Children, measured);

        await Assert.That(ReferenceEquals(same, measured)).IsTrue();
        await Assert.That(grown.Length).IsEqualTo(measured.Length + 1);
    }

    /// <summary>Makes a panel with two children.</summary>
    /// <returns>The panel.</returns>
    private static StackPanel Filled()
    {
        var panel = new StackPanel();
        panel.Children.Add(new Border());
        panel.Children.Add(new TextBlock());
        return panel;
    }
}
