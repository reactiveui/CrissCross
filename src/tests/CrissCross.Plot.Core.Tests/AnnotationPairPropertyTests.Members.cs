// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AnnotationPair</c>.</summary>
public sealed class AnnotationPairPropertyTests
{
    /// <summary>Checks two pairs of notes are equal exactly when they hold the same notes in the same places.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Line1AndLine2_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static input =>
        {
            using var plot = new Plot();
            var first = plot.Add.Annotation("a");
            var second = input ? first : plot.Add.Annotation("b");
            var item = new AnnotationPair(first, second);
            return item == new AnnotationPair(first, second) && ReferenceEquals(item.Line1, first) && ReferenceEquals(item.Line2, second)
                && (item == new AnnotationPair(second, first)) == input;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
