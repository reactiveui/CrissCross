// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="AppBarPresses"/>.</summary>
public sealed class AppBarPressesTests
{
    /// <summary>Checks what each press does.</summary>
    /// <param name="overBar">Whether the press is over the bar.</param>
    /// <param name="shown">Whether the bar is shown.</param>
    /// <param name="sticky">Whether the bar is pinned.</param>
    /// <param name="rightButton">Whether the right button was pressed.</param>
    /// <param name="expected">What the bar is asked to do.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, false, false, true, null)]
    [Arguments(true, true, false, false, null)]
    [Arguments(false, false, false, true, true)]
    [Arguments(false, false, false, false, null)]
    [Arguments(false, true, false, false, false)]
    [Arguments(false, true, true, false, null)]
    [Arguments(false, true, false, true, null)]
    public async Task Decide_ShowsOnARightPressAndHidesOnAnOutsidePress(bool overBar, bool shown, bool sticky, bool rightButton, bool? expected) =>
        await Assert.That(AppBarPresses.Decide(overBar, shown, sticky, rightButton)).IsEqualTo(expected);
}
