// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Striped</c>.</summary>
public sealed partial class StripedPropertyTests
{
    /// <summary>Checks the pattern is made of the hatch color on the background color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetShader_PaintsBothColors()
    {
        var checks = PropertyCheck.HoldsForSlowRule(ShapeChecks.Lines, static input =>
            ShapeChecks.ShowsBothColors(new CrissCross.Plot.Hatches.Striped().GetShader));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
