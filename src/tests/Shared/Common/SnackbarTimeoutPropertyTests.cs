// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <c>SnackbarTimeout</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SnackbarTimeoutPropertyTests
#else
public sealed class SnackbarTimeoutPropertyTests
#endif
{
    /// <summary>A time is returned unchanged exactly when a wait accepts it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Check_AcceptsExactlyTheTimesThatCanBeWaitedFor() =>
        await Assert.That(static () => Gen.OneOf(
            Gen.Const(Timeout.InfiniteTimeSpan),
            Gen.Const(TimeSpan.Zero),
            Gen.Const(TimeSpan.FromMilliseconds(int.MaxValue)),
            Gen.Long.Select(static ticks => new TimeSpan(ticks)),
            Gen.Int.Select(static milliseconds => TimeSpan.FromMilliseconds(milliseconds)))
            .Sample(static time =>
            {
                var usable = time == Timeout.InfiniteTimeSpan || (time >= TimeSpan.Zero && time.TotalMilliseconds <= int.MaxValue);
                try
                {
                    return SnackbarTimeout.Check(time) == time && usable;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return !usable;
                }
            })).ThrowsNothing();
}
