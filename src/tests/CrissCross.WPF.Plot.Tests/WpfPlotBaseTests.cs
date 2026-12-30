// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp.Views.WPF;
using TUnit.Core.Executors;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Plot;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Verifies WPF plot control ownership and template lifecycle.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed partial class WpfPlotBaseTests
{
    /// <summary>The available test layout dimension.</summary>
    private const int LayoutSize = 100;

    /// <summary>Verifies resetting to the current plot does not dispose its data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_CurrentPlot_PreservesPlottables()
    {
        var control = new WpfPlot();
        var plot = control.Plot;
        var signal = plot.Add.Signal([1]);

        control.Reset(plot);

        await Assert.That(control.Plot).IsSameReferenceAs(plot);
        await Assert.That(plot.PlottableList.Count).IsEqualTo(1);
        await Assert.That(plot.PlottableList[0]).IsSameReferenceAs(signal);
        await Assert.That(control.Multiplot.Subplots.GetPlot(0)).IsSameReferenceAs(plot);
        plot.Dispose();
    }

    /// <summary>Verifies reset installs a replacement plot in the control and multiplot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_ReplacementPlot_UpdatesControlAndMultiplot()
    {
        var control = new WpfPlot();
        var previous = control.Plot;
        _ = previous.Add.Signal([1]);
        using var replacement = new CrissCross.Plot.Plot();

        control.Reset(replacement);

        await Assert.That(control.Plot).IsSameReferenceAs(replacement);
        await Assert.That(replacement.PlotControl).IsSameReferenceAs(control);
        await Assert.That(control.Multiplot.Subplots.GetPlot(0)).IsSameReferenceAs(replacement);
        await Assert.That(previous.PlottableList.Count).IsEqualTo(0);
    }

    /// <summary>Verifies the default template provides the software rendering element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTemplate_DefaultSoftwareTemplate_ProvidesRenderingElement()
    {
        var control = new WpfPlot();
        control.BeginInit();
        control.EndInit();
        control.Measure(new(LayoutSize, LayoutSize));
        _ = control.ApplyTemplate();
        await Assert.That(control.Template.FindName(RenderPartName, control)).IsTypeOf<SKElement>();
        control.Plot.Dispose();
    }
}
