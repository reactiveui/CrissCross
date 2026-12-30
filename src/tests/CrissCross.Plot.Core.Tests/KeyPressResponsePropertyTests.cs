// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>KeyPressResponse</c>.</summary>
public sealed class KeyPressResponsePropertyTests
{
    /// <summary>Checks a <c>KeyPressResponse</c> runs its action for its own key, where the pointer last moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecuteAndResetStateAndResponseAction_FollowTheModel()
    {
        var checks = ResponseCases.Holds(static steps =>
        {
            var control = UserActionCases.Open();
            List<Pixel> places = [];
            var response = new KeyPressResponse(StandardKeys.A, (_, pixel) => places.Add(pixel));
            var expected = 0;
            var matches = response.Key == StandardKeys.A && ResponseCases.Presses(
                steps,
                response,
                control,
                (own, last) =>
                {
                    expected += own ? 1 : 0;
                    return places.Count == expected && (!own || places[^1] == last);
                });
            response.ResponseAction(control, control.Center);
            return matches && places.Count == expected + 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
