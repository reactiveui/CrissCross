// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnStyleCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>LinePattern</c>.</summary>
public sealed class LinePatternTests
{
    /// <summary>Checks a line with gaps covers less than a solid one over the same length.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnStyleCases), nameof(DrawnStyleCases.Gapped))]
    public async Task Patterns_LeaveGaps(LinePattern pattern)
    {
        using var solid = Picture.Blank();
        using var gapped = Picture.Blank();
        _ = solid.Add.HorizontalLine(0, DrawnStyleCases.Thick, DrawnStyleCases.Ink);
        _ = gapped.Add.HorizontalLine(0, DrawnStyleCases.Thick, DrawnStyleCases.Ink, pattern);
        var whole = Picture.Of(solid).Find(DrawnStyleCases.Ink);
        var parts = Picture.Of(gapped).Find(DrawnStyleCases.Ink);
        await Assert.That(parts.First).IsGreaterThan(0);
        await Assert.That(parts.First).IsLessThan(whole.First);
    }
}
