// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.FamilyCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Checker</c>.</summary>
public sealed class CheckerPropertyTests
{
    /// <summary>Checks a hatch makes a pattern for any pair of colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hatches_PaintAPattern()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, SampleHatches.Length - 1], Gen.UInt, Gen.UInt, Drawn.Of), static input =>
        {
            var (which, back, front) = input;
            using var shader = SampleHatches[which].GetShader(Color.FromARGB(back), Color.FromARGB(front), new(0, FamilyCases.Size, FamilyCases.Size, 0));
            return shader is not null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
