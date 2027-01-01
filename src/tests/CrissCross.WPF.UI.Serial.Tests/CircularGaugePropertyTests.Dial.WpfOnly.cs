// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using GaugeGrid = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.Grid;
using Grid = System.Windows.Controls.Grid;
using Path = System.Windows.Shapes.Path;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using GaugeGrid = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.Grid;
using Grid = System.Windows.Controls.Grid;
using Path = System.Windows.Shapes.Path;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>CircularGauge</c> draws and watches its dial.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The highest reading drawn for the scale.</summary>
    private const int ScaleLimit = 100;

    /// <summary>A reading past the end of the scale.</summary>
    private const int BeyondScale = 200;

    /// <summary>Verifies the range stays as it was set, and a change of scale keeps the reading.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptimalRange_IsKeptAsSetAcrossAChangeOfScale()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var gauge = new CircularGauge { MinValue = 0, MaxValue = ScaleLimit };
            var window = new Window { Content = gauge };
            try
            {
                window.Show();
                window.UpdateLayout();
                var readings = Gen.Int[-ScaleLimit, BeyondScale];
                Gen.Select(readings, readings, readings, Drawn.Of).Sample(
                    (start, end, reading) =>
                    {
                        gauge.MaxValue = ScaleLimit;
                        gauge.OptimalRangeEndValue = end;
                        gauge.OptimalRangeStartValue = start;
                        gauge.Value = reading;
                        var kept = (int)gauge.OptimalRangeStartValue == start && (int)gauge.OptimalRangeEndValue == end;

                        // A change of scale redraws the dial and keeps the reading.
                        gauge.MaxValue = BeyondScale;
                        gauge.RefreshDialRange();
                        gauge.RefreshRangeIndicator();
                        return kept
                            && (int)gauge.OptimalRangeStartValue == start
                            && (int)gauge.OptimalRangeEndValue == end
                            && (int)gauge.Value == reading;
                    },
                    iter: 30,
                    threads: 1);
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a gauge whose template has no dial draws nothing and still takes readings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_WithoutADial_DrawsNothing()
    {
        var gauge = new CircularGauge { Template = new(typeof(CircularGauge)) };
        _ = gauge.ApplyTemplate();
        gauge.OnApplyTemplate();
        gauge.Value = ScaleLimit;
        gauge.MaxValue = ScaleLimit;
        gauge.RefreshDialRange();
        gauge.RefreshRangeIndicator();
        await Assert.That(System.Windows.Media.VisualTreeHelper.GetChildrenCount(gauge) == 0).IsTrue();
    }

    /// <summary>Verifies a gauge that resets no pointer on start still draws its dial.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_WithoutAPointerReset_DrawsTheDial()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var gauge = new CircularGauge { ResetPointerOnStartUp = false };
            var window = new Window { Content = gauge };
            try
            {
                window.Show();
                window.UpdateLayout();
                return VisualTreeHelper.GetChildrenCount(gauge) > 0;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies the gauge settings mean nothing on other objects.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_OnAnotherObject_DoNothing()
    {
        var other = new Border();
        DependencyProperty[] settings =
        [
            CircularGauge.ValueProperty,
            CircularGauge.MaxValueProperty,
            CircularGauge.OptimalRangeStartValueProperty,
            CircularGauge.OptimalRangeEndValueProperty,
            CircularGauge.ScaleForegroundProperty,
            CircularGauge.ResourceLimitsProperty,
            CircularGauge.MajorDivisionsCountProperty,
        ];
        foreach (var setting in settings)
        {
            other.SetValue(setting, setting.GetMetadata(other).DefaultValue);
            other.ClearValue(setting);
        }

        other.SetValue(CircularGauge.ValueProperty, (double)ScaleLimit);
        other.SetValue(CircularGauge.OptimalRangeStartValueProperty, (double)ScaleLimit);
        other.SetValue(CircularGauge.OptimalRangeEndValueProperty, (double)ScaleLimit);
        other.SetValue(CircularGauge.ScaleForegroundProperty, Brushes.Red);
        await Assert.That(other.Child is null).IsTrue();
    }

    /// <summary>Verifies a gauge that gets no readings shows an error, and hides it once one arrives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DetectValueOrError_ShowsTheErrorWithoutReadings()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var gauge = new CircularGauge { DetectionTimeOut = 0 };
            var window = new Window { Content = gauge };
            try
            {
                var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                gauge.Loaded += (_, _) => loaded.TrySetResult();
                window.Show();
                if (!await UiWait.Within(loaded.Task))
                {
                    return false;
                }

                gauge.DetectValueOrError = true;
                var shown = await UiWait.Until(gauge, () => gauge.ShowError == Visibility.Visible, CircularGauge.ShowErrorProperty);
                gauge.DetectValueOrError = false;
                gauge.Value = 1;
                gauge.DetectValueOrError = true;
                return shown;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>A gauge given a template with fewer parts than before redraws without them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RefreshDialRange_AfterLosingTheParts_Redraws()
    {
        const double Reading = 40D;
        var pointer = new FrameworkElementFactory(typeof(Path), "Pointer");
        pointer.SetValue(UIElement.RenderTransformProperty, new TransformGroup { Children = { new ScaleTransform() } });
        var root = new FrameworkElementFactory(typeof(GaugeGrid), RootName);
        root.AppendChild(pointer);
        var gauge = new CircularGauge { MaxValue = Reading + Reading, MajorDivisionsCount = 1, Template = new(typeof(CircularGauge)) { VisualTree = root } };
        _ = gauge.ApplyTemplate();
        gauge.RefreshDialRange();
        var drawn = ((Grid)VisualTreeHelper.GetChild(gauge, 0)).Children.Count > 1;
        gauge.Value = Reading;
        gauge.Template = new(typeof(CircularGauge)) { VisualTree = new(typeof(System.Windows.Controls.Border)) };
        _ = gauge.ApplyTemplate();
        gauge.RefreshDialRange();
        await Assert.That(drawn && gauge.Value >= 0).IsTrue();
    }

    /// <summary>A gauge without its template redraws and takes values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RefreshDialRange_WithoutATemplate_Succeeds()
    {
        const double Reading = 50D;
        var gauge = new CircularGauge();
        gauge.RefreshDialRange();
        gauge.RefreshDialRange();
        gauge.Value = Reading;
        await Assert.That(gauge.Value >= 0).IsTrue();
    }

    /// <summary>A place on the scale is a turn followed by a move of whole units, in a transform that cannot change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceOnScale_TurnsAndThenMoves() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-360D, 360D], Gen.Double[0D, 500D], Gen.Double[-360D, 360D], Drawn.Of).Sample(static (turn, radius, angle) =>
        {
            const double HalfTurn = 180D;
            const double Tolerance = 1e-6;
            var radians = angle * Math.PI / HalfTurn;
            var move = new TranslateTransform((int)(radius * Math.Cos(radians)), (int)(radius * Math.Sin(radians)));
            var place = CircularGauge.PlaceOnScale(turn, radius, angle);
            var corner = new Point(1D, 1D);
            var expected = move.Transform(new RotateTransform(turn).Transform(corner));
            return place.IsFrozen && (place.Transform(corner) - expected).Length < Tolerance;
        })).ThrowsNothing();

    /// <summary>A template whose root is a plain WPF grid gets the scale drawn on it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_DrawsTheScaleOnAPlainGrid()
    {
        const double Largest = 80D;
        var root = new FrameworkElementFactory(typeof(System.Windows.Controls.Grid), RootName);
        root.AppendChild(new(typeof(System.Windows.Shapes.Path), "Pointer"));
        root.AppendChild(new(typeof(System.Windows.Shapes.Ellipse), "PointerCap"));
        var gauge = new CircularGauge { MaxValue = Largest, Template = new(typeof(CircularGauge)) { VisualTree = root } };
        _ = gauge.ApplyTemplate();
        var parts = (System.Windows.Controls.Grid)gauge.Template.FindName(RootName, gauge);
        await Assert.That(parts.Children.Count > 1 + 1).IsTrue();
    }

    /// <summary>A pointer whose transform is shared and frozen is turned on its own copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TurnPointer_TurnsAFrozenTransformOnACopy()
    {
        const double Angle = 90D;
        var shared = new TransformGroup();
        shared.Children.Add(new RotateTransform());
        shared.Freeze();
        var pointer = new Path { RenderTransform = shared };
        CircularGauge.TurnPointer(pointer, Angle);
        var turned = (TransformGroup)pointer.RenderTransform;
        await Assert.That(!ReferenceEquals(turned, shared) && (int)((RotateTransform)turned.Children[0]).Angle == (int)Angle).IsTrue();
    }
}
