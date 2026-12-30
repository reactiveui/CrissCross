// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SingleClickAutoscale</c>.</summary>
public sealed partial class SingleClickAutoscalePropertyTests
{
    /// <summary>Checks the limits come to hold the data again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScale_FitsThePlotUnderThePointer()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Ten, Reach], static input =>
        {
            var control = MockPlotControl.Create();
            _ = control.Plot.Add.Line(0, 0, input, input);
            control.Plot.Axes.SetLimits(Reach * Two, Reach * Three, Reach * Two, Reach * Three);
            _ = control.Plot.GetImage(PictureSide, PictureSide);
            SingleClickAutoscale.AutoScale(control, control.Plot.GetPixel(new((Reach * Two) + Ten, (Reach * Two) + Ten)));
            var limits = control.Plot.Axes.GetLimits();
            return limits.Left <= 0 && limits.Right >= input && limits.Bottom <= 0 && limits.Top >= input && limits.Right < Reach * Two;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
