// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="PlotControlOperations"/>.</summary>
public sealed class PlotControlOperationsTests
{
    /// <summary>Verifies that another plot replaces the current one in the control and its layout.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplacePlot_WithAnotherPlot_GivesItTheControlAndTheLayout()
    {
        using RecordingPlotControl control = new();
        using var next = new PlotModel();

        control.Reset(next);

        await Assert.That(control.Plot).IsSameReferenceAs(next);
        await Assert.That(next.PlotControl).IsSameReferenceAs(control);
        await Assert.That(control.Multiplot.GetPlots()).HasSingleItem();
        await Assert.That(control.Multiplot.GetPlots()[0]).IsSameReferenceAs(next);
    }

    /// <summary>Verifies that giving the current plot again changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplacePlot_WithTheCurrentPlot_ChangesNothing()
    {
        using RecordingPlotControl control = new();
        var current = control.Plot;
        var layout = control.Multiplot.GetPlots();

        control.Reset(current);

        await Assert.That(control.Plot).IsSameReferenceAs(current);
        await Assert.That(control.Multiplot.GetPlots()).IsEquivalentTo(layout);
    }

    /// <summary>Verifies that a missing argument is refused and the plot is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplacePlot_WithAMissingArgument_Throws()
    {
        using RecordingPlotControl control = new();
        var current = control.Plot;
        Action<RecordingPlotControl, PlotModel> assign = static (_, _) => throw new InvalidOperationException("No plot is assigned.");

        await Assert.That(() => PlotControlOperations.ReplacePlot(null!, control.Multiplot, current, current, assign)).Throws<ArgumentNullException>();
        await Assert.That(() => PlotControlOperations.ReplacePlot(control, null!, current, current, assign)).Throws<ArgumentNullException>();
        await Assert.That(() => PlotControlOperations.ReplacePlot(control, control.Multiplot, null!, current, assign)).Throws<ArgumentNullException>();
        await Assert.That(() => PlotControlOperations.ReplacePlot(control, control.Multiplot, current, null!, assign)).Throws<ArgumentNullException>();
        await Assert.That(() => PlotControlOperations.ReplacePlot(control, control.Multiplot, current, current, null!)).Throws<ArgumentNullException>();
        await Assert.That(control.Plot).IsSameReferenceAs(current);
    }
}
