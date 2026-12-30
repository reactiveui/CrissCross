// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="PointerPositionState"/> through the key response that holds it.</summary>
public sealed class PointerPositionStatePropertyTests
{
    /// <summary>The furthest the pointer goes.</summary>
    private const int Reach = 500;

    /// <summary>The most moves.</summary>
    private const int Most = 6;

    /// <summary>Checks a key press is given the place of the last move.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeyPress_IsGivenTheLastPlaceSeen()
    {
        var at = Gen.Int[0, Reach];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(at, at, Drawn.Of).Array[1, Most], static run =>
        {
            var control = MockPlotControl.Create();
            var seen = new PointerPositionState(Pixel.Zero);
            var given = Pixel.NaN;
            var response = new KeyPressResponse(StandardKeys.A, (_, pixel) => given = pixel);
            KeyboardState keys = new();
            return Array.TrueForAll(run, move =>
            {
                seen = seen with { Position = new(move.First, move.Second) };
                _ = response.Execute(control, new MouseMove(seen.Position), keys);
                _ = response.Execute(control, new KeyDown(StandardKeys.A), keys);
                return given == seen.Position;
            });
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
