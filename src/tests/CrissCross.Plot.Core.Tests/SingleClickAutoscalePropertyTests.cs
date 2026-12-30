// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SingleClickAutoscale</c>.</summary>
public sealed partial class SingleClickAutoscalePropertyTests
{
    /// <summary>Checks a <c>SingleClickAutoscale</c> brings the data into view on each click of its button, and only then.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecuteAndResetStateAndResponseAction_FollowTheModel()
    {
        var checks = ResponseCases.Holds(static steps =>
        {
            var control = UserActionCases.Open();
            _ = control.Plot.Add.Marker(UserActionCases.Largest + UserActionCases.Largest, 1);
            var response = new SingleClickAutoscale(StandardMouseButtons.Middle);
            var scaled = 0;
            var matches = response.MouseButton == StandardMouseButtons.Middle && ResponseCases.Clicks(
                steps,
                response,
                control,
                () =>
                {
                    if (control.Plot.Axes.Bottom.Max > UserActionCases.Largest)
                    {
                        scaled++;
                        control.Plot.Axes.SetLimits(0, UserActionCases.Largest, 0, UserActionCases.Largest);
                        control.Refresh();
                    }

                    return scaled;
                });
            response.ResponseAction(control, control.Center);
            return matches && control.Plot.Axes.Bottom.Max > UserActionCases.Largest;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
