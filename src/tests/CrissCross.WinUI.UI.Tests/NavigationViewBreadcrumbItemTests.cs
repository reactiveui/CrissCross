// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the label that <see cref="NavigationViewBreadcrumbItem"/> shows.</summary>
public sealed class NavigationViewBreadcrumbItemTests
{
    /// <summary>The label is the text of the item content, and empty without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToString_IsTheTextOfTheContent()
    {
        var named = new NavigationViewItem { Content = "Home" };

        await Assert.That(new NavigationViewBreadcrumbItem(named).ToString()).IsEqualTo("Home");
        await Assert.That(new NavigationViewBreadcrumbItem(named).PageId).IsEqualTo(named.Id);
        await Assert.That(new NavigationViewBreadcrumbItem(new NavigationViewItem()).ToString()).IsEqualTo(string.Empty);
        await Assert.That(new NavigationViewBreadcrumbItem(new NavigationViewItem { Content = new Unnamed(null) }).ToString()).IsEqualTo(string.Empty);
    }

    /// <summary>Content that has no text.</summary>
    /// <param name="text">The text of the content.</param>
    private sealed class Unnamed(string? text)
    {
        /// <inheritdoc/>
        public override string ToString() => text!;
    }
}
