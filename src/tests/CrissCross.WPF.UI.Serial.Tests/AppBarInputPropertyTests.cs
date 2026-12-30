// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI;
#endif
#if REACTIVELIST_REACTIVE
using Grid = CrissCross.Reactive.WPF.UI.Controls.Grid;
#else
using Grid = CrissCross.WPF.UI.Controls.Grid;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what keys and mouse presses do to the app bars.</summary>
public sealed partial class AppBarInputPropertyTests
{
    /// <summary>The two ways of asking for a bar: pinned and not pinned.</summary>
    private static readonly bool[] PinnedCases = [true, false];

    /// <summary>Verifies a press outside closes an app bar that was not pinned, and leaves a pinned one open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBar_StaysThroughAPressOutsideOnlyWhenPinned()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            foreach (var pinned in PinnedCases)
            {
                var bar = new AppBar();
                var window = new Window { Content = bar };
                var holds = await PressOutside(window, () => bar.BottomAppBar, () => bar.AppBarIsSticky, pinned);
                bar.StopAppBarListeners();
                window.Close();
                if (!holds)
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Verifies a press outside closes a window's app bar that was not pinned, and leaves a pinned one open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ModernWindow_BarStaysThroughAPressOutsideOnlyWhenPinned()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            foreach (var pinned in PinnedCases)
            {
                var window = new ModernWindow();
                var holds = await PressOutside(
                    window,
                    () => (FrameworkElement)window.Template.FindName(BarPart, window),
                    () => window.AppBarIsSticky,
                    pinned);
                window.Close();
                if (!holds)
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Shows a window, asks for its app bar, presses outside the bar and reads how high the bar is.</summary>
    /// <param name="window">The window with the bar.</param>
    /// <param name="findBar">Finds the part that grows when the bar opens, once the window is loaded.</param>
    /// <param name="isSticky">Reads whether the bar says it is pinned.</param>
    /// <param name="pinned">Whether to ask for a pinned bar.</param>
    /// <returns>True when the bar opened, and then stayed open only if it was pinned.</returns>
    /// <exception cref="TimeoutException">The window did not load, or its animations did not end.</exception>
    private static async Task<bool> PressOutside(Window window, Func<FrameworkElement> findBar, Func<bool> isSticky, bool pinned)
    {
        const double Open = 88;
        TaskCompletionSource<bool> loaded = new(TaskCreationOptions.RunContinuationsAsynchronously);
        window.Loaded += (_, _) => loaded.TrySetResult(true);
        window.Show();
        if (!await UiWait.Within(loaded.Task))
        {
            throw new TimeoutException("The window did not load.");
        }

        var control = new AppBarStub();
        control.ShowAppBar(pinned);
        if (!await AnimationsFinished())
        {
            throw new TimeoutException("The animations did not end after the bar was asked for.");
        }

        var bar = findBar();
        if (!IsHigh(bar, Open) || isSticky() != pinned)
        {
            return false;
        }

        window.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.PreviewMouseDownEvent });
        return await AnimationsFinished() && IsHigh(bar, pinned ? Open : 0);
    }

    /// <summary>Compares the height a bar was animated to.</summary>
    /// <param name="bar">The part that grows.</param>
    /// <param name="height">The height expected.</param>
    /// <returns>True when the bar is that high, give or take rounding.</returns>
    private static bool IsHigh(FrameworkElement bar, double height)
    {
        const double Rounding = 0.01;
        return Math.Abs(bar.Height - height) < Rounding;
    }

    /// <summary>Waits for an animation that is longer than the bar's, so any bar animation started before it has ended.</summary>
    /// <returns>True when it ended in time.</returns>
    private static async Task<bool> AnimationsFinished()
    {
        TaskCompletionSource<bool> ended = new(TaskCreationOptions.RunContinuationsAsynchronously);
        DoubleAnimation longer = new(0, 1, new Duration(TimeSpan.FromSeconds(1)));
        longer.Completed += (_, _) => ended.TrySetResult(true);
        UIElement probe = new();
        probe.BeginAnimation(UIElement.OpacityProperty, longer);
        var finished = await UiWait.Within(ended.Task);

        // Nothing else holds the element, and an animation nobody holds need never report that it ended.
        GC.KeepAlive(probe);
        return finished;
    }
}
