// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using TreeViewItem = CrissCross.Reactive.WinUI.UI.Controls.TreeViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using TreeViewItem = CrissCross.WinUI.UI.Controls.TreeViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>TreeViewItem</c>.</summary>
public sealed partial class TreeViewItemPropertyTests
{
    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TreeViewItem(),
            TreeViewItem.IconProperty,
            Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();
}
