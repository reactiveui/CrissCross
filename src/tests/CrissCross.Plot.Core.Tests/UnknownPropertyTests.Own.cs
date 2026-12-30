// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Unknown</c>.</summary>
public sealed class UnknownPropertyTests
{
    /// <summary>Checks an unknown action keeps what it was told, reads no description as empty, and moves nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeviceDescriptionAndDateTime_DescribeTheAction()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, Six], Gen.Bool, static (device, described) => new UnknownCase(device, described)), static input =>
        {
            var control = MockPlotControl.Create();
            var before = control.Plot.Axes.GetLimits();
            var action = new Unknown(input.Device, input.Described ? input.Device : null);
            var stamped = action.DateTime;
            control.UserInputProcessor.Process(action);
            var kept = action.Device == input.Device && action.Description == (input.Described ? input.Device : string.Empty);
            action.DateTime = stamped.AddDays(1);
            return kept && action.DateTime == stamped.AddDays(1) && control.Plot.Axes.GetLimits().Equals(before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A device and whether it is described.</summary>
    /// <param name="Device">The device.</param>
    /// <param name="Described">Whether it is described.</param>
    private readonly record struct UnknownCase(string Device, bool Described);
}
