// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using System.Windows.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI.Controls;
#endif
using ReactiveUI.Hosting.Extensions.Wpf;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Windows.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Windows.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The behavior the modern windows share.</summary>
internal static class ModernWindows
{
    /// <summary>Gets the resource key of the style that any modern window can use.</summary>
    internal static ComponentResourceKey StyleKey { get; } = new(typeof(ModernWindow), "ModernWindowStyle");

    /// <summary>Makes the busy state of a new window.</summary>
    /// <returns>A state with no calls.</returns>
    internal static ModernWindowBusy NewBusy() => new([with(StringComparer.Ordinal)], new(1), new(1));

    /// <summary>Releases what a modern window holds, once.</summary>
    /// <param name="released">Zero until the first call, which sets it.</param>
    /// <param name="disposing">Whether managed resources are released.</param>
    /// <param name="state">The busy state.</param>
    /// <param name="cleanUp">The subscriptions of the window.</param>
    internal static void Release(ref int released, bool disposing, ModernWindowBusy state, IDisposable cleanUp)
    {
        if (Interlocked.Exchange(ref released, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        state.Status.Dispose();
        state.Visibility.Dispose();
        cleanUp.Dispose();
    }

    /// <summary>Records that a call started or finished, and reports what is still running.</summary>
    /// <param name="state">The busy state.</param>
    /// <param name="call">The name of the call.</param>
    /// <param name="busy">Whether it is running.</param>
    /// <param name="message">What to show while it runs.</param>
    internal static void Report(ModernWindowBusy state, string call, bool busy, string message)
    {
        if (busy)
        {
            state.Calls[call] = message;
        }
        else
        {
            _ = state.Calls.Remove(call);
        }

        if (state.Calls.Count == 0)
        {
            state.Visibility.OnNext(Visibility.Collapsed);
            state.Status.OnNext(string.Empty);
            return;
        }

        var latestMessage = string.Empty;
        foreach (var active in state.Calls.Values)
        {
            latestMessage = active;
        }

        state.Visibility.OnNext(Visibility.Visible);
        state.Status.OnNext(latestMessage);
    }

    /// <summary>Starts the background animation, wires the buttons and the application bar and listens for messages.</summary>
    /// <typeparam name="T">The window type.</typeparam>
    /// <param name="window">The window.</param>
    internal static void ApplyTemplate<T>(T window)
        where T : System.Windows.Window, IModernWindowHost
    {
        if (window.Template?.FindName("WindowBorder", window) is System.Windows.Controls.Border border)
        {
            window.ShellState = window.ShellState with { BackgroundAnimation = border.Resources["BackgroundAnimation"] as Storyboard };
            window.ShellState.BackgroundAnimation?.Begin();
        }

        window.BrowseBack = ReactiveCommand.Create<IRxObject?>(window.NavigateBack, window.CanNavigateBack());
        if (window.Template?.FindName("BackButton", window) is AppBarButton backButton)
        {
            backButton.Command = window.BrowseBack;
        }

        var appBar = window.Template?.FindName("BottomAppBar", window) as System.Windows.Controls.Grid;
        window.ShellState = window.ShellState with { AppBar = appBar };
        if (appBar is not null)
        {
            window.ShellState = window.ShellState with { Hide = appBar.Resources["Hide"] as Storyboard, Show = appBar.Resources["Show"] as Storyboard };
            appBar.MouseEnter += (_, _) => window.ShellState = window.ShellState with { MouseIsOverAppBar = true };
            appBar.MouseLeave += (_, _) => window.ShellState = window.ShellState with { MouseIsOverAppBar = false };
        }

        HideAppBar(window);

        // Set up magic functions
        window.AppBarIsStickyListener(() => ((IModernWindowHost)window).AppBarIsSticky, isSticky => ((IModernWindowHost)window).AppBarIsSticky = isSticky);
        window.ShowAppBarListener(isSticky => ShowAppBar(window, isSticky));
        window.HideAppBarListener(() => HideAppBar(window));
        window.AppBarLeftListener(() => window.AppBarLeft);
        window.AppBarRightListener(() => window.AppBarRight);
        window.NavBarLeftListener(() => window.NavBarLeft);
        window.NavBarListener(() => window.NavBar);
        window.MainMenuListener(() => window.MainMenu);
        window.ListenForBusy((call, busy, message) => Report(window.Busy, call, busy, message));
    }

    /// <summary>Closes the window that raised the command.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnCloseWindow(object sender, ExecutedRoutedEventArgs e) => SystemCommands.CloseWindow((System.Windows.Window)sender);

    /// <summary>Maximizes the window that raised the command.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnMaximizeWindow(object sender, ExecutedRoutedEventArgs e) => SystemCommands.MaximizeWindow((System.Windows.Window)sender);

    /// <summary>Minimizes the window that raised the command.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnMinimizeWindow(object sender, ExecutedRoutedEventArgs e) => SystemCommands.MinimizeWindow((System.Windows.Window)sender);

    /// <summary>Restores the window that raised the command.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnRestoreWindow(object sender, ExecutedRoutedEventArgs e) => SystemCommands.RestoreWindow((System.Windows.Window)sender);

    /// <summary>Allows minimizing unless the window cannot be resized at all.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    internal static void OnCanMinimizeWindow(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = ((System.Windows.Window)sender).ResizeMode != ResizeMode.NoResize;

    /// <summary>Allows maximizing and restoring a resizable window.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    internal static void OnCanResizeWindow(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = ((System.Windows.Window)sender).ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip;

    /// <summary>Shows or hides the application bar for a key.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    internal static void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        var window = (IModernWindowHost)sender;
        Apply(window, AppBarInput.ForKey(e.Key, AppBarInput.IsWindowsKeyDown(Keyboard.IsKeyDown), window.ShellState.AppBarVisible, window.AppBarIsSticky));
    }

    /// <summary>Shows or hides the application bar for a mouse button.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    internal static void OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        var window = (IModernWindowHost)sender;
        var state = window.ShellState;
        Apply(window, AppBarInput.ForMouse(state.MouseIsOverAppBar, state.AppBarVisible, window.AppBarIsSticky, e.ButtonState, e.ChangedButton));
    }

    /// <summary>Hides the application bar.</summary>
    /// <param name="window">The window.</param>
    internal static void HideAppBar(IModernWindowHost window) =>
        window.ShellState = window.ShellState with { AppBarVisible = AppBarInput.Turn(window.ShellState.Hide, window.ShellState.AppBarVisible, false) };

    /// <summary>Shows the bar an input asked for.</summary>
    /// <param name="window">The window.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void ShowAskedForAppBar(IModernWindowHost window) => ShowAppBar(window);

    /// <summary>Shows the application bar.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isSticky">Whether the bar stays open.</param>
    private static void ShowAppBar(IModernWindowHost window, bool isSticky = false)
    {
        var state = window.ShellState;
        var next = AppBarInput.Show(new(state.AppBarVisible, window.AppBarIsSticky), window.AppBarEnabled, isSticky, state.Show, state.Hide);
        window.ShellState = window.ShellState with { AppBarVisible = next.Shown };

        // Writing the property of a disabled bar would replace whatever a binding gave it.
        if (!window.AppBarEnabled)
        {
            return;
        }

        window.AppBarIsSticky = next.Sticky;
    }

    /// <summary>Does what an input asked of the application bar.</summary>
    /// <param name="window">The window.</param>
    /// <param name="show">True to show, false to hide, <see langword="null"/> to do nothing.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Apply(IModernWindowHost window, bool? show) =>
        AppBarInput.Apply(show, () => ShowAskedForAppBar(window), () => HideAppBar(window));
}
