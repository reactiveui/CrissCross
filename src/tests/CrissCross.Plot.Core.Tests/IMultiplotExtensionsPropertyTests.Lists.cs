// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IMultiplotExtensions</c>.</summary>
public sealed partial class IMultiplotExtensionsPropertyTests
{
    /// <summary>Checks the plots follow a list through adding and removing, and a reset leaves one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddPlotCountGetPlotRemovePlotAndReset_KeepTheListOfPlots()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Six].Array[0, Ten], static input =>
        {
            var multiplot = new Multiplot();
            multiplot.AddPlots(0);
            var model = new List<Plot>();
            var right = true;
            foreach (var step in input)
            {
                if (step < Four || model.Count == 0)
                {
                    model.Add(multiplot.AddPlot());
                }
                else
                {
                    var doomed = model[step % model.Count];
                    multiplot.RemovePlot(doomed);
                    _ = model.Remove(doomed);
                }

                right &= multiplot.Count() == model.Count;
            }

            for (var i = 0; right && i < model.Count; i++)
            {
                right = ReferenceEquals(multiplot.GetPlot(i), model[i]);
            }

            multiplot.Reset();
            right &= multiplot.Count() == 1;
            using var only = new Plot();
            multiplot.Reset(only);
            return right && multiplot.Count() == 1 && ReferenceEquals(multiplot.GetPlot(0), only);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
