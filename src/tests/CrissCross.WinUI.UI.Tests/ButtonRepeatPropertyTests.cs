// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the repeat timer over any delay.</summary>
public sealed class ButtonRepeatPropertyTests
{
    /// <summary>The timer waits for the delay, and never for less than nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Press_WaitsForTheDelay() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[-1000, 100_000],
            static (_, delay) =>
            {
                var timer = ButtonRepeat.Press(null, true, delay, static (_, _) => { })!;
                var interval = timer.Interval;
                timer.Stop();
                return Math.Abs((interval - TimeSpan.FromMilliseconds(Math.Max(0, delay))).TotalMilliseconds) < 1D;
            })).IsTrue();
}
