// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Dock = CrissCross.Reactive.WinUI.UI.Controls.Dock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Dock = CrissCross.WinUI.UI.Controls.Dock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the work of the value converters.</summary>
public sealed class ConverterValuesTests
{
    /// <summary>What a height is divided by.</summary>
    private const double Divisor = 4D;

    /// <summary>The thickness for a height that is not usable.</summary>
    private const double Fallback = 9D;

    /// <summary>A value to scale.</summary>
    private const double Value = 10D;

    /// <summary>The available size.</summary>
    private const double Available = 300D;

    /// <summary>The size the value was made for.</summary>
    private const double Designed = 100D;

    /// <summary>The value after scaling.</summary>
    private const double Scaled = 30D;

    /// <summary>A distance to the right.</summary>
    private const double Right = 3D;

    /// <summary>A distance down.</summary>
    private const double Down = 4D;

    /// <summary>A usable height is divided, and any other value gives the fallback.</summary>
    /// <param name="height">The height.</param>
    /// <param name="expected">The thickness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(20D, 5D)]
    [Arguments(0D, 0D)]
    [Arguments(-1D, 9D)]
    [Arguments(double.NaN, 9D)]
    [Arguments(double.PositiveInfinity, 9D)]
    public async Task ThicknessForHeight_DividesAUsableHeight(double height, double expected) =>
        await Assert.That(ConverterValues.ThicknessForHeight(height, Divisor, Fallback)).IsEqualTo(expected);

    /// <summary>A value is scaled by the available size over the size it was made for.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Proportion_ScalesANumber()
    {
        await Assert.That(ConverterValues.Proportion(Value, Available, Designed)).IsEqualTo(Scaled);
        await Assert.That(ConverterValues.Proportion(Value, "300", Designed)).IsEqualTo(0D);
    }

    /// <summary>Only a back button that is not collapsed takes space.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task BackButtonVisibility_FollowsTheSetting()
    {
        await Assert.That(ConverterValues.BackButtonVisibility(NavigationViewBackButtonVisible.Collapsed)).IsEqualTo(Visibility.Collapsed);
        await Assert.That(ConverterValues.BackButtonVisibility(NavigationViewBackButtonVisible.Auto)).IsEqualTo(Visibility.Visible);
        await Assert.That(ConverterValues.BackButtonVisibility(null)).IsEqualTo(Visibility.Collapsed);
    }

    /// <summary>Text lines up with the side that something is docked to.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AlignmentOf_FollowsTheSide()
    {
        await Assert.That(ConverterValues.AlignmentOf(Dock.Left)).IsEqualTo(TextAlignment.Left);
        await Assert.That(ConverterValues.AlignmentOf(Dock.Right)).IsEqualTo(TextAlignment.Right);
        await Assert.That(ConverterValues.AlignmentOf(Dock.Bottom)).IsEqualTo(TextAlignment.Center);
        await Assert.That(ConverterValues.AlignmentOf("Right")).IsEqualTo(TextAlignment.Left);
    }

    /// <summary>A transform turns in place and then moves by the given distance.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Turnable_RotatesAndThenMoves()
    {
        var shown = string.Empty;
        var group = ConverterValues.Turnable(Right, Down);
        var move = (TranslateTransform)group.Children[1];
        shown = $"{group.Children.Count} {group.Children[0] is RotateTransform} {move.X} {move.Y}";

        await Assert.That(shown).IsEqualTo("2 True 3 4");
    }

    /// <summary>A brush and a color give each other, and any other value gives red.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ColorOfAndBrushOf_FallBackToRed()
    {
        var brush = new SolidColorBrush(Colors.Blue);
        var holds = (ReferenceEquals(ConverterValues.BrushOf(brush), brush)
                && ConverterValues.BrushOf(Colors.Blue).Color == Colors.Blue
                && ConverterValues.BrushOf(1).Color == Colors.Red
                && (Color)ConverterValues.ColorOf(brush) == Colors.Blue
                && (Color)ConverterValues.ColorOf(Colors.Green) == Colors.Green
                && (Color)ConverterValues.ColorOf(null) == Colors.Red);

        await Assert.That(holds).IsTrue();
    }
}
