// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the series settings over generated input.</summary>
public sealed partial class ChartObjectsPropertyTests
{
    /// <summary>The visibility of a shown item.</summary>
    private const string Shown = "Visible";

    /// <summary>The visibility of a hidden item.</summary>
    private const string Hidden = "Invisible";

    /// <summary>The default color.</summary>
    private const string DefaultColor = "Green";

    /// <summary>The position of the single test point.</summary>
    private static readonly double[] OnePoint = [1];

    /// <summary>Checks each constructor uses its arguments and documented defaults.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_UseArgumentsAndDefaults()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, ChartGen.NamedColor, Drawn.Of),
            static input =>
            {
                var (name, color) = input;
                using var bare = new ChartObjects();
                using var named = new ChartObjects(name);
                using var colored = new ChartObjects(name, color);
                return bare.ItemName == "---" && bare.Color == DefaultColor
                    && named.ItemName == name && named.Color == DefaultColor
                    && colored.ItemName == name && colored.Color == color
                    && colored.ColorText == "#FFD3D3D3" && colored.OpacityCheckBox == "1"
                    && colored.LineWidth.CompareTo(DefaultWidth) == 0 && colored.DisplayedValue == 0
                    && colored is { IsVisible: true, IsChecked: true, Visibility: Shown }
                    && colored is { AutoScale: false, IsPaused: false, IsCrossHairVisible: false }
                    && colored.Crosshair is not null && colored.Marker is not null && colored.MarkerText is not null;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks every setting gives back what it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, ChartGen.HexColor, Gen.Int, Gen.Double[0, 20], Gen.Bool.Array[5], Drawn.Of),
            static input =>
            {
                var (text, color, number, width, flags) = input;
                using var settings = new ChartObjects();
                var plot = new PlotControl().Plot;
                var crosshair = plot.Add.Crosshair(0, 0);
                var marker = plot.Add.Marker(0, 0);
                var label = plot.Add.Text(text, 0, 0);
                using var command = ReactiveCommand.Create(static () => { });
                settings.ItemName = text;
                settings.Icon = text;
                settings.Color = color;
                settings.ColorText = color;
                settings.OpacityCheckBox = text;
                settings.Visibility = text;
                settings.DisplayedValue = number;
                settings.LineWidth = width;
                settings.AutoScale = flags[0];
                settings.IsPaused = flags[1];
                settings.IsVisible = flags[2];
                settings.IsChecked = flags[3];
                settings.IsCrossHairVisible = flags[4];
                settings.Crosshair = crosshair;
                settings.Marker = marker;
                settings.MarkerText = label;
                settings.IsCheckedCmd = command;
                return settings.ItemName == text && settings.Icon == text && settings.Color == color
                    && settings.ColorText == color && settings.OpacityCheckBox == text && settings.Visibility == text
                    && settings.DisplayedValue == number && settings.LineWidth.CompareTo(width) == 0
                    && settings.AutoScale == flags[0] && settings.IsPaused == flags[1] && settings.IsVisible == flags[2]
                    && settings.IsChecked == flags[3] && settings.IsCrossHairVisible == flags[4]
                    && ReferenceEquals(settings.Crosshair, crosshair) && ReferenceEquals(settings.Marker, marker)
                    && ReferenceEquals(settings.MarkerText, label) && ReferenceEquals(settings.IsCheckedCmd, command);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the pointer markers are new hidden items in the given color, and none are made without a plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCursorValues_AddsHiddenMarkers()
    {
        var done = await ChartGen.Holds(
            ChartGen.HexColor,
            static color =>
            {
                var control = new PlotControl();
                using var settings = new ChartObjects();
                var before = settings.Marker;
                settings.CreateCursorValues(null!, color);
                var isUntouched = ReferenceEquals(settings.Marker, before);
                settings.CreateCursorValues(control, color);
                var expected = CrissCross.Plot.Color.FromHex(color);
                var added = control.Plot.PlottableList;
                return isUntouched
                    && added.Contains(settings.Crosshair) && added.Contains(settings.Marker) && added.Contains(settings.MarkerText)
                    && !settings.Crosshair.IsVisible && !settings.Marker.IsVisible && !settings.MarkerText.IsVisible
                    && settings.Marker.Color == expected && settings.MarkerText.LabelFontColor == expected;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a followed plot item and the pointer markers track the color, width, check and pointer settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppearanceSubsriptions_DriveThePlotItem()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, Gen.Select(ChartGen.HexColor, Gen.Int[0, ChartGen.Longest], Gen.Bool, Gen.Bool, Drawn.Of).Array[1, 5], Drawn.Of),
            static input =>
            {
                var (followsLine, changes) = input;
                var control = new PlotControl();
                using var settings = new ChartObjects();
                var line = control.Plot.Add.Scatter(OnePoint, OnePoint);
                settings.CreateCursorValues(control, DefaultColor);
                if (followsLine)
                {
                    settings.AppearanceSubsriptions(control, line);
                }
                else
                {
                    settings.AppearanceSubsriptions(control);
                }

                var isSame = true;
                foreach (var (color, width, isChecked, isPointer) in changes)
                {
                    settings.Color = color;
                    settings.LineWidth = width;
                    settings.IsCrossHairVisible = isPointer;
                    settings.IsChecked = isChecked;
                    var expected = CrissCross.Plot.Color.FromHex(color);
                    var isMarked = isChecked && isPointer;
                    isSame = isSame
                        && settings.Visibility == (isChecked ? Shown : Hidden)
                        && settings.Marker.Color == expected && settings.MarkerText.LabelFontColor == expected
                        && settings.Marker.IsVisible == isMarked && settings.Crosshair.IsVisible == isMarked
                        && settings.MarkerText.IsVisible == isMarked
                        && (!followsLine || (line.LineStyle.Color == expected && line.LineStyle.Width.CompareTo(width) == 0 && line.IsVisible == isChecked));
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks subscribing to the crosshair changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CrosshairSubscription_ChangesNothing()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, ChartGen.NamedColor, Drawn.Of),
            static input =>
            {
                var (name, color) = input;
                using var settings = new ChartObjects(name, color);
                var changes = 0;
                settings.PropertyChanged += (_, _) => changes++;
                settings.CrosshairSubscription();
                return changes == 0 && settings.ItemName == name && settings.Color == color;
            });

        await Assert.That(done).IsTrue();
    }
}
