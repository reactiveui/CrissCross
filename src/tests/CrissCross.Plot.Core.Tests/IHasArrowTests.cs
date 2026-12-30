// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnItemCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>IHasArrow</c>.</summary>
public sealed class IHasArrowTests
{
    /// <summary>Checks a wider line covers more pixels.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnItemCases), nameof(DrawnItemCases.Names))]
    public async Task WiderLines_CoverMore(string name)
    {
        var item = DrawnItems.Find(name);
        using var first = Picture.Blank();
        using var second = Picture.Blank();
        var drawn = item.Add(first, 0, 0, DrawnItemCases.Ink, Thin);
        if (!(item.HasWidth ?? drawn is IHasLine or IHasArrow))
        {
            return;
        }

        _ = item.Add(second, 0, 0, DrawnItemCases.Ink, DrawnItemCases.Thick);
        var thick = Picture.Of(second).Find(DrawnItemCases.Ink).First;
        await Assert.That(thick).IsGreaterThan(Picture.Of(first).Find(DrawnItemCases.Ink).First);
    }
}
