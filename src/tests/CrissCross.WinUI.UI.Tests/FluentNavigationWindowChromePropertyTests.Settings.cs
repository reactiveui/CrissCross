// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>FluentNavigationWindowChrome</c>.</summary>
public sealed partial class FluentNavigationWindowChromePropertyTests
{
    /// <summary>Verifies NavigationFrame keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFrame_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindowChrome(),
            FluentNavigationWindowChrome.NavigationFrameProperty,
            Gen.Const(static () => new ViewModelRoutedViewHost()).Null(),
            static (owner, value) => owner.NavigationFrame = value,
            static owner => owner.NavigationFrame)).IsTrue();
}
