// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="UserInputState"/> through the processor that holds it.</summary>
public sealed class UserInputStatePropertyTests
{
    /// <summary>The furthest the pointer goes.</summary>
    private const int Reach = 200;

    /// <summary>The most actions.</summary>
    private const int Most = 8;

    /// <summary>Checks a reset releases whichever response had the input.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_LetsEveryResponseSeeInputAgain()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, Reach].Array[1, Most], static run =>
        {
            var control = MockPlotControl.Create();
            control.Plot.RenderInMemory();
            var processor = control.UserInputProcessor;
            var state = new UserInputState(null);
            foreach (var at in run)
            {
                processor.Process(new LeftMouseDown(new(at, at)));
                processor.Process(new MouseMove(new(Reach - at, at)));
            }

            processor.Reset();
            var keys = control.Plot.Axes.GetLimits();
            processor.Process(new KeyDown(StandardKeys.Right));
            return state.Primary is null && control.Plot.Axes.GetLimits() != keys;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
