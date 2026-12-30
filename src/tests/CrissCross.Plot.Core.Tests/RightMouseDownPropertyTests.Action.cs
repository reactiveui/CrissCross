// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RightMouseDown</c>.</summary>
public sealed class RightMouseDownPropertyTests
{
    /// <summary>Checks <c>RightMouseDown</c> says which button did what, where and when.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_DescribeTheAction()
    {
        var checks = PropertyCheck.Holds(UserActionInputs.Clicks, static click =>
        {
            RightMouseDown action = new(click.Pixel);
            var made = action.DateTime;
            action.DateTime = click.When;
            return action.Pixel == click.Pixel
                && action.Button == StandardMouseButtons.Right
                && action.IsPressed
                && action.Device == $"mouse button {StandardMouseButtons.Right}"
                && action.Description == $"mouse button {StandardMouseButtons.Right} pressed"
                && made != default
                && action.DateTime == click.When;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
