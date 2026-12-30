// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI;
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI;
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>ModernWindowChrome</c>.</summary>
public sealed partial class ModernWindowChromePropertyTests
{
    /// <summary>Verifies AppBarIsSticky reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarIsSticky_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ModernWindowChrome(),
            ModernWindowChrome.AppBarIsStickyProperty,
            static owner => owner.AppBarIsSticky)).IsTrue();

    /// <summary>Verifies NavigationFrame keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFrame_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindowChrome(),
            ModernWindowChrome.NavigationFrameProperty,
            Gen.Const(static () => new ViewModelRoutedViewHost()).Null(),
            static (owner, value) => owner.NavigationFrame = value,
            static owner => owner.NavigationFrame)).IsTrue();
}
