// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using Microsoft.Maui.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Guards axis geometry while a replacement live source waits for its first update.</summary>
public sealed class LiveChartViewModelTests
{
    /// <summary>The test image width.</summary>
    private const int ImageWidth = 640;

    /// <summary>The test image height.</summary>
    private const int ImageHeight = 360;

    /// <summary>The previous horizontal lower limit.</summary>
    private const double PreviousMinimum = 12;

    /// <summary>The previous horizontal upper limit.</summary>
    private const double PreviousMaximum = 24;

    /// <summary>The first live horizontal value.</summary>
    private const double FirstLiveX = 100;

    /// <summary>The second live horizontal value.</summary>
    private const double SecondLiveX = 200;

    /// <summary>Verifies numeric axis replacement preserves finite limits immediately, before rendering.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task NumericAxisReplacement_PreservesFiniteLimitsAndBindings()
    {
        using var vm = new LiveChartViewModel(new Grid());
        var plot = vm.MauiPlot1vm!.Plot;
        plot.Axes.SetLimitsX(PreviousMinimum, PreviousMaximum);
        var logger = plot.Add.DataLogger();
        logger.ManageAxisLimits = false;
        logger.Axes.XAxis = vm.XAxis1;
        vm.CreateAxisWithPoints();
        vm.ApplyTheme(ReactivePlotTheme.Dark);
        vm.UseFixedNumberOfPoints = true;
        var result = new NumericAxisReplacementPreservesFiniteLimitsAndBindingsObservation(
            vm.XAxis1.Min,
            vm.XAxis1.Max,
            ReferenceEquals(plot.Axes.DefaultGrid.XAxis, vm.XAxis1),
            ReferenceEquals(logger.Axes.XAxis, vm.XAxis1));
        await Assert.That(result.Min).IsEqualTo(PreviousMinimum);
        await Assert.That(result.Max).IsEqualTo(PreviousMaximum);
        await Assert.That(result.GridUpdated).IsTrue();
        await Assert.That(result.SeriesUpdated).IsTrue();
    }

    /// <summary>Verifies a replaced axis that ran from high to low still does.</summary>
    /// <param name="isTimeStamp">Whether the replacement is a date axis that follows a date axis.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task AxisReplacement_InvertedLimits_StayInverted(bool isTimeStamp)
    {
        using var vm = new LiveChartViewModel(new Grid());
        if (isTimeStamp)
        {
            vm.CreateAxisWithTimeStamp();
        }

        vm.MauiPlot1vm!.Plot.Axes.SetLimitsX(PreviousMaximum, PreviousMinimum);
        if (isTimeStamp)
        {
            vm.CreateAxisWithTimeStamp();
        }
        else
        {
            vm.CreateAxisWithPoints();
        }

        var isKept = BitConverter.DoubleToInt64Bits(vm.XAxis1.Min) == BitConverter.DoubleToInt64Bits(PreviousMaximum)
            && BitConverter.DoubleToInt64Bits(vm.XAxis1.Max) == BitConverter.DoubleToInt64Bits(PreviousMinimum);

        await Assert.That(isKept).IsTrue();
    }

    /// <summary>Verifies an unset replacement axis has usable numeric limits before rendering.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task NumericAxisReplacement_UnsetRange_IsFiniteImmediately()
    {
        using var vm = new LiveChartViewModel(new Grid());
        vm.XAxis1.Range = CrissCross.Plot.CoordinateRange.NotSet;
        vm.CreateAxisWithPoints();
        var finite = IsFinite(vm.XAxis1);
        await Assert.That(finite).IsTrue();
    }

    /// <summary>Verifies empty continuous autoscaling retains limits and later follows live data.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ContinuousAutoscale_EmptyLoggerRetainsLimits_ThenScalesLiveData()
    {
        using var vm = new LiveChartViewModel(new Grid());
        vm.CreateAxisWithPoints();
        var plot = vm.MauiPlot1vm!.Plot;
        plot.Axes.SetLimits(PreviousMinimum, PreviousMaximum, -1, 1);
        var logger = plot.Add.DataLogger();
        logger.ManageAxisLimits = false;
        logger.Axes.XAxis = vm.XAxis1;
        logger.Axes.YAxis = vm.YAxisList[0];
        plot.Axes.SetLimitsY(-1, 1, vm.YAxisList[0]);
        plot.Axes.ContinuouslyAutoscale = true;
        plot.Axes.ContinuousAutoscaleAction = LiveChartViewModel.AutoScaleAll();
        _ = plot.GetImage(ImageWidth, ImageHeight);
        var emptyMin = vm.XAxis1.Min;
        var emptyMax = vm.XAxis1.Max;
        var emptyYFinite = IsFinite(vm.YAxisList[0]);
        logger.Add(FirstLiveX, 0);
        logger.Add(SecondLiveX, 1);
        _ = plot.GetImage(ImageWidth, ImageHeight);
        var result = new ContinuousAutoscaleEmptyLoggerRetainsLimitsThenScalesLiveDataObservation(emptyMin, emptyMax, emptyYFinite, vm.XAxis1.Min, vm.XAxis1.Max, IsFinite(vm.XAxis1));
        await Assert.That(result.EmptyMin).IsEqualTo(PreviousMinimum);
        await Assert.That(result.EmptyMax).IsEqualTo(PreviousMaximum);
        await Assert.That(result.EmptyYFinite).IsTrue();
        await Assert.That(result.LiveFinite).IsTrue();
        await Assert.That(result.LiveMin).IsLessThan(FirstLiveX);
        await Assert.That(result.LiveMax).IsGreaterThan(SecondLiveX);
    }

    /// <summary>Verifies date axes start with a practical finite window while awaiting data.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task DateAxisReplacement_EmptyPlot_UsesFiniteDayWindow()
    {
        using var vm = new LiveChartViewModel(new Grid());
        vm.CreateAxisWithPoints();
        vm.CreateAxisWithTimeStamp();
        await Assert.That(vm.XAxis1.Max - vm.XAxis1.Min).IsEqualTo(1);
    }

    /// <summary>Checks finite, nonzero axis geometry.</summary>
    /// <param name="axis">The axis.</param>
    /// <returns>Whether its range is usable.</returns>
    private static bool IsFinite(IAxis axis) => double.IsFinite(axis.Min) && double.IsFinite(axis.Max) && Math.Abs(axis.Max - axis.Min) > 0;
}
