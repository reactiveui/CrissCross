// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Buffers;

namespace CrissCross.Plot.Plottables;

/// <summary>Vectors arranged by color, so that each color is drawn once. A plot keeps one and fills it again for every drawing.</summary>
/// <param name="Places">The place of each color among the groups.</param>
/// <param name="Groups">The groups, in the order their colors were first seen.</param>
internal sealed record VectorGroups(Dictionary<Color, int> Places, List<VectorGroup> Groups)
{
    /// <summary>Puts vectors of the same color together, and keeps their order apart from that.</summary>
    /// <param name="groups">Receives the groups. What it held is forgotten.</param>
    /// <param name="vectors">The vectors.</param>
    /// <param name="magnitudes">The lengths that the color map covers.</param>
    /// <param name="colormap">The color map.</param>
    /// <param name="arranged">Receives the vectors, and is as long as they are.</param>
    internal static void Arrange(VectorGroups groups, ReadOnlySpan<RootedPixelVector> vectors, Range magnitudes, IColormap colormap, Span<RootedPixelVector> arranged)
    {
        groups.Places.Clear();
        groups.Groups.Clear();
        var chosen = ArrayPool<int>.Shared.Rent(vectors.Length);
        for (var index = 0; index < vectors.Length; index++)
        {
            var color = colormap.GetColor(vectors[index].Magnitude, magnitudes);
            if (!groups.Places.TryGetValue(color, out var place))
            {
                place = groups.Groups.Count;
                groups.Places.Add(color, place);
                groups.Groups.Add(new(color, 0, 0));
            }

            chosen[index] = place;
            groups.Groups[place] = Longer(groups.Groups[place]);
        }

        var start = 0;
        for (var place = 0; place < groups.Groups.Count; place++)
        {
            var counted = groups.Groups[place];
            groups.Groups[place] = new(counted.Color, start, 0);
            start += counted.Count;
        }

        for (var index = 0; index < vectors.Length; index++)
        {
            var group = groups.Groups[chosen[index]];
            arranged[group.Start + group.Count] = vectors[index];
            groups.Groups[chosen[index]] = Longer(group);
        }

        ArrayPool<int>.Shared.Return(chosen);
    }

    /// <summary>Adds one vector to a group.</summary>
    /// <param name="group">The group.</param>
    /// <returns>The longer group.</returns>
    private static VectorGroup Longer(VectorGroup group) => group with { Count = group.Count + 1 };
}
