// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using TUnit.Core.Executors;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Property tests for the WinUI part of <see cref="LiveChartViewModel"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class LiveChartViewModelPropertyTests
{
    /// <summary>The most plots given in one run.</summary>
    private const int MostSteps = 10;

    /// <summary>The step that gives the view model no plot.</summary>
    private const int NoPlot = 0;

    /// <summary>The step that gives the view model the plot it already has.</summary>
    private const int SamePlot = 1;

    /// <summary>The step that gives the view model a new plot.</summary>
    private const int NewPlot = 2;

    /// <summary>Checks the view model gives back whichever plot was set last, and tells its listeners only when the plot is another one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WinUiPlot1vm_GivesBackTheNewestPlotAndNotifiesOnlyOfAChange()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[NoPlot, NewPlot].Array[1, MostSteps], static steps =>
        {
            using LiveChartViewModel model = new(new());
            var notified = 0;
            model.PropertyChanged += (_, e) => notified += e.PropertyName == nameof(LiveChartViewModel.WinUiPlot1vm) ? 1 : 0;
            foreach (var step in steps)
            {
                var before = model.WinUiPlot1vm;
                var next = step switch
                {
                    NoPlot => null,
                    SamePlot => before,
                    _ => new WinUiPlot(),
                };
                var expected = notified + (ReferenceEquals(before, next) ? 0 : 1);
                model.WinUiPlot1vm = next;
                if (!ReferenceEquals(model.WinUiPlot1vm, next) || notified != expected)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
