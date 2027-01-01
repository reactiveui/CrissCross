// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using System.Windows.Media.Animation;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Decides what a key or mouse press does to an app bar. True shows it, false hides it and null leaves it.</summary>
internal static class AppBarInput
{
    /// <summary>Decides what a key press does: Windows+Z shows the bar, or hides a bar that is not pinned.</summary>
    /// <param name="key">The key.</param>
    /// <param name="windowsKeyDown">Whether a Windows key is held.</param>
    /// <param name="shown">Whether the bar is shown.</param>
    /// <param name="sticky">Whether the bar is pinned open.</param>
    /// <returns>What to do with the bar.</returns>
    internal static bool? ForKey(Key key, bool windowsKeyDown, bool shown, bool sticky)
    {
        if (key != Key.Z || !windowsKeyDown)
        {
            return null;
        }

        if (!shown)
        {
            return true;
        }

        return sticky ? null : false;
    }

    /// <summary>Decides what a mouse press does: a right button held down shows a hidden bar, and another press outside hides it.</summary>
    /// <param name="overBar">Whether the pointer is over the bar.</param>
    /// <param name="shown">Whether the bar is shown.</param>
    /// <param name="sticky">Whether the bar is pinned open.</param>
    /// <param name="state">The state of the changed button.</param>
    /// <param name="button">The changed button.</param>
    /// <returns>What to do with the bar.</returns>
    internal static bool? ForMouse(bool overBar, bool shown, bool sticky, MouseButtonState state, MouseButton button) =>
        !shown && state != MouseButtonState.Pressed
            ? null
            : AppBarPresses.Decide(overBar, shown, sticky, button == MouseButton.Right);

    /// <summary>Does what a key or button press asks of the bar.</summary>
    /// <typeparam name="TBar">What holds the bar.</typeparam>
    /// <param name="asked">True to show the bar, false to hide it and null to leave it.</param>
    /// <param name="bar">What holds the bar, passed on so that neither action has to capture it.</param>
    /// <param name="show">Shows the bar.</param>
    /// <param name="hide">Hides the bar.</param>
    internal static void Apply<TBar>(bool? asked, TBar bar, Action<TBar> show, Action<TBar> hide)
    {
        if (asked == true)
        {
            show(bar);
        }
        else if (asked == false)
        {
            hide(bar);
        }
    }

    /// <summary>Checks whether either Windows key is held.</summary>
    /// <param name="isDown">Says whether a key is held.</param>
    /// <returns><see langword="true"/> if either is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsWindowsKeyDown(Func<Key, bool> isDown) => isDown(Key.LWin) || isDown(Key.RWin);

    /// <summary>Decides what asking for a bar does: an enabled bar is shown and pinned as asked, a disabled one is hidden.</summary>
    /// <param name="current">How the bar is now.</param>
    /// <param name="enabled">Whether the bar is enabled.</param>
    /// <param name="sticky">Whether to pin the bar open.</param>
    /// <param name="show">The storyboard that shows the bar, or null when it has none.</param>
    /// <param name="hide">The storyboard that hides the bar, or null when it has none.</param>
    /// <returns>How the bar is afterwards.</returns>
    internal static AppBarPosition Show(AppBarPosition current, bool enabled, bool sticky, Storyboard? show, Storyboard? hide) =>
        enabled
            ? new(Turn(show, current.Shown, true), sticky)
            : current with { Shown = Turn(hide, current.Shown, false) };

    /// <summary>Plays the storyboard that shows or hides a bar, unless there is none or the bar is already that way.</summary>
    /// <param name="storyboard">The storyboard that moves the bar that way, or null when it has none.</param>
    /// <param name="shown">Whether the bar is shown.</param>
    /// <param name="show">True to show the bar, false to hide it.</param>
    /// <returns>Whether the bar is shown afterwards.</returns>
    internal static bool Turn(Storyboard? storyboard, bool shown, bool show)
    {
        if (storyboard is null || shown == show)
        {
            return shown;
        }

        storyboard.Begin();
        return show;
    }
}
