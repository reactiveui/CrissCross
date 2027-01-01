// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="VectorGroups"/>.</summary>
public sealed class VectorGroupsPropertyTests
{
    /// <summary>The most vectors.</summary>
    private const int Most = 40;

    /// <summary>The longest vector, which is few enough lengths for colors to repeat.</summary>
    private const int Longest = 6;

    /// <summary>Checks every vector is in the group of its color, in the order given, however often the groups are filled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrange_KeepsTheOrderInsideEachColor()
    {
        var lengths = Gen.Int[0, Longest].Array[0, Most];
        var checks = PropertyCheck.Holds(Gen.Select(lengths, lengths, Drawn.Of), static input =>
        {
            var (first, second) = input;
            VectorGroups groups = new([], []);
            return IsArranged(groups, first) && IsArranged(groups, second);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Arranges vectors and checks the groups.</summary>
    /// <param name="groups">The groups to fill.</param>
    /// <param name="lengths">The length of each vector.</param>
    /// <returns>Whether the groups are right.</returns>
    private static bool IsArranged(VectorGroups groups, int[] lengths)
    {
        Colormaps.Viridis colormap = new();
        Range magnitudes = new(0, Longest);
        var vectors = new RootedPixelVector[lengths.Length];
        List<Color> colors = [];
        for (var index = 0; index < vectors.Length; index++)
        {
            vectors[index] = new(new(index, 0), new(lengths[index], 0));
            var color = colormap.GetColor(lengths[index], magnitudes);
            if (!colors.Contains(color))
            {
                colors.Add(color);
            }
        }

        var arranged = new RootedPixelVector[vectors.Length];
        VectorGroups.Arrange(groups, vectors, magnitudes, colormap, arranged);

        List<RootedPixelVector> expected = [];
        for (var place = 0; place < colors.Count; place++)
        {
            var start = expected.Count;
            expected.AddRange(Array.FindAll(vectors, vector => colormap.GetColor(vector.Magnitude, magnitudes) == colors[place]));
            if (groups.Groups[place] != new VectorGroup(colors[place], start, expected.Count - start))
            {
                return false;
            }
        }

        return groups.Groups.Count == colors.Count && arranged.AsSpan().SequenceEqual(expected.ToArray());
    }
}
