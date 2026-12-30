// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MiddleMouseUp</c>.</summary>
public sealed class MiddleMouseUpPropertyTests
{
    /// <summary>Checks <c>MiddleMouseUp</c> says which button did what, where and when.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_DescribeTheAction()
    {
        var checks = PropertyCheck.Holds(UserActionInputs.Clicks, static click =>
        {
            MiddleMouseUp action = new(click.Pixel);
            var made = action.DateTime;
            action.DateTime = click.When;
            return action.Pixel == click.Pixel
                && action.Button == StandardMouseButtons.Middle
                && !action.IsPressed
                && action.Device == $"mouse button {StandardMouseButtons.Middle}"
                && action.Description == $"mouse button {StandardMouseButtons.Middle} released"
                && made != default
                && action.DateTime == click.When;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
