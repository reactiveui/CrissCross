// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>GridViewColumn</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class GridViewColumnPropertyTests
#else
public sealed partial class GridViewColumnPropertyTests
#endif
{
    /// <summary>Verifies MinWidth keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinWidth_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GridViewColumn(),
            GridViewColumn.MinWidthProperty,
            UiValues.Number,
            static (owner, value) => owner.MinWidth = value,
            static owner => owner.MinWidth)).IsTrue();

    /// <summary>Verifies MaxWidth keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxWidth_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GridViewColumn(),
            GridViewColumn.MaxWidthProperty,
            UiValues.Number,
            static (owner, value) => owner.MaxWidth = value,
            static owner => owner.MaxWidth)).IsTrue();
}
