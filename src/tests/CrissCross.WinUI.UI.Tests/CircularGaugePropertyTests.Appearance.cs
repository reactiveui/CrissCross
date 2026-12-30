// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using Ellipse = Microsoft.UI.Xaml.Shapes.Ellipse;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

using Rectangle = Microsoft.UI.Xaml.Shapes.Rectangle;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.CircularGauge;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.CircularGauge;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the pointer and the colors of a shown <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The end of the scale of the shown gauge.</summary>
    private const double Full = 100D;

    /// <summary>The reading of the shown gauge, inside the optimal range.</summary>
    private const double Middle = 50D;

    /// <summary>The start of the optimal range.</summary>
    private const double RangeStart = 40D;

    /// <summary>The end of the optimal range.</summary>
    private const double RangeEnd = 60D;

    /// <summary>The pointer reaches the reading whether or not it starts from the beginning of the scale.</summary>
    /// <param name="reset">Whether the pointer starts from the beginning of the scale.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task OnApplyTemplate_PointsAtTheReading(bool reset)
    {
        var gauge = new Subject { MaxValue = Full, Value = Middle, ResetPointerOnStartUp = reset };
        var expected = gauge.ScaleStartAngle + (gauge.ScaleSweepAngle * Middle / Full);
        var arrived = false;
        await TestWindow.Show(gauge, async () =>
        {
            var pointer = TestWindow.Find<Microsoft.UI.Xaml.FrameworkElement>(gauge, "Pointer")!;
            var rotation = (RotateTransform)((TransformGroup)pointer.RenderTransform).Children[0];
            arrived = await TestWindow.WaitUntil(() => Math.Abs(rotation.Angle - expected) < 1D);
        });

        await Assert.That(arrived).IsTrue();
    }

    /// <summary>A range brush that is not a single color leaves the light dark.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptimalRangeColor_ThatIsNotSolid_LeavesTheLightTransparent()
    {
        var gauge = new Subject { MaxValue = Full, OptimalRangeStartValue = RangeStart, OptimalRangeEndValue = RangeEnd, OptimalRangeColor = new LinearGradientBrush() };
        var dark = false;
        await TestWindow.Show(gauge, async () =>
        {
            var light = TestWindow.Find<Ellipse>(gauge, "RangeIndicatorLight")!;
            gauge.Value = Middle;
            dark = await TestWindow.WaitUntil(() => light.Fill is LinearGradientBrush fill && IsClear(fill));
        });

        await Assert.That(dark).IsTrue();
    }

    /// <summary>The ticks take the scale brush, and the text color of the gauge without one.</summary>
    /// <param name="hasScaleBrush">Whether the gauge has a scale brush.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ScaleForeground_ColorsTheTicksWithForegroundAsFallback(bool hasScaleBrush)
    {
        var text = new SolidColorBrush(Colors.Red);
        var scale = new SolidColorBrush(Colors.Blue);
        var gauge = new Subject { Foreground = text, ScaleForeground = hasScaleBrush ? scale : null };
        var expected = hasScaleBrush ? scale : text;
        var colored = false;
        await TestWindow.Show(gauge, () =>
        {
            gauge.RefreshDialRange();
            colored = HasTick(TestWindow.Find<NativeGrid>(gauge, "LayoutRoot")!, expected);
        });

        await Assert.That(colored).IsTrue();
    }

    /// <summary>Gets whether every color stop of a brush is transparent.</summary>
    /// <param name="brush">The brush.</param>
    /// <returns>True when it draws nothing.</returns>
    private static bool IsClear(LinearGradientBrush brush)
    {
        foreach (var stop in brush.GradientStops)
        {
            if (stop.Color != Colors.Transparent)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Gets whether a tick of the dial has a brush.</summary>
    /// <param name="dial">The dial.</param>
    /// <param name="brush">The brush.</param>
    /// <returns>True when one does.</returns>
    private static bool HasTick(NativeGrid dial, Brush brush)
    {
        foreach (var child in dial.Children)
        {
            if (child is Rectangle tick && ReferenceEquals(tick.Fill, brush))
            {
                return true;
            }
        }

        return false;
    }
}
