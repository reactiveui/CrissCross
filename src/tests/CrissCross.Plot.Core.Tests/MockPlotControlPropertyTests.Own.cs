// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MockPlotControl</c>.</summary>
public sealed partial class MockPlotControlPropertyTests
{
    /// <summary>Checks a pressed key is held, and a tapped one is let go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressKeyAndTapKey_HoldOrReleaseTheKey()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Bool, static input =>
        {
            var control = MockPlotControl.Create();
            var key = input ? StandardKeys.Control : StandardKeys.Shift;
            control.PressKey(key);
            var held = control.UserInputProcessor.KeyState.IsPressed([key]);
            control.ReleaseKey(key);
            control.TapKey(key);
            return held && !control.UserInputProcessor.KeyState.IsPressed([key]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
