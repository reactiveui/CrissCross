// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = CrissCross.WinUI.UI.Controls.Border;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>RaisedBorder</c>.</summary>
public sealed class RaisedBorderPropertyTests
{
    /// <summary>Verifies CornerRadius1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RaisedBorder(),
            RaisedBorder.CornerRadius1Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius1 = value,
            static owner => owner.CornerRadius1)).IsTrue();

    /// <summary>Verifies CornerRadius2 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius2_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RaisedBorder(),
            RaisedBorder.CornerRadius2Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius2 = value,
            static owner => owner.CornerRadius2)).IsTrue();

    /// <summary>Verifies GlareBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RaisedBorder(),
            RaisedBorder.GlareBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.GlareBrush = value,
            static owner => owner.GlareBrush)).IsTrue();

    /// <summary>Verifies GlareOpacityMask keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareOpacityMask_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RaisedBorder(),
            RaisedBorder.GlareOpacityMaskProperty,
            UiValues.Paint,
            static (owner, value) => owner.GlareOpacityMask = value,
            static owner => owner.GlareOpacityMask)).IsTrue();

    /// <summary>Verifies MinorBorderBrush1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderBrush1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RaisedBorder(),
            RaisedBorder.MinorBorderBrush1Property,
            UiValues.Paint,
            static (owner, value) => owner.MinorBorderBrush1 = value,
            static owner => owner.MinorBorderBrush1)).IsTrue();

    /// <summary>Verifies MinorBorderThickness1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderThickness1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RaisedBorder(),
            RaisedBorder.MinorBorderThickness1Property,
            UiValues.Margin,
            static (owner, value) => owner.MinorBorderThickness1 = value,
            static owner => owner.MinorBorderThickness1)).IsTrue();
}
