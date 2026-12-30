// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Annotation</c>.</summary>
public sealed partial class AnnotationPropertyTests
{
    /// <summary>Checks a note kept to the top half is drawn elsewhere than one kept to the bottom half.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FractionRect_PlacesTheNoteInItsPartOfTheData()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.String[Gen.Char['a', 'z'], 1, Five], static input =>
        {
            using var plot = new Plot();
            var note = plot.Add.Annotation(input);
            note.FractionRect = FractionRect.Row(0, Two);
            var top = OwnCases.Bytes(plot);
            note.FractionRect = FractionRect.Row(1, Two);
            var bottom = OwnCases.Bytes(plot);
            return !top.AsSpan().SequenceEqual(bottom) && note.FractionRect == FractionRect.Row(1, Two);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
