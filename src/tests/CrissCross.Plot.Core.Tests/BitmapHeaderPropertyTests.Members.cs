// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.IO;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BitmapHeader</c>.</summary>
public sealed partial class BitmapHeaderPropertyTests
{
    /// <summary>Checks headers of the same size are equal and hash alike, and other sizes are not equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCode_AgreesWithEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Reach], Gen.Int[1, Reach], static (a, b) => new PixelSize(a, b)), static input =>
        {
            var header = new BitmapHeader((int)input.Width, (int)input.Height);
            var same = new BitmapHeader((int)input.Width, (int)input.Height);
            return same == header && same.GetHashCode() == header.GetHashCode() && header != new BitmapHeader((int)input.Width + 1, (int)input.Height);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
