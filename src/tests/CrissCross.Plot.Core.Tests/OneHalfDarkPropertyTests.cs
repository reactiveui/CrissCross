// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OneHalfDark</c>.</summary>
public sealed class OneHalfDarkPropertyTests
{
    /// <summary>Checks the <c>Palettes.OneHalfDark</c> palette hands out its colors in order and starts again after the last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColor_CyclesThroughColors()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, int.MaxValue - byte.MaxValue], static index =>
            ColorSetChecks.Cycles(new Palettes.OneHalfDark(), new Palettes.OneHalfDark(), index));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
