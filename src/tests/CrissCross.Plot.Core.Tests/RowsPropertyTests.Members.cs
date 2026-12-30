// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Rows</c>.</summary>
public sealed class RowsPropertyTests
{
    /// <summary>Checks plots take equal bands, one under another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSubplotRectangles_StackEqualBands()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, 8], static input =>
        {
            var plots = new SubplotCollection();
            for (var i = 0; i < input; i++)
            {
                plots.Add(new());
            }

            var cells = new MultiplotLayouts.Rows().GetSubplotRectangles(plots, new(0, PictureSide, PictureSide, 0));
            var height = (float)PictureSide / input;
            var right = cells.Length == input;
            for (var i = 0; right && i < cells.Length; i++)
            {
                right = Math.Abs(cells[i].Top - (i * height)) < OneHalf && Math.Abs(cells[i].Height - height) < OneHalf && Exactly.Same(cells[i].Left, 0)
                    && Exactly.Same(cells[i].Width, PictureSide);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
