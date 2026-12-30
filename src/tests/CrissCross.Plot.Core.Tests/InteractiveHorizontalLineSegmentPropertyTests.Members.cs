// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveHorizontalLineSegment</c>.</summary>
public sealed partial class InteractiveHorizontalLineSegmentPropertyTests
{
    /// <summary>Checks each way of adding the item paints something when <c>Render</c> alone is run, and the same each time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Render_PaintsTheItem() =>
        await Assert.That(RenderActionChecks.Paints<CrissCross.Plot.Plottables.Interactive.InteractiveHorizontalLineSegment>(static (item, pack) => item.Render(pack))).IsGreaterThan(0);
}
