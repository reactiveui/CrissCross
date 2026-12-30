// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The behaviour that the Fluent navigation windows share.</summary>
internal static class FluentNavigationWindows
{
    /// <summary>Sizes a new window, hides the title bar of Windows and creates the frame that shows the views.</summary>
    /// <param name="chrome">The control at the root of the window.</param>
    /// <param name="frame">The name and size of the window.</param>
    /// <returns>The navigation frame.</returns>
    internal static ViewModelRoutedViewHost Open(FluentNavigationWindowChrome chrome, WindowFrame frame)
    {
        frame.Attach();
        FluentWindows.SetDefaultSize(frame);
        frame.HideTitleBar();
        var host = new ViewModelRoutedViewHost();
        chrome.NavigationFrame = host;
        return host;
    }

    /// <summary>
    /// Records a change of activation. A deactivation is published. The first activation registers the frame under the name
    /// of the window, and the caller publishes it.
    /// </summary>
    /// <typeparam name="TWindow">The window type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="host">The frame that shows the views.</param>
    /// <param name="name">The name of the window.</param>
    /// <param name="state">The values of the window that change.</param>
    /// <param name="isActive">Whether the window is now active.</param>
    /// <param name="deactivated">Publishes deactivation.</param>
    /// <returns>True if the window has just become active.</returns>
    internal static bool TryActivate<TWindow>(
        TWindow window,
        ViewModelRoutedViewHost host,
        string name,
        ref FluentNavigationWindowState state,
        bool isActive,
        IObserver<Unit> deactivated)
        where TWindow : Microsoft.UI.Xaml.Window, ISetNavigation
    {
        if (state.IsActive == isActive)
        {
            return false;
        }

        state = state with { IsActive = isActive };
        if (!isActive)
        {
            deactivated.OnNext(Unit.Default);
            return false;
        }

        if (!state.IsRegistered)
        {
            state = state with { IsRegistered = true };
            host.HostName = name;
            window.SetMainNavigationHost(host);
        }

        return true;
    }

    /// <summary>Releases the frame and the activation streams once, and closes a window that is still open.</summary>
    /// <param name="window">The window.</param>
    /// <param name="host">The frame that shows the views.</param>
    /// <param name="state">The values of the window that change.</param>
    /// <param name="activated">Publishes activation.</param>
    /// <param name="deactivated">Publishes deactivation.</param>
    /// <param name="activationHandler">The handler that follows the activation of the window.</param>
    /// <param name="disposing">Whether managed resources should be released.</param>
    internal static void Release(
        Microsoft.UI.Xaml.Window window,
        ViewModelRoutedViewHost host,
        ref FluentNavigationWindowState state,
        Signal<Unit> activated,
        Signal<Unit> deactivated,
        TypedEventHandler<object, WindowActivatedEventArgs> activationHandler,
        bool disposing)
    {
        if (!disposing || state.Disposed)
        {
            return;
        }

        state = state with { Disposed = true };
        window.Activated -= activationHandler;
        if (state.IsActive)
        {
            deactivated.OnNext(Unit.Default);
        }

        host.Dispose();
        activated.Dispose();
        deactivated.Dispose();
        if (state.Closed)
        {
            return;
        }

        window.Close();
    }
}
