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

/// <summary>Checks the rules of user actions over generated pointer places.</summary>
public sealed partial class ResponseRulesPropertyTests
{
    /// <summary>Verifies a key press runs its command at the last place of the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeyPress_RunsAtTheLastPointerPlace()
    {
        var coordinate = Gen.Int[-1000, 1000];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(coordinate, coordinate, Drawn.Of), static input =>
        {
            var control = MockPlotControl.Create();
            PointerPositionState state = new(Pixel.NaN);
            List<Pixel> places = [];
            Pixel place = new(input.First, input.Second);
            Key key = new("a");
            Action<IPlotControl, Pixel> action = (_, pixel) => places.Add(pixel);

            var moved = ResponseRules.KeyPress(ref state, key, action, control, new MouseMove(place));
            var pressed = ResponseRules.KeyPress(ref state, key, action, control, new KeyDown(key));

            return !moved.RefreshNeeded && pressed.RefreshNeeded && places.Count == 1 && places[0] == place;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
