// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using BreadcrumbBarItem = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBarItem;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using BreadcrumbBarItem = CrissCross.WinUI.UI.Controls.BreadcrumbBarItem;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>BreadcrumbBarItem</c>.</summary>
public sealed class BreadcrumbBarItemPropertyTests
{
    /// <summary>Verifies NavigationType reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationType_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new BreadcrumbBarItem(),
            BreadcrumbBarItem.NavigationTypeProperty,
            static owner => owner.NavigationType)).IsTrue();

    /// <summary>Verifies Self is the item that declares it, so templates can bind to the item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Self_IsTheItemItself()
    {
        var item = new BreadcrumbBarItem();
        await Assert.That(ReferenceEquals(item.Self, item)
            && ReferenceEquals(item.GetValue(BreadcrumbBarItem.SelfProperty), item)).IsTrue();
    }

    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BreadcrumbBarItem(),
            BreadcrumbBarItem.IconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies IconMargin keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconMargin_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BreadcrumbBarItem(),
            BreadcrumbBarItem.IconMarginProperty,
            UiValues.Margin,
            static (owner, value) => owner.IconMargin = value,
            static owner => owner.IconMargin)).IsTrue();

    /// <summary>Verifies IsLast keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsLast_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BreadcrumbBarItem(),
            BreadcrumbBarItem.IsLastProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsLast = value,
            static owner => owner.IsLast)).IsTrue();
}
