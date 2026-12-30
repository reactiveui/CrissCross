// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SingleClickResponse</c>.</summary>
public sealed class SingleClickResponsePropertyTests
{
    /// <summary>Checks a <c>SingleClickResponse</c> runs its action once for each click of its button, where the button came up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecuteAndResetStateAndResponseAction_FollowTheModel()
    {
        var checks = ResponseCases.Holds(static steps =>
        {
            var control = UserActionCases.Open();
            List<Pixel> places = [];
            var response = new SingleClickResponse(StandardMouseButtons.Left, (_, pixel) => places.Add(pixel));
            response.ResponseAction(control, control.Center);
            places.Clear();
            return response.MouseButton == StandardMouseButtons.Left && ResponseCases.Clicks(steps, response, control, () => places.Count);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
