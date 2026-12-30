// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ColorPicker = CrissCross.Reactive.WinUI.UI.Controls.ColorPicker;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ColorPicker = CrissCross.WinUI.UI.Controls.ColorPicker;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ColorPicker</c>.</summary>
public sealed partial class ColorPickerPropertyTests
{
    /// <summary>Verifies SelectedColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorPicker(),
            ColorPicker.SelectedColorProperty,
            UiValues.AnyColor,
            static (owner, value) => owner.SelectedColor = value,
            static owner => owner.SelectedColor)).IsTrue();

    /// <summary>Verifies ShowAlpha keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlpha_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorPicker(),
            ColorPicker.ShowAlphaProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowAlpha = value,
            static owner => owner.ShowAlpha)).IsTrue();

    /// <summary>Verifies A keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task A_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorPicker(),
            ColorPicker.AProperty,
            UiValues.Number,
            static (owner, value) => owner.A = value,
            static owner => owner.A)).IsTrue();

    /// <summary>Verifies R keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task R_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorPicker(),
            ColorPicker.RProperty,
            UiValues.Number,
            static (owner, value) => owner.R = value,
            static owner => owner.R)).IsTrue();

    /// <summary>Verifies G keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task G_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorPicker(),
            ColorPicker.GProperty,
            UiValues.Number,
            static (owner, value) => owner.G = value,
            static owner => owner.G)).IsTrue();

    /// <summary>Verifies B keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task B_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorPicker(),
            ColorPicker.BProperty,
            UiValues.Number,
            static (owner, value) => owner.B = value,
            static owner => owner.B)).IsTrue();
}
