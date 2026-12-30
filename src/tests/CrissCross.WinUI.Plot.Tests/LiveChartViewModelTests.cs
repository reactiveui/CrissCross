// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TUnit.Core.Executors;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for the WinUI parts of <see cref="LiveChartViewModel"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class LiveChartViewModelTests
{
    /// <summary>The name of the sample series.</summary>
    private const string SeriesName = "Series";

    /// <summary>An axis number that is not the first.</summary>
    private const int SecondAxis = 1;

    /// <summary>Checks a new view model puts a named plot control in its grid, and works without a grid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewViewModel_PutsThePlotInItsGrid()
    {
        Grid grid = new() { Name = "Chart" };
        using LiveChartViewModel model = new(grid);
        using LiveChartViewModel withoutGrid = new(null!);

        await Assert.That(grid.Children.Count).IsEqualTo(1);
        await Assert.That(ReferenceEquals(grid.Children[0], model.WinUiPlot1vm)).IsTrue();
        await Assert.That(model.WinUiPlot1vm!.Name).IsEqualTo("ChartWinUiPlot");
        await Assert.That(withoutGrid.WinUiPlot1vm!.Name).IsEqualTo("WinUiPlot");
        await Assert.That(model.LeftPanelVisibility).IsEqualTo(Visibility.Visible);
        await Assert.That(model.RightPropertyVisibility).IsEqualTo(Visibility.Collapsed);
        await Assert.That(model.Axes.Count).IsGreaterThanOrEqualTo(0);
        await Assert.That(model.YAxisList.Count).IsGreaterThan(0);
    }

    /// <summary>Checks the command of the panel that edits one series hides that panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LinePropCommand_HidesThePanel()
    {
        using LiveChartViewModel model = new(new());
        model.RightPropertyVisibility = Visibility.Visible;

        ((System.Windows.Input.ICommand)model.LinePropCommand).Execute(null);

        await Assert.That(model.RightPropertyVisibility).IsEqualTo(Visibility.Collapsed);
    }

    /// <summary>Checks the content can be cleared with and without a plot control, and the plot stops telling a disposed view model where the pointer is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearContentAndDispose_LetGoOfThePlot()
    {
        LiveChartViewModel model = new(new());
        var plot = model.WinUiPlot1vm!;
        _ = plot.Plot.Add.Scatter(1D, 1D);
        model.ClearContent();
        var cleared = plot.Plot.PlottableList.Count;
        var observedAtFirst = plot.PointerPositionObserver is not null;
        model.Dispose();
        var observedAfterDispose = plot.PointerPositionObserver is not null;

        LiveChartViewModel withoutPlot = new(new());
        withoutPlot.WinUiPlot1vm = null;
        withoutPlot.ClearContent();
        withoutPlot.Dispose();

        await Assert.That(cleared).IsEqualTo(0);
        await Assert.That(observedAtFirst).IsTrue();
        await Assert.That(observedAfterDispose).IsFalse();
        await Assert.That(withoutPlot.WinUiPlot1vm).IsNull();
    }

    /// <summary>Checks an axis number is used as it is, and a stream of axis numbers starts on the first axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedAxisIndex_IsTheNumberOrTheFirstAxis()
    {
        await Assert.That(LiveChartViewModel.FixedAxisIndex(SecondAxis)).IsEqualTo(SecondAxis);
        await Assert.That(LiveChartViewModel.FixedAxisIndex(Observable.Empty<int>())).IsEqualTo(0);
    }

    /// <summary>Checks a fixed axis number that is not an axis is refused, and a stream of numbers is not checked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckFixedAxis_RefusesAnAxisThatIsNotThere()
    {
        using LiveChartViewModel model = new(new());
        var axes = model.YAxisList;

        LiveChartViewModel.CheckFixedAxis(0, axes);
        LiveChartViewModel.CheckFixedAxis(Observable.Empty<int>(), axes);

        await Assert.That(() => LiveChartViewModel.CheckFixedAxis(axes.Count, axes)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks what a series factory makes must be a series with a plot item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequirePlotItem_RefusesWhatCannotBeDrawn()
    {
        await Assert.That(static () => LiveChartViewModel.RequirePlotItem(null, SeriesName)).Throws<ArgumentNullException>();
        await Assert.That(static () => LiveChartViewModel.RequirePlotItem(SeriesName, SeriesName)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the action that fits the axes can be made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleAll_MakesTheFittingAction() =>
        await Assert.That(LiveChartViewModel.AutoScaleAll()).IsNotNull();
}
