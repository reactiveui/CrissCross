// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="AppBarPresses"/>.</summary>
public sealed class AppBarPressesPropertyTests
{
    /// <summary>A press only ever turns the bar the other way, and never one over it or a pinned one shut.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task DecideOnlyTurnsTheBar() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (overBar, shown, sticky, rightButton) =>
        {
            var asked = AppBarPresses.Decide(overBar, shown, sticky, rightButton);
            return asked is null || (!overBar && asked != shown && (asked == true || !sticky));
        })).ThrowsNothing();
}
