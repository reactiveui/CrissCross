// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules that leave unchanged values alone.</summary>
public sealed class UnchangedValueRulesTests
{
    /// <summary>The number of stops after the track shrinks.</summary>
    private const int Two = 2;

    /// <summary>The number of stops after the track grows.</summary>
    private const int Three = 3;

    /// <summary>The preview keeps its stops between colors, and drops the ones it no longer needs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowPreview_ReusesTheStops()
    {
        var slider = new RgbColorSlider();
        PreviewColorSliders.ShowPreview(slider, [Colors.Red, Colors.Green, Colors.Blue]);
        var first = slider.BackgroundGradient[0];
        var grown = slider.BackgroundGradient.Count;
        PreviewColorSliders.ShowPreview(slider, [Colors.Blue, Colors.Red]);

        await Assert.That(grown).IsEqualTo(Three);
        await Assert.That(slider.BackgroundGradient.Count).IsEqualTo(Two);
        await Assert.That(ReferenceEquals(first, slider.BackgroundGradient[0]) || first.Color == Colors.Blue).IsTrue();
        await Assert.That(slider.LeftCapColor.Color == Colors.Blue && slider.RightCapColor.Color == Colors.Red).IsTrue();
        await Assert.That(slider.BackgroundGradient[1].Offset).IsEqualTo(1D);
    }

    /// <summary>A light is recognised only when its colors are those the range brush would give.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsLitWith_ComparesTheColors()
    {
        var fill = new LinearGradientBrush();
        fill.GradientStops.Add(new() { Color = Colors.LightGray });
        fill.GradientStops.Add(new() { Color = Colors.Red });
        fill.GradientStops.Add(new() { Color = Colors.Red });

        await Assert.That(CircularGauge.IsLitWith(fill, new SolidColorBrush(Colors.Red))).IsTrue();
        await Assert.That(CircularGauge.IsLitWith(fill, new SolidColorBrush(Colors.Blue))).IsFalse();
        await Assert.That(CircularGauge.IsLitWith(fill, null)).IsFalse();
        await Assert.That(CircularGauge.IsLitWith(null, new SolidColorBrush(Colors.Red))).IsFalse();
        await Assert.That(CircularGauge.IsLitWith(new LinearGradientBrush(), null)).IsFalse();
    }

    /// <summary>Each docked side has its own state, and an unknown one keeps the old naming.</summary>
    /// <param name="side">The side.</param>
    /// <param name="expected">The state.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Dock.Left, "LeftSide")]
    [Arguments(Dock.Top, "TopSide")]
    [Arguments(Dock.Right, "RightSide")]
    [Arguments(Dock.Bottom, "BottomSide")]
    [Arguments((Dock)9, "9Side")]
    public async Task GetSideState_NamesTheSide(Dock side, string expected) =>
        await Assert.That(CheckBoxModern.GetSideState(side)).IsEqualTo(expected);

    /// <summary>The widths of a header row are copied into the same array while the number of columns holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyWidths_ReusesABufferOfTheRightSize()
    {
        List<GridViewColumn> columns = [new(), new()];
        var buffer = GridViewHeaderRowPresenter.CopyWidths(columns, []);

        await Assert.That(buffer.Length).IsEqualTo(columns.Count);
        await Assert.That(ReferenceEquals(GridViewHeaderRowPresenter.CopyWidths(columns, buffer), buffer)).IsTrue();
        await Assert.That(GridViewHeaderRowPresenter.CopyWidths(null, buffer).Length).IsEqualTo(0);
        await Assert.That(GridViewHeaderRowPresenter.CopyWidths([], buffer).Length).IsEqualTo(0);
    }
}
