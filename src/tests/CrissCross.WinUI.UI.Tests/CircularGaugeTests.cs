// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Ellipse = Microsoft.UI.Xaml.Shapes.Ellipse;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Ellipse = Microsoft.UI.Xaml.Shapes.Ellipse;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a shown <see cref="CircularGauge"/> draws.</summary>
public sealed class CircularGaugeTests
{
    /// <summary>The end of the scale.</summary>
    private const double Maximum = 100D;

    /// <summary>A reading below the optimal range.</summary>
    private const double LowReading = -20D;

    /// <summary>A reading above the scale.</summary>
    private const double HighReading = 500D;

    /// <summary>The start of the optimal range.</summary>
    private const double OptimalStart = 40D;

    /// <summary>The end of the optimal range.</summary>
    private const double OptimalEnd = 60D;

    /// <summary>A reading that is set through the property.</summary>
    private const double ClrReading = 12D;

    /// <summary>A reading that is set through the dependency property.</summary>
    private const double BoundReading = 34D;

    /// <summary>The factor that changes the number of divisions.</summary>
    private const int MoreDivisions = 2;

    /// <summary>The value text follows the value, however the value is set.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    public async Task ValueText_FollowsBothWaysOfSettingTheValue()
    {
        var seen = string.Empty;
        var gauge = CreateGauge();
        await TestWindow.Show(gauge, () =>
        {
            gauge.Value = ClrReading;
            var first = gauge.ValueText;
            gauge.SetValue(CircularGauge.ValueProperty, BoundReading);
            seen = $"{first} {gauge.ValueText}";
        });

        await Assert.That(seen).IsEqualTo(string.Create(CultureInfo.CurrentCulture, $"{ClrReading:F0} {BoundReading:F0}"));
    }

    /// <summary>New scale settings replace the ticks and labels instead of adding to them.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ScaleSettings_ReplaceTheTicksAndLabels()
    {
        var first = 0;
        var more = 0;
        var again = 0;
        var gauge = CreateGauge();
        await TestWindow.Show(gauge, () =>
        {
            var root = TestWindow.Find<Grid>(gauge, "LayoutRoot")!;
            var divisions = gauge.MajorDivisionsCount;
            first = root.Children.Count;
            gauge.MajorDivisionsCount = divisions * MoreDivisions;
            more = root.Children.Count;
            gauge.MajorDivisionsCount = divisions;
            again = root.Children.Count;
        });

        await Assert.That(more).IsGreaterThan(first);
        await Assert.That(again).IsEqualTo(first);
    }

    /// <summary>A new range colour or thickness replaces the range segments.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RangeSettings_ReplaceTheSegments()
    {
        var counts = string.Empty;
        var colourReplaced = false;
        var thicknessReplaced = false;
        var gauge = CreateGauge();
        await TestWindow.Show(gauge, () =>
        {
            var root = TestWindow.Find<Grid>(gauge, "LayoutRoot")!;
            List<UIElement> before = [.. root.Children];
            gauge.OptimalRangeColor = new SolidColorBrush(Colors.Purple);
            List<UIElement> coloured = [.. root.Children];
            gauge.RangeIndicatorThickness += 1D;
            List<UIElement> thick = [.. root.Children];
            counts = $"{coloured.Count - before.Count} {thick.Count - before.Count}";
            colourReplaced = coloured.Exists(child => !before.Contains(child));
            thicknessReplaced = thick.Exists(child => !coloured.Contains(child));
        });

        await Assert.That(counts).IsEqualTo("0 0");
        await Assert.That(colourReplaced).IsTrue();
        await Assert.That(thicknessReplaced).IsTrue();
    }

    /// <summary>The pointer stops at the ends of the scale, and the light takes the colour of the range.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Pointer_ReachesTheClampedReadingAndTheLightFollows()
    {
        var high = false;
        var low = false;
        var gauge = CreateGauge();
        await TestWindow.Show(gauge, async () =>
        {
            var pointer = TestWindow.Find<Path>(gauge, "Pointer")!;
            var light = TestWindow.Find<Ellipse>(gauge, "RangeIndicatorLight")!;
            var rotation = (RotateTransform)((TransformGroup)pointer.RenderTransform).Children[0];

            gauge.Value = HighReading;
            high = await TestWindow.WaitUntil(() =>
                DoubleIsNear(rotation.Angle, gauge.ScaleStartAngle + gauge.ScaleSweepAngle) && HasColour(light, Colors.Red));
            gauge.Value = LowReading;
            low = await TestWindow.WaitUntil(() => DoubleIsNear(rotation.Angle, gauge.ScaleStartAngle) && HasColour(light, Colors.Blue));
        });

        await Assert.That(high).IsTrue();
        await Assert.That(low).IsTrue();
    }

    /// <summary>A reading that stops changing shows the error, and a new reading clears it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task StalledReading_ShowsTheErrorUntilANewReading()
    {
        var shown = false;
        var cleared = false;
        var gauge = CreateGauge();
        gauge.DetectionTimeOut = 1;
        gauge.DetectValueOrError = true;
        await TestWindow.Show(gauge, async () =>
        {
            gauge.Value = OptimalStart;
            shown = await TestWindow.WaitUntil(() => gauge.ShowError == Visibility.Visible);
            gauge.Value = OptimalEnd;
            cleared = await TestWindow.WaitUntil(() => gauge.ShowError == Visibility.Collapsed);
        });

        await Assert.That(shown).IsTrue();
        await Assert.That(cleared).IsTrue();
    }

    /// <summary>Creates a gauge with a scale from zero and a colour for each range.</summary>
    /// <returns>The gauge.</returns>
    private static CircularGauge CreateGauge() => new()
    {
        MinValue = 0D,
        MaxValue = Maximum,
        Decimals = 0,
        OptimalRangeStartValue = OptimalStart,
        OptimalRangeEndValue = OptimalEnd,
        BelowOptimalRangeColor = new SolidColorBrush(Colors.Blue),
        OptimalRangeColor = new SolidColorBrush(Colors.Green),
        AboveOptimalRangeColor = new SolidColorBrush(Colors.Red),
    };

    /// <summary>Compares two angles.</summary>
    /// <param name="first">The first angle.</param>
    /// <param name="second">The second angle.</param>
    /// <returns>True when they are less than a degree apart.</returns>
    private static bool DoubleIsNear(double first, double second) => Math.Abs(first - second) < 1D;

    /// <summary>Checks the colour in the middle of the light.</summary>
    /// <param name="light">The light.</param>
    /// <param name="colour">The expected colour.</param>
    /// <returns>True when the light has that colour.</returns>
    private static bool HasColour(Ellipse light, Windows.UI.Color colour) =>
        light.Fill is LinearGradientBrush gradient && gradient.GradientStops[1].Color == colour;
}
