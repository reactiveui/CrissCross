// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Page = CrissCross.Reactive.WinUI.UI.Controls.Page;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Page = CrissCross.WinUI.UI.Controls.Page;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>VirtualizingGridView</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class VirtualizingGridViewPropertyTests
#else
public sealed partial class VirtualizingGridViewPropertyTests
#endif
{
    /// <summary>Verifies Orientation keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Orientation_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingGridView(),
            VirtualizingGridView.OrientationProperty,
            Gen.Enum<Orientation>(),
            static (owner, value) => owner.Orientation = value,
            static owner => owner.Orientation)).IsTrue();

    /// <summary>Verifies SpacingMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpacingMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingGridView(),
            VirtualizingGridView.SpacingModeProperty,
            Gen.Enum<SpacingMode>(),
            static (owner, value) => owner.SpacingMode = value,
            static owner => owner.SpacingMode)).IsTrue();

    /// <summary>Verifies StretchItems keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StretchItems_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingGridView(),
            VirtualizingGridView.StretchItemsProperty,
            UiValues.Flag,
            static (owner, value) => owner.StretchItems = value,
            static owner => owner.StretchItems)).IsTrue();
}
