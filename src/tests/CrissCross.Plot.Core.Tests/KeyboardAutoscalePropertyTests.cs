// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>KeyboardAutoscale</c>.</summary>
public sealed partial class KeyboardAutoscalePropertyTests
{
    /// <summary>Checks a <c>KeyboardAutoscale</c> brings the data into view for its own key only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecuteAndResetStateAndResponseAction_FollowTheModel()
    {
        var checks = ResponseCases.Holds(static steps =>
        {
            var control = UserActionCases.Open();
            _ = control.Plot.Add.Marker(UserActionCases.Largest + UserActionCases.Largest, 1);
            var response = new KeyboardAutoscale(StandardKeys.A);
            var matches = response.Key == StandardKeys.A && ResponseCases.Presses(
                steps,
                response,
                control,
                (own, _) =>
                {
                    var scaled = control.Plot.Axes.Bottom.Max > UserActionCases.Largest;
                    control.Plot.Axes.SetLimits(0, UserActionCases.Largest, 0, UserActionCases.Largest);
                    control.Refresh();
                    return scaled == own;
                });
            response.ResponseAction(control, control.Center);
            return matches && control.Plot.Axes.Bottom.Max > UserActionCases.Largest;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
