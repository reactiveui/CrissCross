// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Gives the shared chart tests one name for the plot control of the WPF chart.</summary>
internal static class ChartControlExtensions
{
    /// <summary>Adds the plot control to a chart's view model.</summary>
    /// <param name="model">The view model.</param>
    extension(LiveChartViewModel model)
    {
        /// <summary>Gets the control that draws the chart.</summary>
        internal PlotControl Control => model.WpfPlot1vm!;
    }
}
