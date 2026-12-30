// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks <see cref="PlotControlOperations"/> over generated input.</summary>
public sealed class PlotControlOperationsPropertyTests
{
    /// <summary>The most replacements in one case.</summary>
    private const int LongestSequence = 12;

    /// <summary>The number of cases tried, each of which builds several plots.</summary>
    private const int Cases = 50;

    /// <summary>Checks the control always shows the last plot given, alone, whether or not it was already shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplacePlot_FollowsTheLastPlotGiven()
    {
        static void Check() => Gen.Bool.Array[0, LongestSequence].Sample(
            static replacements =>
            {
                using RecordingPlotControl control = new();
                foreach (var takesAnother in replacements)
                {
                    var given = takesAnother ? new PlotModel() : control.Plot;
                    PlotControlOperations.ReplacePlot(control, control.Multiplot, control.Plot, given, static (target, next) => target.Plot = next);
                    var shown = control.Multiplot.GetPlots();
                    if (!ReferenceEquals(control.Plot, given)
                        || (takesAnother && !ReferenceEquals(given.PlotControl, control))
                        || shown.Length != 1
                        || !ReferenceEquals(shown[0], given))
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: Cases);

        await Assert.That(Check).ThrowsNothing();
    }
}
