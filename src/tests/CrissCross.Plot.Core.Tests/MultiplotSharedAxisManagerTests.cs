// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks linking plots.</summary>
public sealed class MultiplotSharedAxisManagerTests
{
    /// <summary>Checks the plots are copied and each forgets its last render.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Link_CopiesThePlotsAndForgetsTheirRender()
    {
        using var first = new Plot();
        using var second = new Plot();
        first.RenderInMemory();
        second.RenderInMemory();
        List<Plot> plots = [first, second];

        var linked = MultiplotSharedAxisManager.Link(plots);
        plots.Clear();

        await Assert.That(linked[0]).IsSameReferenceAs(first);
        await Assert.That(linked[^1]).IsSameReferenceAs(second);
        await Assert.That(first.LastRender.Count).IsEqualTo(0);
        await Assert.That(second.LastRender.Count).IsEqualTo(0);
    }
}
