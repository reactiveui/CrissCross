// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationViewItem</c>.</summary>
public sealed class NavigationViewItemTests
{
    /// <summary>Checks an item without a tag takes one from its content, and a set tag is kept.</summary>
    /// <param name="tag">The tag set on the item.</param>
    /// <param name="expected">The tag after the item is shown.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("", "Settings")]
    [Arguments("options", "options")]
    public async Task ShownItem_HasAPageTag(string tag, string expected)
    {
        var item = new NavigationViewItem { Content = "Settings", TargetPageTag = tag };
        using var host = new ControlHost(item);

        await Assert.That(item.TargetPageTag).IsEqualTo(expected);
    }
}
