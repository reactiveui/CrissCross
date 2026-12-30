// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using NumberBoxSpinButtonPlacementMode = CrissCross.Reactive.WinUI.UI.Controls.NumberBoxSpinButtonPlacementMode;
using NumberBoxValidationMode = CrissCross.Reactive.WinUI.UI.Controls.NumberBoxValidationMode;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using NumberBoxSpinButtonPlacementMode = CrissCross.WinUI.UI.Controls.NumberBoxSpinButtonPlacementMode;
using NumberBoxValidationMode = CrissCross.WinUI.UI.Controls.NumberBoxValidationMode;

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

/// <summary>Checks the members of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>Verifies Value keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.ValueProperty,
            UiValues.Number.Nullable(),
            static (owner, value) => owner.Value = value,
            static owner => owner.Value)).IsTrue();

    /// <summary>Verifies MaxDecimalPlaces keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxDecimalPlaces_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.MaxDecimalPlacesProperty,
            UiValues.Count,
            static (owner, value) => owner.MaxDecimalPlaces = value,
            static owner => owner.MaxDecimalPlaces)).IsTrue();

    /// <summary>Verifies SmallChange keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChange_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.SmallChangeProperty,
            UiValues.Number,
            static (owner, value) => owner.SmallChange = value,
            static owner => owner.SmallChange)).IsTrue();

    /// <summary>Verifies LargeChange keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargeChange_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.LargeChangeProperty,
            UiValues.Number,
            static (owner, value) => owner.LargeChange = value,
            static owner => owner.LargeChange)).IsTrue();

    /// <summary>Verifies Maximum keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Maximum_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.MaximumProperty,
            UiValues.Number,
            static (owner, value) => owner.Maximum = value,
            static owner => owner.Maximum)).IsTrue();

    /// <summary>Verifies Minimum keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Minimum_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.MinimumProperty,
            UiValues.Number,
            static (owner, value) => owner.Minimum = value,
            static owner => owner.Minimum)).IsTrue();

    /// <summary>Verifies AcceptsExpression keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcceptsExpression_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.AcceptsExpressionProperty,
            UiValues.Flag,
            static (owner, value) => owner.AcceptsExpression = value,
            static owner => owner.AcceptsExpression)).IsTrue();

    /// <summary>Verifies NumberFormatter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NumberFormatter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.NumberFormatterProperty,
            ObjectValues.Formatters,
            static (owner, value) => owner.NumberFormatter = value,
            static owner => owner.NumberFormatter)).IsTrue();

    /// <summary>Verifies SpinButtonPlacementMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpinButtonPlacementMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.SpinButtonPlacementModeProperty,
            Gen.Enum<NumberBoxSpinButtonPlacementMode>(),
            static (owner, value) => owner.SpinButtonPlacementMode = value,
            static owner => owner.SpinButtonPlacementMode)).IsTrue();

    /// <summary>Verifies ValidationMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValidationMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NumberBox(),
            NumberBox.ValidationModeProperty,
            Gen.Enum<NumberBoxValidationMode>(),
            static (owner, value) => owner.ValidationMode = value,
            static owner => owner.ValidationMode)).IsTrue();
}
