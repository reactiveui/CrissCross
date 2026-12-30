// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationViewItemHeader = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItemHeader;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using NavigationViewItemHeader = CrissCross.WinUI.UI.Controls.NavigationViewItemHeader;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationViewItemHeader</c>.</summary>
public sealed class NavigationViewItemHeaderPropertyTests
{
    /// <summary>Verifies Text keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItemHeader(),
            NavigationViewItemHeader.TextProperty,
            UiValues.Text,
            static (owner, value) => owner.Text = value,
            static owner => owner.Text)).IsTrue();

    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItemHeader(),
            NavigationViewItemHeader.IconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();
}
