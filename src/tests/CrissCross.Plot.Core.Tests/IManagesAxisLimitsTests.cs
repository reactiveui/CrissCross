// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.PlottableDrawingCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>IManagesAxisLimits</c>.</summary>
public sealed class IManagesAxisLimitsTests
{
    /// <summary>Checks an item shows, and that hiding it leaves the same picture as removing it.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [MethodDataSource(typeof(PlottableDrawingCases), nameof(PlottableDrawingCases.GetNames))]
    public async Task Item_ShowsUntilHidden(string name)
    {
        var add = PlottableCatalogue.Items[name][0];
        var shown = PlottableDrawingCases.Draw(add, static (_, _) => { });
        var hidden = PlottableDrawingCases.Draw(add, static (_, item) => item.IsVisible = false);
        var removed = PlottableDrawingCases.Draw(add, ReplaceWithHiddenLine);

        await Assert.That(shown.AsSpan().SequenceEqual(removed)).IsFalse();
        await Assert.That(hidden.AsSpan().SequenceEqual(removed)).IsTrue();
    }

    /// <summary>Checks each way to add an item gives the same picture.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [MethodDataSource(typeof(PlottableDrawingCases), nameof(PlottableDrawingCases.GetNames))]
    public async Task EveryOverload_DrawsTheSamePicture(string name)
    {
        var ways = PlottableCatalogue.Items[name];
        var expected = PlottableDrawingCases.Draw(ways[0], static (_, _) => { });

        for (var index = 1; index < ways.Length; index++)
        {
            var picture = PlottableDrawingCases.Draw(ways[index], static (_, _) => { });
            await Assert.That(picture.AsSpan().SequenceEqual(expected)).IsTrue().Because($"way {index} to add {name} should match the first");
        }
    }
}
