// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Threading;
using CrissCross.Plot.Plottables;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Plot;
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using CrissCross.WPF.Plot;
using ReactiveUI;
using ReactiveUI.Builder;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Verifies editable settings through the public WPF reactive binding surface.</summary>
public sealed partial class ReactivePlotSeriesSettingsTests
{
    /// <summary>Verifies invalid numeric edits preserve the last accepted value.</summary>
    /// <param name="value">The invalid size.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1D)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.MaxValue)]
    public async Task Size_InvalidValue_PreservesSettings(double value)
    {
        using var settings = new ReactivePlotSeriesSettings(new(SeriesName, 0), PlotType.Line, "Red");
        await Assert.That(() => settings.LineWidth = value).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => settings.MarkerSize = value).Throws<ArgumentOutOfRangeException>();
        await Assert.That(settings.LineWidth).IsEqualTo(SecondValue);
        await Assert.That(settings.MarkerSize).IsEqualTo(DefaultMarkerSize);
    }

    /// <summary>Verifies invalid color, period, baseline, and retention edits are rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_InvalidInputs_AreRejected()
    {
        using var settings = new ReactivePlotSeriesSettings(new(SeriesName, 0), PlotType.Points, "Red");
        await Assert.That(() => settings.Color = "not-a-color").Throws<ArgumentException>();
        await Assert.That(() => settings.Color = null!).Throws<ArgumentNullException>();
        await Assert.That(() => settings.SeriesLabel = null!).Throws<ArgumentNullException>();
        await Assert.That(() => settings.SamplePeriod = 0).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => settings.SamplePeriod = double.NaN).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => settings.Baseline = double.PositiveInfinity).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => settings.MaxPoints = 0).Throws<ArgumentOutOfRangeException>();
        await Assert.That(settings.LineMode).IsEqualTo(PlotLineMode.MarkersOnly);
        await Assert.That(settings.Color).IsEqualTo("Red");
    }
}
