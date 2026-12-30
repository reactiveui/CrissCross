// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Flyout = CrissCross.Reactive.WinUI.UI.Controls.Flyout;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Flyout = CrissCross.WinUI.UI.Controls.Flyout;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using CrissCross.Reactive.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using CrissCross.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Flyout</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class FlyoutPropertyTests
#else
public sealed partial class FlyoutPropertyTests
#endif
{
    /// <summary>Verifies IsOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Flyout(),
            Flyout.IsOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsOpen = value,
            static owner => owner.IsOpen)).IsTrue();

    /// <summary>Verifies Placement keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Placement_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Flyout(),
            Flyout.PlacementProperty,
            Gen.Enum<PlacementMode>(),
            static (owner, value) => owner.Placement = value,
            static owner => owner.Placement)).IsTrue();
}
