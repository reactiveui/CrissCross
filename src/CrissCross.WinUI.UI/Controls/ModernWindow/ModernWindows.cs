// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The behaviour that the modern windows share.</summary>
internal static class ModernWindows
{
    /// <summary>The initial width in effective pixels.</summary>
    internal const double DefaultWidth = 1100;

    /// <summary>The initial height in effective pixels.</summary>
    internal const double DefaultHeight = 600;

    /// <summary>The initial smallest width in effective pixels.</summary>
    internal const double DefaultMinWidth = 460;

    /// <summary>The initial smallest height in effective pixels.</summary>
    internal const double DefaultMinHeight = 320;

    /// <summary>Sizes a new window, connects back navigation and lets views change its bars.</summary>
    /// <typeparam name="TWindow">The window type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="chrome">The control at the root of the window.</param>
    /// <param name="frame">The name and size of the window.</param>
    /// <param name="host">The frame that shows the views.</param>
    /// <param name="busyCalls">The running work by name.</param>
    /// <returns>What the window releases when it closes.</returns>
    internal static ModernWindowResources Open<TWindow>(
        TWindow window,
        ModernWindowChrome chrome,
        WindowFrame frame,
        ViewModelRoutedViewHost host,
        OrderedDictionary<string, string> busyCalls)
        where TWindow : Window, IHaveAppBar, IListenForMessages
    {
        chrome.NavigationFrame = host;
        frame.Attach();
        frame.SetSize(DefaultWidth, DefaultHeight, DefaultMinWidth, DefaultMinHeight);
        host.Name = frame.Name;

        var canGoBack = false;
        var browseBack = new StateCommand(() => host.NavigateBack(), () => canGoBack);
        chrome.BrowseBack = browseBack;
        var backNavigation = host.CanNavigateBackObservable.Subscribe(value =>
        {
            canGoBack = value == true;
            browseBack.RaiseCanExecuteChanged();
        });
        var resources = new ModernWindowResources(new(), new(), new(1), new(1), backNavigation);

        window.AppBarIsStickyListener(() => chrome.AppBarIsSticky, isSticky => chrome.AppBarIsSticky = isSticky);
        window.ShowAppBarListener(chrome.ShowAppBar);
        window.HideAppBarListener(chrome.HideAppBar);
        window.AppBarLeftListener(() => chrome.AppBarLeft);
        window.AppBarRightListener(() => chrome.AppBarRight);
        window.NavBarLeftListener(() => chrome.NavBarLeft);
        window.NavBarListener(() => chrome.NavBar);
        window.MainMenuListener(() => chrome.MainMenu);
        window.ListenForBusy((call, busy, message) => ReportBusy(busyCalls, resources, call, busy, message));
        return resources;
    }

    /// <summary>Releases a window once. The handlers of a window that is closing stay attached.</summary>
    /// <typeparam name="TWindow">The window type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="host">The frame that shows the views.</param>
    /// <param name="lifetime">The activation and close state.</param>
    /// <param name="state">The values of the window that change.</param>
    /// <param name="resources">What the window releases.</param>
    /// <param name="events">The handlers of the window.</param>
    /// <param name="disposing">Whether managed resources should be released.</param>
    internal static void Release<TWindow>(
        TWindow window,
        ViewModelRoutedViewHost host,
        ref NavigationWindowState lifetime,
        ref ModernWindowState state,
        ModernWindowResources resources,
        in ModernWindowEvents events,
        bool disposing)
        where TWindow : Window
    {
        if (disposing && !state.IsDisposed)
        {
            state = state with { IsDisposed = true };
            window.Activated -= events.ActivationChanged;
            resources.BackNavigation.Dispose();
            resources.BusyStatusText.Dispose();
            resources.BusyVisibility.Dispose();
        }

        if (!NavigationWindowLifetime.TryDispose(ref lifetime, disposing, out var isClosing))
        {
            return;
        }

        if (!isClosing)
        {
            window.Activated -= events.Activated;
            window.Closed -= events.Closed;
        }

        NavigationWindowLifetime.Release(host, lifetime.IsActive, resources.Activated, resources.Deactivated, isClosing ? null : window);
        resources.Activated.Dispose();
        resources.Deactivated.Dispose();
    }

    /// <summary>Records running work and publishes the new status.</summary>
    /// <param name="calls">The running work by name.</param>
    /// <param name="resources">The streams of the window.</param>
    /// <param name="call">The name of the work.</param>
    /// <param name="busy">Whether the work runs.</param>
    /// <param name="message">The status text of the work.</param>
    internal static void ReportBusy(OrderedDictionary<string, string> calls, ModernWindowResources resources, string call, bool busy, string message)
    {
        UpdateBusyCalls(calls, call, busy, message);
        resources.BusyVisibility.OnNext(calls.Count == 0 ? Visibility.Collapsed : Visibility.Visible);
        resources.BusyStatusText.OnNext(GetBusyStatus(calls));
    }

    /// <summary>Adds or removes running work.</summary>
    /// <param name="calls">The running work by name.</param>
    /// <param name="call">The name of the work.</param>
    /// <param name="busy">Whether the work runs.</param>
    /// <param name="message">The status text of the work.</param>
    internal static void UpdateBusyCalls(OrderedDictionary<string, string> calls, string call, bool busy, string message)
    {
        if (busy)
        {
            calls[call] = message;
            return;
        }

        _ = calls.Remove(call);
    }

    /// <summary>Gets the status text of the most recent work.</summary>
    /// <param name="calls">The running work by name.</param>
    /// <returns>The text, which is empty when no work runs.</returns>
    internal static string GetBusyStatus(OrderedDictionary<string, string> calls) =>
        calls.Count == 0 ? string.Empty : calls.GetAt(calls.Count - 1).Value;
}
