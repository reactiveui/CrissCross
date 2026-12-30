// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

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

/// <summary>Checks the members of <c>NumericPushButton</c>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>Verifies UseCrissCrossThemeManager keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseCrissCrossThemeManager_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.UseCrissCrossThemeManagerProperty,
            UiValues.Flag,
            static (owner, value) => owner.UseCrissCrossThemeManager = value,
            static owner => owner.UseCrissCrossThemeManager)).IsTrue();

    /// <summary>Verifies DecimalPlaces keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DecimalPlaces_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.DecimalPlacesProperty,
            UiValues.Count,
            static (owner, value) => owner.DecimalPlaces = value,
            static owner => owner.DecimalPlaces)).IsTrue();

    /// <summary>Verifies ErrorText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.ErrorTextProperty,
            UiValues.Text,
            static (owner, value) => owner.ErrorText = value,
            static owner => owner.ErrorText)).IsTrue();

    /// <summary>Verifies ErrorVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.ErrorVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.ErrorVisible = value,
            static owner => owner.ErrorVisible)).IsTrue();

    /// <summary>Verifies MaskColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaskColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.MaskColorProperty,
            UiValues.Paint,
            static (owner, value) => owner.MaskColor = value,
            static owner => owner.MaskColor)).IsTrue();

    /// <summary>Verifies Maximum keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Maximum_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.MaximumProperty,
            UiValues.Number.Nullable(),
            static (owner, value) => owner.Maximum = value,
            static owner => owner.Maximum)).IsTrue();

    /// <summary>Verifies Minimum keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Minimum_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.MinimumProperty,
            UiValues.Number.Nullable(),
            static (owner, value) => owner.Minimum = value,
            static owner => owner.Minimum)).IsTrue();

    /// <summary>Verifies ShowKeypad reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowKeypad_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NumericPushButton(),
            NumericPushButton.ShowKeypadProperty,
            static owner => owner.ShowKeypad)).IsTrue();

    /// <summary>Verifies Units keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Units_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.UnitsProperty,
            UiValues.Text,
            static (owner, value) => owner.Units = value,
            static owner => owner.Units)).IsTrue();

    /// <summary>Verifies UnitsOnNewLine keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnitsOnNewLine_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.UnitsOnNewLineProperty,
            UiValues.Flag,
            static (owner, value) => owner.UnitsOnNewLine = value,
            static owner => owner.UnitsOnNewLine)).IsTrue();

    /// <summary>Verifies UseSeperateEditValue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseSeperateEditValue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.UseSeperateEditValueProperty,
            UiValues.Flag,
            static (owner, value) => owner.UseSeperateEditValue = value,
            static owner => owner.UseSeperateEditValue)).IsTrue();

    /// <summary>Verifies UserChanged keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UserChanged_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new NumericPushButton(),
            UiValues.Flag,
            static (owner, value) => owner.UserChanged = value,
            static owner => owner.UserChanged)).IsTrue();

    /// <summary>Verifies Value keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.ValueProperty,
            UiValues.Number,
            static (owner, value) => owner.Value = value,
            static owner => owner.Value)).IsTrue();

    /// <summary>Verifies EditedValue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditedValue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumericPushButton(),
            NumericPushButton.EditedValueProperty,
            UiValues.Number,
            static (owner, value) => owner.EditedValue = value,
            static owner => owner.EditedValue)).IsTrue();
}
