// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Colormaps;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Reversed</c>.</summary>
public sealed class ReversedPropertyTests
{
    /// <summary>Checks every color map gives its end colors for positions beyond its ends, and nothing for no position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colormaps_HoldTheirEnds_ShapeCatalogue()
    {
        var maps = Colormap.GetColormaps();
        var inputs = Gen.Select(Gen.Int[0, maps.Length - 1], Gen.Double[0, ShapeCatalogueCases.Positions], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, input =>
        {
            var (index, beyond) = input;
            var map = maps[index];
            var reversed = new Reversed(map);
            var inverted = new Inverted(map);
            var turned = new InvertedHue(map);
            var share = beyond / ShapeCatalogueCases.Positions;
            return map.GetColor(-beyond) == map.GetColor(0)
                && map.GetColor(1 + beyond) == map.GetColor(1)
                && reversed.GetColor(share) == map.GetColor(1 - share)
                && inverted.GetColor(share) == map.GetColor(share).Inverted()
                && turned.GetColor(share) == map.GetColor(share).InvertedHue()
                && reversed.Name.Length > 0 && inverted.Name.Length > 0 && turned.Name.Length > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);

        var names = new HashSet<string>(Array.ConvertAll(maps, static map => map.Name), StringComparer.Ordinal);
        await Assert.That(names.Count).IsEqualTo(maps.Length);
    }
}
