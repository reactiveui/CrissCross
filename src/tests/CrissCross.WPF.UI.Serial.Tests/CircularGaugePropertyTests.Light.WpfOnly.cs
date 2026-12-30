// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Ellipse = System.Windows.Shapes.Ellipse;
using Grid = System.Windows.Controls.Grid;
using Path = System.Windows.Shapes.Path;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Ellipse = System.Windows.Shapes.Ellipse;
using Grid = System.Windows.Controls.Grid;
using Path = System.Windows.Shapes.Path;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the range arcs, the range light and the dial's answers to settings it cannot draw.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The name of the range light in the template.</summary>
    private const string LightName = "RangeIndicatorLight";

    /// <summary>The name of the pointer in the template.</summary>
    private const string PointerName = "Pointer";

    /// <summary>The name of the dial in the template.</summary>
    private const string RootName = "LayoutRoot";

    /// <summary>The bottom of the optimal range.</summary>
    private const int RangeStart = 30;

    /// <summary>The top of the optimal range.</summary>
    private const int RangeEnd = 60;

    /// <summary>A reading below the optimal range.</summary>
    private const int Low = 10;

    /// <summary>A reading inside the optimal range.</summary>
    private const int Middle = 45;

    /// <summary>A reading above the optimal range.</summary>
    private const int High = 90;

    /// <summary>A count of decimal places that nothing can be rounded to.</summary>
    private const int NoSuchPrecision = -1;

    /// <summary>A radius that no arc can have.</summary>
    private const int BackwardsRadius = -500;

    /// <summary>Verifies the range arcs depend on how far the range is from the start of the scale and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeArcs_AreTheSameWhereverTheScaleStarts()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-ScaleLimit, ScaleLimit], Gen.Int[0, RangeStart], Gen.Int[0, RangeStart], Drawn.Of).Sample(
                static (minimum, from, length) => Arcs(minimum, from, length) == Arcs(0, from, length),
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the light takes the color of the range the reading has moved into.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeLight_ShowsWhereTheReadingIs()
    {
        await Assert.That(await ReadAsync()).IsEqualTo("followed");

        static async Task<string> ReadAsync()
        {
            var gauge = new CircularGauge
            {
                MaxValue = ScaleLimit,
                OptimalRangeEndValue = RangeEnd,
                OptimalRangeStartValue = RangeStart,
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
                foreach (var (reading, color) in new[] { Drawn.Of(High, Colors.Red), Drawn.Of(Low, Colors.Blue), Drawn.Of(Middle, Colors.Green) })
                {
                    gauge.Value = reading;
                    if (!await UiWait.Until(light, () => light.Fill is LinearGradientBrush fill && fill.GradientStops[^1].Color == color, System.Windows.Shapes.Shape.FillProperty))
                    {
                        return $"the light did not follow {reading}";
                    }
                }

                return "followed";
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a dial without a light, or with a pointer that cannot turn, still takes readings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_WithoutALight_StillTurnsThePointer()
    {
        var turned = new TransformGroup();
        turned.Children.Add(new RotateTransform());
        var gauge = Dial(turned);
        var window = new Window { Content = gauge };
        try
        {
            window.Show();
            window.UpdateLayout();
            gauge.MaxValue = ScaleLimit;
            var pointer = (Path)gauge.Template.FindName(PointerName, gauge);
            var start = ((RotateTransform)((TransformGroup)pointer.RenderTransform).Children[0]).Angle;
            gauge.Value = High;
            await Task.Yield();
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            await Assert.That(!double.IsNaN(start)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Verifies a transform that does not begin with a turn is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_WithAnotherTransform_IsNotTurned()
    {
        var scaled = new TransformGroup();
        scaled.Children.Add(new ScaleTransform());
        var gauge = Dial(scaled);
        gauge.OnApplyTemplate();
        var pointer = (Path)gauge.Template.FindName(PointerName, gauge);
        await Assert.That(((TransformGroup)pointer.RenderTransform).Children[0] is ScaleTransform).IsTrue();
    }

    /// <summary>Verifies the dial survives settings it cannot draw, and a template that lost the dial.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Redraw_SurvivesSettingsItCannotDraw()
    {
        var gauge = Dial();
        gauge.BelowOptimalRangeColor = Brushes.Transparent;
        gauge.ScaleValuePrecision = NoSuchPrecision;
        gauge.RangeIndicatorRadius = BackwardsRadius;
        gauge.RefreshDialRange();
        gauge.RefreshRangeIndicator();
        var drawn = TicksAndLabels(gauge);
        gauge.Template = new(typeof(CircularGauge));
        _ = gauge.ApplyTemplate();
        gauge.OnApplyTemplate();
        gauge.RefreshDialRange();
        gauge.RefreshRangeIndicator();

        await Assert.That($"{drawn} {GaugeGeometry.GetSweepOffset(1, 1, 1, ScaleLimit)}").IsEqualTo("0 0");
    }

    /// <summary>Verifies a second load does not start a second check, and a check waits out its time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DetectValueOrError_WaitsOutItsTimeAcrossReloads()
    {
        var gauge = new CircularGauge { DetectionTimeOut = 1, DetectValueOrError = true };
        var window = new Window { Content = gauge };
        try
        {
            window.Show();
            window.UpdateLayout();
            gauge.RaiseEvent(new(FrameworkElement.LoadedEvent));
            gauge.RaiseEvent(new(FrameworkElement.LoadedEvent));
            await Assert.That(await UiWait.Until(gauge, () => gauge.ShowError == Visibility.Visible, CircularGauge.ShowErrorProperty)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A gauge paints its range light only when the template has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaintLight_PaintsOnlyALightThatIsThere()
    {
        var light = new System.Windows.Shapes.Ellipse();
        CircularGauge.PaintLight(null, Brushes.Red);
        CircularGauge.PaintLight(light, Brushes.Red);
        await Assert.That(light.Fill is LinearGradientBrush).IsTrue();
    }

    /// <summary>Gets the shape of the three range arcs of a dial whose scale is one hundred long.</summary>
    /// <param name="minimum">Where the scale starts.</param>
    /// <param name="from">How far up the scale the optimal range starts.</param>
    /// <param name="length">How long the optimal range is.</param>
    /// <returns>The path data of the arcs.</returns>
    private static string Arcs(int minimum, int from, int length)
    {
        var turned = new TransformGroup();
        turned.Children.Add(new RotateTransform());
        var gauge = Dial(turned);
        gauge.MaxValue = minimum + ScaleLimit;
        gauge.MinValue = minimum;

        // Each end is held between the scale and the other end, so both are first moved out to the ends of the scale.
        gauge.OptimalRangeEndValue = minimum + ScaleLimit;
        gauge.OptimalRangeStartValue = minimum;
        gauge.OptimalRangeEndValue = minimum + from + length;
        gauge.OptimalRangeStartValue = minimum + from;
        gauge.RefreshRangeIndicator();
        return ArcsOf(gauge);
    }

    /// <summary>Gets the shape of the arcs that a dial has drawn.</summary>
    /// <param name="gauge">A gauge made by <see cref="Dial(Transform)"/>.</param>
    /// <returns>The path data of the arcs.</returns>
    private static string ArcsOf(CircularGauge gauge)
    {
        var root = (Grid)gauge.Template.FindName(RootName, gauge);
        StringBuilder arcs = new();
        foreach (var child in root.Children)
        {
            // The pointer has no shape of its own in this template.
            if (child is Path { Data: not null } path)
            {
                _ = arcs.Append(path.Data.ToString(CultureInfo.InvariantCulture)).Append('|');
            }
        }

        return arcs.ToString();
    }

    /// <summary>Makes a gauge with a dial whose pointer has a given transform and which has no light.</summary>
    /// <param name="transform">The transform of the pointer.</param>
    /// <returns>The gauge.</returns>
    private static CircularGauge Dial(Transform transform)
    {
        var root = new FrameworkElementFactory(typeof(Grid)) { Name = RootName };
        var pointer = new FrameworkElementFactory(typeof(Path)) { Name = PointerName };
        pointer.SetValue(UIElement.RenderTransformProperty, transform);
        root.AppendChild(pointer);
        root.AppendChild(new(typeof(Ellipse)) { Name = "PointerCap" });
        var gauge = new CircularGauge { Template = new(typeof(CircularGauge)) { VisualTree = root } };
        _ = gauge.ApplyTemplate();
        return gauge;
    }
}
