// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SingleClickContextMenu</c>.</summary>
public sealed class SingleClickContextMenuPropertyTests
{
    /// <summary>Checks a <c>SingleClickContextMenu</c> opens the context menu once for each click of its button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecuteAndResetStateAndResponseAction_FollowTheModel()
    {
        var checks = ResponseCases.Holds(static steps =>
        {
            var control = UserActionCases.Open();
            var response = new SingleClickContextMenu(StandardMouseButtons.Middle);
            var matches = response.MouseButton == StandardMouseButtons.Middle && ResponseCases.Clicks(steps, response, control, () => control.ContextMenuLaunchCount);
            var before = control.ContextMenuLaunchCount;
            response.ResponseAction(control, control.Center);
            SingleClickContextMenu.LaunchContextMenu(control, control.Center);
            return matches && control.ContextMenuLaunchCount == before + 1 + 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
