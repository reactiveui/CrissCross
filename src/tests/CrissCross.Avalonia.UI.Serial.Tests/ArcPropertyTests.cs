// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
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

/// <summary>Properties of <see cref="Arc"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ArcPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>The largest side of a test arc.</summary>
    private const double Side = 500;

    /// <summary>Checks <c>StartAngle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAngle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Arc()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.StartAngle = value;
                return EqualityComparer<double>.Default.Equals(
                    target.StartAngle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Arc.StartAngleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Arc.StartAngleProperty.Name).IsEqualTo(nameof(Arc.StartAngle));
    }

    /// <summary>Checks <c>EndAngle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndAngle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Arc()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.EndAngle = value;
                return EqualityComparer<double>.Default.Equals(
                    target.EndAngle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Arc.EndAngleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Arc.EndAngleProperty.Name).IsEqualTo(nameof(Arc.EndAngle));
    }

    /// <summary>Checks <c>SweepDirection</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SweepDirection_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Arc()),
            Gen.OneOf(Enum.GetValues<SweepDirection>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SweepDirection = value;
                return EqualityComparer<SweepDirection>.Default.Equals(
                    target.SweepDirection,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Arc.SweepDirectionProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Arc.SweepDirectionProperty.Name).IsEqualTo(nameof(Arc.SweepDirection));
    }

    /// <summary>Checks a point of an arc is where trigonometry puts it, clockwise from the top or mirrored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArcPoint_LiesOnTheEllipse()
    {
        const double turns = 720;
        const double tolerance = 1e-6;
        const double half = 0.5;
        const double degreesInHalfCircle = 180;
        Gen.Select(Gen.Double[-turns, turns], Gen.Bool, Gen.Double[1, Side], Gen.Double[1, Side], Gen.Double[0, 1], Drawn.Of).Sample(
            static (angle, clockwise, width, height, stroke) =>
            {
                var direction = clockwise ? SweepDirection.Clockwise : SweepDirection.CounterClockwise;
                var point = Arc.PointAtAngle(angle, direction, new(width, height), stroke);
                var across = (width - stroke) * half;
                var down = (height - stroke) * half;
                var radians = angle * Math.PI / degreesInHalfCircle;
                var x = across + (across * Math.Sin(clockwise ? radians : -radians));
                var y = down - (down * Math.Cos(radians));
                return Math.Abs(point.X - x) < tolerance && Math.Abs(point.Y - y) < tolerance;
            },
            threads: 1);

        var arc = new Arc { Width = Side, Height = Side, StartAngle = 0, EndAngle = turns, SweepDirection = SweepDirection.CounterClockwise };
        using var host = new ControlHost(arc);
        await Assert.That(arc.IsLargeArc).IsTrue();
    }
}
