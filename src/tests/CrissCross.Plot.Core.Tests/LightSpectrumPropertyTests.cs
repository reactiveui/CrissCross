// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LightSpectrum</c>.</summary>
public sealed class LightSpectrumPropertyTests
{
    /// <summary>Checks the <c>Palettes.LightSpectrum</c> palette hands out its colors in order and starts again after the last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColor_CyclesThroughColors()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, int.MaxValue - byte.MaxValue], static index =>
            ColorSetChecks.Cycles(new Palettes.LightSpectrum(), new Palettes.LightSpectrum(), index));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
