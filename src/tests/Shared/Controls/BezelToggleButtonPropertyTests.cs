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

/// <summary>Checks the members of <c>BezelToggleButton</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class BezelToggleButtonPropertyTests
#else
public sealed partial class BezelToggleButtonPropertyTests
#endif
{
    /// <summary>Verifies GlareOpacityMask keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareOpacityMask_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelToggleButton(),
            BezelToggleButton.GlareOpacityMaskProperty,
            UiValues.Paint,
            static (owner, value) => owner.GlareOpacityMask = value,
            static owner => owner.GlareOpacityMask)).IsTrue();

    /// <summary>Verifies MinorBackground1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBackground1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelToggleButton(),
            BezelToggleButton.MinorBackground1Property,
            UiValues.Paint,
            static (owner, value) => owner.MinorBackground1 = value,
            static owner => owner.MinorBackground1)).IsTrue();

    /// <summary>Verifies PressedBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelToggleButton(),
            BezelToggleButton.PressedBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedBrush = value,
            static owner => owner.PressedBrush)).IsTrue();
}
