// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.FluentNavigationWindowChrome;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.FluentNavigationWindowChrome;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>FluentNavigationWindowChrome</c>.</summary>
public sealed partial class FluentNavigationWindowChromePropertyTests
{
    /// <summary>Verifies Title keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.TitleProperty,
            Gen.String,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();
}
