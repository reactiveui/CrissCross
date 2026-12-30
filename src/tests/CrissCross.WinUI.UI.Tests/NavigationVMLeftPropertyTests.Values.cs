// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.NavigationVMLeft;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.NavigationVMLeft;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>NavigationVMLeft</c>.</summary>
public sealed partial class NavigationVMLeftPropertyTests
{
    /// <summary>Verifies Filter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.FilterProperty,
            Gen.String.Null(),
            static (owner, value) => owner.Filter = value,
            static owner => owner.Filter)).IsTrue();

    /// <summary>Verifies IsExpanded keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExpanded_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IsExpandedProperty,
            Gen.Bool,
            static (owner, value) => owner.IsExpanded = value,
            static owner => owner.IsExpanded)).IsTrue();
}
