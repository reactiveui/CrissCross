// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The timing of a button that clicks again while it stays pressed.</summary>
internal static class ButtonRepeat
{
    /// <summary>Starts or stops the repeat timer when the pressed state changes.</summary>
    /// <param name="timer">The timer, or <see langword="null"/> before the first press.</param>
    /// <param name="isPressed">Whether the button is pressed.</param>
    /// <param name="delay">The milliseconds before the first repeat.</param>
    /// <param name="tick">Runs on each tick of a new timer.</param>
    /// <returns>The timer, or <see langword="null"/> while none was needed.</returns>
    internal static DispatcherTimer? Press(DispatcherTimer? timer, bool isPressed, int delay, EventHandler<object> tick)
    {
        if (!isPressed)
        {
            timer?.Stop();
            return timer;
        }

        if (timer is null)
        {
            timer = new();
            timer.Tick += tick;
        }

        timer.Interval = TimeSpan.FromMilliseconds(Math.Max(0, delay));
        timer.Start();
        return timer;
    }

    /// <summary>Clicks the button again, or stops the timer once the button is released or disabled.</summary>
    /// <param name="button">The button.</param>
    /// <param name="timer">The repeat timer.</param>
    /// <param name="isPressed">Whether the button is pressed.</param>
    /// <param name="interval">The milliseconds between repeats.</param>
    internal static void Tick(Microsoft.UI.Xaml.Controls.Button button, DispatcherTimer? timer, bool isPressed, int interval)
    {
        if (!isPressed || !button.IsEnabled)
        {
            timer?.Stop();
            return;
        }

        timer?.Interval = TimeSpan.FromMilliseconds(Math.Max(1, interval));

        // The automation peer is the only way to raise Click and run the command from code.
        new ButtonAutomationPeer(button).Invoke();
    }
}
