// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>KeyDown</c>.</summary>
public sealed class KeyDownPropertyTests
{
    /// <summary>Checks <c>KeyDown</c> names its key and when it happened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_DescribeTheAction()
    {
        var checks = PropertyCheck.Holds(UserActionInputs.Keys, static input =>
        {
            KeyDown action = new(input.Key);
            var made = action.DateTime;
            action.DateTime = input.When;
            return action.Key == input.Key
                && action.Device == $"key {input.Key.Name}"
                && action.Description == $"key {input.Key.Name} pressed"
                && made != default
                && action.DateTime == input.When;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
