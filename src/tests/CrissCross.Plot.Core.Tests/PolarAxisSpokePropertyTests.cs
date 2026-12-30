// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks where the label of a spoke goes.</summary>
public sealed partial class PolarAxisSpokePropertyTests
{
    /// <summary>The largest length and percentage.</summary>
    private const int Maximum = 100;

    /// <summary>The rounding allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Checks the label sits past the spoke by the padding share of its length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelLength_AddsTheShareToTheLength()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Maximum], Gen.Int[0, Maximum], Drawn.Of), static input =>
        {
            var (length, percent) = input;
            PolarAxisSpoke spoke = new(Angle.FromDegrees(0), length) { LabelPaddingFraction = percent / (double)Maximum };
            return Math.Abs(spoke.LabelLength - (length + (length * percent / (double)Maximum))) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
