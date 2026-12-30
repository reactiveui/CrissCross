// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using AppBar = CrissCross.Reactive.WinUI.UI.AppBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using AppBar = CrissCross.WinUI.UI.AppBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>AppBar</c>.</summary>
public sealed class AppBarPropertyTests
{
    /// <summary>Verifies AppBarEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBar(),
            AppBar.AppBarEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.AppBarEnabled = value,
            static owner => owner.AppBarEnabled)).IsTrue();

    /// <summary>Verifies AppBarLeft keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarLeft_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBar(),
            AppBar.AppBarLeftProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.AppBarLeft = value,
            static owner => owner.AppBarLeft)).IsTrue();

    /// <summary>Verifies AppBarRight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarRight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AppBar(),
            AppBar.AppBarRightProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.AppBarRight = value,
            static owner => owner.AppBarRight)).IsTrue();
}
