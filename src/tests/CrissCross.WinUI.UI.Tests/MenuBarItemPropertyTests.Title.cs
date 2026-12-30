// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.MenuBarItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.MenuBarItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how the title of <c>MenuBarItem</c> changes its icon state.</summary>
public sealed partial class MenuBarItemPropertyTests
{
    /// <summary>An icon stands beside a title, and alone without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_Changes_ChooseTheIconState()
    {
        var item = new Subject { Icon = new SymbolIcon(Symbol.Accept), Title = "File" };
        var bar = new MenuBar();
        bar.Items.Add(item);
        var titled = string.Empty;
        var bare = string.Empty;
        await TestWindow.Show(bar, () =>
        {
            titled = IconState(item);
            item.Title = string.Empty;
            bare = IconState(item);
        });

        await Assert.That(titled).IsEqualTo("IconAndContent");
        await Assert.That(bare).IsEqualTo("IconOnly");
    }

    /// <summary>Reads the icon state of a shown item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The name of the state, or empty when the template has none.</returns>
    private static string IconState(Subject item)
    {
        var root = (FrameworkElement)VisualTreeHelper.GetChild(item, 0);
        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            if (group.Name == "IconStates")
            {
                return group.CurrentState?.Name ?? string.Empty;
            }
        }

        return string.Empty;
    }
}
