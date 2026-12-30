// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The number of generated changes to where the gauge is and whether detection is on.</summary>
    private const int DetectionSteps = 20;

    /// <summary>
    /// Verifies the pointer stands as far round the scale as the reading is along it, stops at the ends, and stays at the
    /// start of a scale with no length.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_PointsAsFarRoundTheScaleAsItIsAlongIt()
    {
        const int Widest = 1000;
        const int Turn = 360;
        const int Beyond = Widest * 3;
        Gen.Select(Gen.Int[-Widest, Widest], Gen.Int[0, Widest], Gen.Int[-Beyond, Beyond], Gen.Int[1, Turn], Drawn.Of)
            .Sample(static (minimum, length, value, sweep) =>
            {
                var maximum = minimum + length;
                var offset = GaugeGeometry.GetSweepOffset(value, minimum, maximum, sweep);
                var expected = length == 0 ? 0 : (double)(Math.Clamp(value, minimum, maximum) - minimum) / length * sweep;
                return DoubleComparison.AreClose(offset, expected);
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the tick limit can be raised and lowered on a drawn dial.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceLimits_Change_RedrawsTheDial()
    {
        var gauge = Dial();
        var full = TicksAndLabels(gauge);
        gauge.ResourceLimits = new() { MaximumGaugeTicks = 1 };
        var limited = TicksAndLabels(gauge);
        gauge.ResourceLimits = null;
        await Assert.That(full > limited && limited > 0 && TicksAndLabels(gauge) == full).IsTrue();
    }

    /// <summary>Verifies the range light shades a solid brush and fills with any other brush as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeLight_AcceptsAnyBrush()
    {
        var gradient = new LinearGradientBrush(Colors.Red, Colors.Blue, 0D);
        var shaded = (LinearGradientBrush)CircularGauge.GetRangeIndicatorGradEffect(Brushes.Red);
        await Assert.That(ReferenceEquals(CircularGauge.GetRangeIndicatorGradEffect(gradient), gradient)
            && shaded.GradientStops[^1].Color == Colors.Red).IsTrue();
    }

    /// <summary>
    /// Verifies the gauge checks its reading only while it is loaded with detection on, through any order of turning
    /// detection on and off and taking the gauge in and out of a window.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DetectValueOrError_ChecksOnlyWhileLoadedAndTurnedOn()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            // With no time out, every check of a reading that has not changed shows the error.
            var gauge = new CircularGauge { DetectionTimeOut = 0, DetectValueOrError = true };
            var witness = new CircularGauge { DetectionTimeOut = 0, DetectValueOrError = true };
            var follows = gauge.ShowError != Visibility.Visible;
            var window = new System.Windows.Window();
            var other = new System.Windows.Window { Content = witness };
            try
            {
                window.Show();
                other.Show();
                foreach (var (shown, on) in Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[DetectionSteps].Single())
                {
                    window.Content = shown ? gauge : null;
                    gauge.DetectValueOrError = on;
                    await Settle(window);
                    follows &= await Checks(gauge, witness) == (shown && on);
                }

                window.Content = null;
                await Settle(window);
                return follows && !await Checks(gauge, witness);
            }
            finally
            {
                window.Close();
                other.Close();
            }
        }
    }

    /// <summary>Verifies DisplayBorderColour keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayBorderColour_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.DisplayBorderColourProperty,
            UiValues.Paint,
            static (owner, value) => owner.DisplayBorderColour = value,
            static owner => owner.DisplayBorderColour)).IsTrue();

    /// <summary>Verifies ImageSource keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageSource_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ImageSourceProperty,
            ObjectValues.Pictures,
            static (owner, value) => owner.ImageSource = value,
            static owner => owner.ImageSource)).IsTrue();

    /// <summary>Verifies ScaleForeground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ScaleForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.ScaleForeground = value,
            static owner => owner.ScaleForeground)).IsTrue();

    /// <summary>Verifies ValueBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CircularGauge(),
            CircularGauge.ValueBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.ValueBackground = value,
            static owner => owner.ValueBackground)).IsTrue();

    /// <summary>Lets the loading and unloading of elements finish.</summary>
    /// <param name="window">The window whose thread to wait for.</param>
    /// <returns>A task that completes when the thread has nothing more urgent to do.</returns>
    private static async Task Settle(System.Windows.Window window) =>
        await window.Dispatcher.InvokeAsync(static () => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);

    /// <summary>
    /// Finds out whether a gauge is checking its reading. A second gauge that always checks is waited on for two checks,
    /// so at least one whole interval passes and the first gauge has had its turn.
    /// </summary>
    /// <param name="gauge">The gauge in question.</param>
    /// <param name="witness">A loaded gauge with detection on and no time out.</param>
    /// <returns>True when the gauge showed its error again.</returns>
    /// <exception cref="TimeoutException">The second gauge did not check in time.</exception>
    private static async Task<bool> Checks(CircularGauge gauge, CircularGauge witness)
    {
        gauge.ShowError = Visibility.Collapsed;
        for (var check = 0; check < 1 + 1; check++)
        {
            witness.ShowError = Visibility.Collapsed;
            if (!await UiWait.Until(witness, () => witness.ShowError == Visibility.Visible, CircularGauge.ShowErrorProperty))
            {
                throw new TimeoutException("The gauge did not check its reading.");
            }
        }

        return gauge.ShowError == Visibility.Visible;
    }

    /// <summary>Counts the ticks and labels drawn on a dial.</summary>
    /// <param name="gauge">The gauge.</param>
    /// <returns>The number drawn.</returns>
    private static int TicksAndLabels(CircularGauge gauge)
    {
        var root = (System.Windows.Controls.Panel)gauge.Template.FindName("LayoutRoot", gauge);
        var count = 0;
        foreach (var child in root.Children)
        {
            if (child is System.Windows.Controls.TextBlock or System.Windows.Shapes.Rectangle)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Makes a gauge with the dial parts of its template.</summary>
    /// <returns>The gauge, with its dial drawn.</returns>
    private static CircularGauge Dial()
    {
        var root = new FrameworkElementFactory(typeof(Grid)) { Name = "LayoutRoot" };
        root.AppendChild(new(typeof(System.Windows.Shapes.Path)) { Name = "Pointer" });
        root.AppendChild(new(typeof(System.Windows.Shapes.Ellipse)) { Name = "PointerCap" });
        var gauge = new CircularGauge { Template = new(typeof(CircularGauge)) { VisualTree = root } };
        _ = gauge.ApplyTemplate();
        return gauge;
    }
}
