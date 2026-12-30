// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Ellipse = System.Windows.Shapes.Ellipse;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Ellipse = System.Windows.Shapes.Ellipse;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the optimal range of <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The four values that place the optimal range.</summary>
    private const int PlacingValues = 4;

    /// <summary>The number of orders the four values can be set in.</summary>
    private const int Orders = 24;

    /// <summary>Verifies the drawn range is the same however the limits and the range are set, and nothing set is changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptimalRange_IsDrawnTheSameInEveryOrder()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var placed = Gen.Int[-ScaleLimit * PlacingValues, ScaleLimit * PlacingValues];
            Gen.Select(Gen.Int[-ScaleLimit, ScaleLimit], Gen.Int[1, ScaleLimit], placed, placed, Drawn.Of)
                .Sample(
                    static (minimum, length, start, end) =>
                    {
                        var maximum = minimum + length;
                        var first = Math.Clamp(start, minimum, maximum);
                        var last = Math.Max(first, Math.Min(end, maximum));
                        var expected = ArcsAfter([minimum, maximum, first, last], 0, out _);
                        for (var order = 0; order < Orders; order++)
                        {
                            if (ArcsAfter([minimum, maximum, start, end], order, out var gauge) != expected
                                || (int)gauge.OptimalRangeStartValue != start
                                || (int)gauge.OptimalRangeEndValue != end)
                            {
                                return false;
                            }
                        }

                        return expected.Length > 0;
                    },
                    iter: 15,
                    threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a one-way binding stays in place when the value is outside what can be drawn or the scale moves.</summary>
    /// <param name="name">The bound property.</param>
    /// <param name="value">A value the old limits would not have kept.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(nameof(CircularGauge.OptimalRangeStartValue), 60D)]
    [Arguments(nameof(CircularGauge.OptimalRangeStartValue), -60D)]
    [Arguments(nameof(CircularGauge.OptimalRangeEndValue), -60D)]
    [Arguments(nameof(CircularGauge.OptimalRangeEndValue), 600D)]
    [Arguments(nameof(CircularGauge.Value), 60D)]
    public async Task OneWayBinding_SurvivesTheLimits(string name, double value)
    {
        const double Narrower = 50D;
        var property = name switch
        {
            nameof(CircularGauge.OptimalRangeStartValue) => CircularGauge.OptimalRangeStartValueProperty,
            nameof(CircularGauge.OptimalRangeEndValue) => CircularGauge.OptimalRangeEndValueProperty,
            _ => CircularGauge.ValueProperty,
        };
        var source = new FrameworkElement { Tag = value };
        var turned = new TransformGroup();
        turned.Children.Add(new RotateTransform());
        var gauge = Dial(turned);
        _ = gauge.SetBinding(property, new Binding(nameof(FrameworkElement.Tag)) { Source = source, Mode = BindingMode.OneWay });
        gauge.MaxValue = Narrower;
        gauge.MinValue = -Narrower;
        var kept = BindingOperations.IsDataBound(gauge, property) && (int)(double)gauge.GetValue(property) == (int)value;
        source.Tag = value + 1;
        await Assert.That(kept && (int)(double)gauge.GetValue(property) == (int)value + 1).IsTrue();
    }

    /// <summary>Verifies the light follows the drawn range when the range is set the wrong way round.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeLight_FollowsTheDrawnRange()
    {
        var gauge = new CircularGauge
        {
            MaxValue = ScaleLimit,
            OptimalRangeStartValue = RangeEnd,
            OptimalRangeEndValue = RangeStart,
            BelowOptimalRangeColor = Brushes.Blue,
            OptimalRangeColor = Brushes.Green,
            AboveOptimalRangeColor = Brushes.Red,
        };
        var window = new Window { Content = gauge };
        try
        {
            window.Show();
            window.UpdateLayout();
            var light = (Ellipse)gauge.Template.FindName(LightName, gauge);

            // The range runs from its start to its start, so a reading below the start is below it.
            gauge.Value = Middle;
            var followed = await UiWait.Until(light, () => light.Fill is LinearGradientBrush fill && fill.GradientStops[^1].Color == Colors.Blue, System.Windows.Shapes.Shape.FillProperty);
            await Assert.That(followed).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Gets the arcs of a dial after its limits and range are set in one of their orders.</summary>
    /// <param name="values">The minimum, the maximum, the range start and the range end.</param>
    /// <param name="order">Which order to set them in.</param>
    /// <param name="gauge">The gauge that was set up.</param>
    /// <returns>The path data of the arcs.</returns>
    private static string ArcsAfter(int[] values, int order, out CircularGauge gauge)
    {
        var turned = new TransformGroup();
        turned.Children.Add(new RotateTransform());
        gauge = Dial(turned);
        List<int> left = [0, 1, 1 + 1, PlacingValues - 1];
        for (var choices = PlacingValues; choices > 0; choices--)
        {
            var next = left[order % choices];
            order /= choices;
            _ = left.Remove(next);
            var property = next switch
            {
                0 => CircularGauge.MinValueProperty,
                1 => CircularGauge.MaxValueProperty,
                1 + 1 => CircularGauge.OptimalRangeStartValueProperty,
                _ => CircularGauge.OptimalRangeEndValueProperty,
            };
            gauge.SetValue(property, (double)values[next]);
        }

        return ArcsOf(gauge);
    }
}
