// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that a snackbar timeout that cannot be waited for is refused where it is set.</summary>
#if CRISSCROSS_WINUI
public sealed class SnackbarTimeoutPropertyTests
#else
public sealed class SnackbarTimeoutPropertyTests
#endif
{
    /// <summary>Times on both sides of every bound.</summary>
    private static readonly Gen<TimeSpan> Times = Gen.OneOf(
        Gen.Const(Timeout.InfiniteTimeSpan),
        Gen.Const(TimeSpan.Zero),
        Gen.Const(TimeSpan.MinValue),
        Gen.Const(TimeSpan.MaxValue),
        Gen.Const(TimeSpan.FromMilliseconds(int.MaxValue)),
        Gen.Long.Select(static ticks => new TimeSpan(ticks)),
        Gen.Int.Select(static milliseconds => TimeSpan.FromMilliseconds(milliseconds)));

    /// <summary>Verifies the service keeps a time that can be waited for and refuses any other, keeping its last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultTimeOut_KeepsOnlyTimesThatCanBeWaitedFor() =>
        await Assert.That(static () => Times.Sample(static time =>
        {
            var service = new SnackbarService();
            var before = service.DefaultTimeOut;
            try
            {
                service.DefaultTimeOut = time;
                return CanBeWaitedFor(time) && service.DefaultTimeOut == time;
            }
            catch (ArgumentOutOfRangeException)
            {
                return !CanBeWaitedFor(time) && service.DefaultTimeOut == before;
            }
        })).ThrowsNothing();

    /// <summary>Verifies a snackbar refuses a time when it is set, not when the message is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Timeout_KeepsOnlyTimesThatCanBeWaitedFor() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Snackbar(new SnackbarPresenter()),
            Times,
            static (snackbar, time) =>
            {
                var before = snackbar.Timeout;
                try
                {
                    snackbar.Timeout = time;
                    return CanBeWaitedFor(time) && snackbar.Timeout == time;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return !CanBeWaitedFor(time) && snackbar.Timeout == before;
                }
            })).IsTrue();

    /// <summary>States which times a wait accepts.</summary>
    /// <param name="time">The time.</param>
    /// <returns>True for the infinite time, and for zero up to the longest wait.</returns>
    private static bool CanBeWaitedFor(TimeSpan time) =>
        time == Timeout.InfiniteTimeSpan || (time >= TimeSpan.Zero && time.TotalMilliseconds <= int.MaxValue);
}
