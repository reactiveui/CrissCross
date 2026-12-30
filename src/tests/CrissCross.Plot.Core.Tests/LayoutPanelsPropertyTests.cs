// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the panels around the data area over generated panels.</summary>
public sealed partial class LayoutPanelsPropertyTests
{
    /// <summary>Verifies each panel starts where the earlier panels of its edge end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOffsets_StacksThePanelsOfEachEdge()
    {
        var inputs = Gen.Select(Gen.Int[0, 3], Gen.Int[0, 100], Drawn.Of).Array[0, 8];

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            using var plot = new Plot();
            var panels = new IPanel[input.Length];
            Dictionary<IPanel, float> sizes = new();
            for (var index = 0; index < input.Length; index++)
            {
                panels[index] = (Edge)input[index].First switch
                {
                    Edge.Left => plot.Axes.AddLeftAxis(),
                    Edge.Right => plot.Axes.AddRightAxis(),
                    Edge.Bottom => plot.Axes.AddBottomAxis(),
                    _ => plot.Axes.AddTopAxis(),
                };
                sizes[panels[index]] = input[index].Second;
            }

            var offsets = LayoutPanels.GetOffsets(panels, sizes);

            for (var index = 0; index < panels.Length; index++)
            {
                var expected = 0F;
                for (var earlier = 0; earlier < index; earlier++)
                {
                    expected += panels[earlier].Edge == panels[index].Edge ? sizes[panels[earlier]] : 0;
                }

                if (offsets[panels[index]].CompareTo(expected) != 0)
                {
                    return false;
                }
            }

            return offsets.Count == panels.Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Verifies a measured size stays inside the limits of its panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_AnyLimits_StaysInside()
    {
        var inputs = Gen.Select(Gen.Int[0, 100], Gen.Int[0, 100], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            IPanel panel = plot.Axes.Left;
            panel.MinimumSize = input.First;
            panel.MaximumSize = input.First + input.Second;

            var size = LayoutPanels.Measure([panel], paint)[panel];

            return size >= panel.MinimumSize && size <= panel.MaximumSize;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
