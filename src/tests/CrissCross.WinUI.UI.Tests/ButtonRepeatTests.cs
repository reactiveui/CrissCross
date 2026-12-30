// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the repeat timer of the repeating buttons.</summary>
public sealed class ButtonRepeatTests
{
    /// <summary>A delay that is never waited for.</summary>
    private const int ShortDelay = 10;

    /// <summary>A delay that outlasts the test, so no tick arrives on its own.</summary>
    private const int LongDelay = 60_000;

    /// <summary>A button that is not pressed starts no timer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Press_NotPressed_StartsNoTimer() =>
        await Assert.That((ButtonRepeat.Press(null, false, ShortDelay, static (_, _) => { }) is null)).IsTrue();

    /// <summary>Releasing the button stops the timer and keeps it for the next press.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Press_Released_StopsTheTimer()
    {
        var timer = ButtonRepeat.Press(null, true, LongDelay, static (_, _) => { });
        var started = timer is { IsEnabled: true };
        var released = ButtonRepeat.Press(timer, false, LongDelay, static (_, _) => { });
        await Assert.That((started && ReferenceEquals(timer, released) && !released!.IsEnabled)).IsTrue();
    }

    /// <summary>A tick clicks a pressed button, and stops the timer of one that was released or disabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Tick_ClicksOnlyWhilePressedAndEnabled()
    {
        var clicks = 0;
        var button = new NativeButton();
        button.Click += (_, _) => clicks++;
        var timer = ButtonRepeat.Press(null, true, LongDelay, static (_, _) => { });
        ButtonRepeat.Tick(button, timer, true, LongDelay);
        ButtonRepeat.Tick(button, timer, false, LongDelay);
        var releasedStops = !timer!.IsEnabled;
        timer.Start();
        button.IsEnabled = false;
        ButtonRepeat.Tick(button, timer, true, LongDelay);
        await Assert.That((clicks == 1 && releasedStops && !timer.IsEnabled)).IsTrue();
    }
}
