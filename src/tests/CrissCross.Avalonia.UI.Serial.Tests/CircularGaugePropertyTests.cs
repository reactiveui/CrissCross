// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="CircularGauge"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>Value</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Value_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Value = value;
                return EqualityComparer<double>.Default.Equals(
                    target.Value,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.ValueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.ValueProperty.Name).IsEqualTo(nameof(CircularGauge.Value));
    }

    /// <summary>Checks <c>MinValue</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MinValue_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MinValue = value;
                return EqualityComparer<double>.Default.Equals(
                    target.MinValue,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.MinValueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.MinValueProperty.Name).IsEqualTo(nameof(CircularGauge.MinValue));
    }

    /// <summary>Checks <c>MaxValue</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MaxValue_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MaxValue = value;
                return EqualityComparer<double>.Default.Equals(
                    target.MaxValue,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.MaxValueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.MaxValueProperty.Name).IsEqualTo(nameof(CircularGauge.MaxValue));
    }

    /// <summary>Checks <c>Radius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Radius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Radius = value;
                return EqualityComparer<double>.Default.Equals(
                    target.Radius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.RadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.RadiusProperty.Name).IsEqualTo(nameof(CircularGauge.Radius));
    }

    /// <summary>Checks <c>ScaleStartAngle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ScaleStartAngle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ScaleStartAngle = value;
                return EqualityComparer<double>.Default.Equals(
                    target.ScaleStartAngle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.ScaleStartAngleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.ScaleStartAngleProperty.Name).IsEqualTo(nameof(CircularGauge.ScaleStartAngle));
    }

    /// <summary>Checks <c>ScaleSweepAngle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ScaleSweepAngle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ScaleSweepAngle = value;
                return EqualityComparer<double>.Default.Equals(
                    target.ScaleSweepAngle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.ScaleSweepAngleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.ScaleSweepAngleProperty.Name).IsEqualTo(nameof(CircularGauge.ScaleSweepAngle));
    }

    /// <summary>Checks <c>MajorDivisionsCount</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MajorDivisionsCount_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MajorDivisionsCount = value;
                return EqualityComparer<int>.Default.Equals(
                    target.MajorDivisionsCount,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.MajorDivisionsCountProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.MajorDivisionsCountProperty.Name).IsEqualTo(nameof(CircularGauge.MajorDivisionsCount));
    }

    /// <summary>Checks <c>MinorDivisionsCount</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MinorDivisionsCount_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MinorDivisionsCount = value;
                return EqualityComparer<int>.Default.Equals(
                    target.MinorDivisionsCount,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.MinorDivisionsCountProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.MinorDivisionsCountProperty.Name).IsEqualTo(nameof(CircularGauge.MinorDivisionsCount));
    }

    /// <summary>Checks <c>PointerLength</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PointerLength_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PointerLength = value;
                return EqualityComparer<double>.Default.Equals(
                    target.PointerLength,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.PointerLengthProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.PointerLengthProperty.Name).IsEqualTo(nameof(CircularGauge.PointerLength));
    }

    /// <summary>Checks <c>PointerCapRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PointerCapRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PointerCapRadius = value;
                return EqualityComparer<double>.Default.Equals(
                    target.PointerCapRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.PointerCapRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.PointerCapRadiusProperty.Name).IsEqualTo(nameof(CircularGauge.PointerCapRadius));
    }

    /// <summary>Checks <c>PointerColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PointerColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PointerColor = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.PointerColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.PointerColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.PointerColorProperty.Name).IsEqualTo(nameof(CircularGauge.PointerColor));
    }

    /// <summary>Checks <c>ScaleColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ScaleColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ScaleColor = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.ScaleColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.ScaleColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.ScaleColorProperty.Name).IsEqualTo(nameof(CircularGauge.ScaleColor));
    }

    /// <summary>Checks <c>OptimalRangeColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task OptimalRangeColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.OptimalRangeColor = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.OptimalRangeColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.OptimalRangeColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.OptimalRangeColorProperty.Name).IsEqualTo(nameof(CircularGauge.OptimalRangeColor));
    }

    /// <summary>Checks <c>BelowOptimalRangeColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task BelowOptimalRangeColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BelowOptimalRangeColor = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.BelowOptimalRangeColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.BelowOptimalRangeColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.BelowOptimalRangeColorProperty.Name).IsEqualTo(nameof(CircularGauge.BelowOptimalRangeColor));
    }

    /// <summary>Checks <c>AboveOptimalRangeColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task AboveOptimalRangeColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AboveOptimalRangeColor = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.AboveOptimalRangeColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.AboveOptimalRangeColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.AboveOptimalRangeColorProperty.Name).IsEqualTo(nameof(CircularGauge.AboveOptimalRangeColor));
    }

    /// <summary>Checks <c>OptimalRangeStartValue</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task OptimalRangeStartValue_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.OptimalRangeStartValue = value;
                return EqualityComparer<double>.Default.Equals(
                    target.OptimalRangeStartValue,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.OptimalRangeStartValueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.OptimalRangeStartValueProperty.Name).IsEqualTo(nameof(CircularGauge.OptimalRangeStartValue));
    }

    /// <summary>Checks <c>OptimalRangeEndValue</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task OptimalRangeEndValue_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.OptimalRangeEndValue = value;
                return EqualityComparer<double>.Default.Equals(
                    target.OptimalRangeEndValue,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.OptimalRangeEndValueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.OptimalRangeEndValueProperty.Name).IsEqualTo(nameof(CircularGauge.OptimalRangeEndValue));
    }

    /// <summary>Checks <c>DialText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task DialText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DialText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.DialText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.DialTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.DialTextProperty.Name).IsEqualTo(nameof(CircularGauge.DialText));
    }

    /// <summary>Checks <c>Unit</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Unit_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Unit = value;
                return EqualityComparer<string>.Default.Equals(
                    target.Unit,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.UnitProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.UnitProperty.Name).IsEqualTo(nameof(CircularGauge.Unit));
    }

    /// <summary>Checks <c>ShowValue</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ShowValue_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ShowValue = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ShowValue,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.ShowValueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.ShowValueProperty.Name).IsEqualTo(nameof(CircularGauge.ShowValue));
    }

    /// <summary>Checks <c>Decimals</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Decimals_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Decimals = value;
                return EqualityComparer<int>.Default.Equals(
                    target.Decimals,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.DecimalsProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.DecimalsProperty.Name).IsEqualTo(nameof(CircularGauge.Decimals));
    }

    /// <summary>Checks <c>PointerAngle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PointerAngle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PointerAngle = value;
                return EqualityComparer<double>.Default.Equals(
                    target.PointerAngle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.PointerAngleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.PointerAngleProperty.Name).IsEqualTo(nameof(CircularGauge.PointerAngle));
    }

    /// <summary>Checks <c>ScaleRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ScaleRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ScaleRadius = value;
                return EqualityComparer<double>.Default.Equals(
                    target.ScaleRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.ScaleRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.ScaleRadiusProperty.Name).IsEqualTo(nameof(CircularGauge.ScaleRadius));
    }

    /// <summary>Checks <c>ScaleLabelRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ScaleLabelRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CircularGauge()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ScaleLabelRadius = value;
                return EqualityComparer<double>.Default.Equals(
                    target.ScaleLabelRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CircularGauge.ScaleLabelRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CircularGauge.ScaleLabelRadiusProperty.Name).IsEqualTo(nameof(CircularGauge.ScaleLabelRadius));
    }
}
