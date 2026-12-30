// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using TextBlock = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using TextBlock = CrissCross.WinUI.UI.Controls.TextBlock;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>Where the optimal range ends on a new gauge; a later start is pulled back to it.</summary>
    private const double DefaultRangeEnd = 0.9D;

    /// <summary>Verifies AboveOptimalRangeColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AboveOptimalRangeColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.AboveOptimalRangeColorProperty,
            UiValues.Paint,
            static (owner, value) => owner.AboveOptimalRangeColor = value,
            static owner => owner.AboveOptimalRangeColor)).IsTrue();

    /// <summary>Verifies BelowOptimalRangeColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BelowOptimalRangeColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.BelowOptimalRangeColorProperty,
            UiValues.Paint,
            static (owner, value) => owner.BelowOptimalRangeColor = value,
            static owner => owner.BelowOptimalRangeColor)).IsTrue();

    /// <summary>Verifies Decimals keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Decimals_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DecimalsProperty,
            UiValues.Count,
            static (owner, value) => owner.Decimals = value,
            static owner => owner.Decimals)).IsTrue();

    /// <summary>Verifies DetectionTimeOut keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DetectionTimeOut_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DetectionTimeOutProperty,
            UiValues.Count,
            static (owner, value) => owner.DetectionTimeOut = value,
            static owner => owner.DetectionTimeOut)).IsTrue();

    /// <summary>Verifies DetectValueOrError keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DetectValueOrError_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DetectValueOrErrorProperty,
            UiValues.Flag,
            static (owner, value) => owner.DetectValueOrError = value,
            static owner => owner.DetectValueOrError)).IsTrue();

    /// <summary>Verifies DialText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DialTextProperty,
            UiValues.Text,
            static (owner, value) => owner.DialText = value,
            static owner => owner.DialText)).IsTrue();

    /// <summary>Verifies DialTextFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialTextFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DialTextFontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.DialTextFontSize = value,
            static owner => owner.DialTextFontSize)).IsTrue();

    /// <summary>Verifies ValueTextFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueTextFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ValueTextFontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.ValueTextFontSize = value,
            static owner => owner.ValueTextFontSize)).IsTrue();

    /// <summary>Verifies DialTextOffset keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialTextOffset_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DialTextOffsetProperty,
            UiValues.Number,
            static (owner, value) => owner.DialTextOffset = value,
            static owner => owner.DialTextOffset)).IsTrue();

    /// <summary>Verifies DisplayAlignment keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayAlignment_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DisplayAlignmentProperty,
            Gen.Enum<TextAlignment>(),
            static (owner, value) => owner.DisplayAlignment = value,
            static owner => owner.DisplayAlignment)).IsTrue();

    /// <summary>Verifies DisplayValue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayValue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DisplayValueProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.DisplayValue = value,
            static owner => owner.DisplayValue)).IsTrue();

    /// <summary>Verifies Error keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Error_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ErrorProperty,
            UiValues.Flag,
            static (owner, value) => owner.Error = value,
            static owner => owner.Error)).IsTrue();

    /// <summary>Verifies ImageOffset keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageOffset_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ImageOffsetProperty,
            UiValues.Number,
            static (owner, value) => owner.ImageOffset = value,
            static owner => owner.ImageOffset)).IsTrue();

    /// <summary>Verifies ImageSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ImageSizeProperty,
            ObjectValues.Sizes,
            static (owner, value) => owner.ImageSize = value,
            static owner => owner.ImageSize)).IsTrue();

    /// <summary>Verifies MajorDivisionsCount keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MajorDivisionsCount_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.MajorDivisionsCountProperty,
            UiValues.Number,
            static (owner, value) => owner.MajorDivisionsCount = value,
            static owner => owner.MajorDivisionsCount)).IsTrue();

    /// <summary>Verifies MajorTickSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MajorTickSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.MajorTickSizeProperty,
            ObjectValues.Sizes,
            static (owner, value) => owner.MajorTickSize = value,
            static owner => owner.MajorTickSize)).IsTrue();

    /// <summary>Verifies MaxValue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxValue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.MaxValueProperty,
            UiValues.Number,
            static (owner, value) => owner.MaxValue = value,
            static owner => owner.MaxValue)).IsTrue();

    /// <summary>Verifies MinorDivisionsCount keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorDivisionsCount_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.MinorDivisionsCountProperty,
            UiValues.Number,
            static (owner, value) => owner.MinorDivisionsCount = value,
            static owner => owner.MinorDivisionsCount)).IsTrue();

    /// <summary>Verifies MinorTickSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorTickSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.MinorTickSizeProperty,
            ObjectValues.Sizes,
            static (owner, value) => owner.MinorTickSize = value,
            static owner => owner.MinorTickSize)).IsTrue();

    /// <summary>Verifies MinValue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinValue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.MinValueProperty,
            UiValues.Number,
            static (owner, value) => owner.MinValue = value,
            static owner => owner.MinValue)).IsTrue();

    /// <summary>Verifies OptimalRangeColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptimalRangeColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.OptimalRangeColorProperty,
            UiValues.Paint,
            static (owner, value) => owner.OptimalRangeColor = value,
            static owner => owner.OptimalRangeColor)).IsTrue();

    /// <summary>Verifies OptimalRangeEndValue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptimalRangeEndValue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.OptimalRangeEndValueProperty,
            UiValues.Number,
            static (owner, value) => owner.OptimalRangeEndValue = value,
            static owner => owner.OptimalRangeEndValue)).IsTrue();

    /// <summary>Verifies OptimalRangeStartValue keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptimalRangeStartValue_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.OptimalRangeStartValueProperty,
            Gen.Double[0, 1].Select(static fraction => fraction * DefaultRangeEnd),
            static (owner, value) => owner.OptimalRangeStartValue = value,
            static owner => owner.OptimalRangeStartValue)).IsTrue();

    /// <summary>Verifies PointerCapRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerCapRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.PointerCapRadiusProperty,
            UiValues.Number,
            static (owner, value) => owner.PointerCapRadius = value,
            static owner => owner.PointerCapRadius)).IsTrue();

    /// <summary>Verifies PointerLength keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerLength_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.PointerLengthProperty,
            UiValues.Number,
            static (owner, value) => owner.PointerLength = value,
            static owner => owner.PointerLength)).IsTrue();

    /// <summary>Verifies PointerThickness keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerThickness_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.PointerThicknessProperty,
            UiValues.Number,
            static (owner, value) => owner.PointerThickness = value,
            static owner => owner.PointerThickness)).IsTrue();

    /// <summary>Verifies Radius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Radius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.RadiusProperty,
            UiValues.Number,
            static (owner, value) => owner.Radius = value,
            static owner => owner.Radius)).IsTrue();

    /// <summary>Verifies RangeIndicatorLightOffset keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeIndicatorLightOffset_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.RangeIndicatorLightOffsetProperty,
            UiValues.Number,
            static (owner, value) => owner.RangeIndicatorLightOffset = value,
            static owner => owner.RangeIndicatorLightOffset)).IsTrue();

    /// <summary>Verifies RangeIndicatorLightRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeIndicatorLightRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.RangeIndicatorLightRadiusProperty,
            UiValues.Number,
            static (owner, value) => owner.RangeIndicatorLightRadius = value,
            static owner => owner.RangeIndicatorLightRadius)).IsTrue();

    /// <summary>Verifies RangeIndicatorLightVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeIndicatorLightVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.RangeIndicatorLightVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.RangeIndicatorLightVisible = value,
            static owner => owner.RangeIndicatorLightVisible)).IsTrue();

    /// <summary>Verifies RangeIndicatorRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeIndicatorRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.RangeIndicatorRadiusProperty,
            UiValues.Number,
            static (owner, value) => owner.RangeIndicatorRadius = value,
            static owner => owner.RangeIndicatorRadius)).IsTrue();

    /// <summary>Verifies RangeIndicatorThickness keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeIndicatorThickness_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.RangeIndicatorThicknessProperty,
            UiValues.Number,
            static (owner, value) => owner.RangeIndicatorThickness = value,
            static owner => owner.RangeIndicatorThickness)).IsTrue();

    /// <summary>Verifies ResetPointerOnStartUp keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResetPointerOnStartUp_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ResetPointerOnStartUpProperty,
            UiValues.Flag,
            static (owner, value) => owner.ResetPointerOnStartUp = value,
            static owner => owner.ResetPointerOnStartUp)).IsTrue();

    /// <summary>Verifies ScaleLabelFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleLabelFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleLabelFontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.ScaleLabelFontSize = value,
            static owner => owner.ScaleLabelFontSize)).IsTrue();

    /// <summary>Verifies ScaleLabelRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleLabelRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleLabelRadiusProperty,
            UiValues.Number,
            static (owner, value) => owner.ScaleLabelRadius = value,
            static owner => owner.ScaleLabelRadius)).IsTrue();

    /// <summary>Verifies ScaleLabelSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleLabelSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleLabelSizeProperty,
            ObjectValues.Sizes,
            static (owner, value) => owner.ScaleLabelSize = value,
            static owner => owner.ScaleLabelSize)).IsTrue();

    /// <summary>Verifies ScaleRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleRadiusProperty,
            UiValues.Number,
            static (owner, value) => owner.ScaleRadius = value,
            static owner => owner.ScaleRadius)).IsTrue();

    /// <summary>Verifies ScaleStartAngle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleStartAngle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleStartAngleProperty,
            UiValues.Number,
            static (owner, value) => owner.ScaleStartAngle = value,
            static owner => owner.ScaleStartAngle)).IsTrue();

    /// <summary>Verifies ScaleSweepAngle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleSweepAngle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleSweepAngleProperty,
            UiValues.Number,
            static (owner, value) => owner.ScaleSweepAngle = value,
            static owner => owner.ScaleSweepAngle)).IsTrue();

    /// <summary>Verifies ScaleValuePrecision keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleValuePrecision_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleValuePrecisionProperty,
            UiValues.Count,
            static (owner, value) => owner.ScaleValuePrecision = value,
            static owner => owner.ScaleValuePrecision)).IsTrue();

    /// <summary>Verifies ShowError keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowError_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ShowErrorProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.ShowError = value,
            static owner => owner.ShowError)).IsTrue();

    /// <summary>Verifies Unit keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unit_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.UnitProperty,
            UiValues.Text,
            static (owner, value) => owner.Unit = value,
            static owner => owner.Unit)).IsTrue();

    /// <summary>Verifies Value keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ValueProperty,
            UiValues.Number,
            static (owner, value) => owner.Value = value,
            static owner => owner.Value)).IsTrue();
}
