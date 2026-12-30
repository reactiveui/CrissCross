// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ArrowShapeExtensions</c>.</summary>
public sealed class ArrowShapeExtensionsPropertyTests
{
    /// <summary>Checks each shape makes an arrow of its name, and an unknown shape is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateShape_MakesTheNamedShape()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Two, 12], static input =>
        {
            var shape = (ArrowShape)input;
            return Enum.IsDefined(shape)
                ? string.Equals(shape.CreateShape().ToString()!.Split('.')[^1], shape.ToString(), StringComparison.Ordinal)
                : Refuses<ArgumentOutOfRangeException>(() => _ = shape.CreateShape());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
