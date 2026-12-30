// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Lets a view control the application bar and lets the host register the controls and actions it provides.</summary>
public static class AppBarMixins
{
    /// <summary>The handler that sets whether the application bar stays open.</summary>
    private static readonly ListenerList<Action<bool>> _setAppBarIsStickyFunc = new();

    /// <summary>The handler that reports whether the application bar stays open.</summary>
    private static readonly ListenerList<Func<bool>> _getAppBarIsStickyFunc = new();

    /// <summary>The handler that opens the application bar.</summary>
    private static readonly ListenerList<Action<bool>> _showAppBarFunc = new();

    /// <summary>The handler that closes the application bar.</summary>
    private static readonly ListenerList<Action> _hideAppBarFunc = new();

    /// <summary>The provider for controls on the left side of the application bar.</summary>
    private static readonly ListenerList<Func<ObservableCollection<FrameworkElement>>> _getAppBarLeftFunc = new();

    /// <summary>The provider for controls on the right side of the application bar.</summary>
    private static readonly ListenerList<Func<ObservableCollection<FrameworkElement>>> _getAppBarRightFunc = new();

    /// <summary>The provider for controls on the left side of the navigation bar.</summary>
    private static readonly ListenerList<Func<ObservableCollection<FrameworkElement>>> _getNavBarLeftFunc = new();

    /// <summary>The provider for controls in the navigation bar.</summary>
    private static readonly ListenerList<Func<ObservableCollection<FrameworkElement>>> _getNavBarFunc = new();

    /// <summary>The provider for controls in the main menu.</summary>
    private static readonly ListenerList<Func<ObservableCollection<FrameworkElement>>> _getMainMenuFunc = new();

    /// <summary>Exposes host controls and actions to views that can control the application bar.</summary>
    /// <param name="dummy">The view that requests an application bar operation.</param>
    extension(IControlAppBar dummy)
    {
        /// <summary>Gets the controls on the left side of the application bar.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? AppBarLeft()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getAppBarLeftFunc.Ask();
        }

        /// <summary>Gets the main menu controls.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? MainMenu()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getMainMenuFunc.Ask();
        }

        /// <summary>Gets the controls on the left side of the navigation bar.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? NavBarLeft()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getNavBarLeftFunc.Ask();
        }

        /// <summary>Gets the controls on the right side of the application bar.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? AppBarRight()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getAppBarRightFunc.Ask();
        }

        /// <summary>Gets the navigation bar controls.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? NavBar()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getNavBarFunc.Ask();
        }

        /// <summary>Opens the application bar without keeping it open.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ShowAppBar() => dummy.ShowAppBar(false);

        /// <summary>Shows the application bar.</summary>
        /// <param name="isSticky"><see langword="true"/> to keep the bar open; otherwise, <see langword="false"/>.</param>
        public void ShowAppBar(bool isSticky)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            _showAppBarFunc.Tell(isSticky);
        }

        /// <summary>Hides the application bar.</summary>
        public void HideAppBar()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            _hideAppBarFunc.Tell();
        }

        /// <summary>Sets whether the application bar stays open.</summary>
        /// <param name="value"><see langword="true"/> to keep the bar open; otherwise, <see langword="false"/>.</param>
        public void AppBarIsSticky(bool value)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            _setAppBarIsStickyFunc.Tell(value);
        }

        /// <summary>Gets whether the application bar stays open.</summary>
        /// <returns>The host's setting, or <see langword="null"/> if no provider is registered.</returns>
        public bool? AppBarIsSticky()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getAppBarIsStickyFunc.AskFlag();
        }
    }

    /// <summary>Registers host actions and control collections. Each registration keeps the first handler supplied.</summary>
    /// <param name="dummy">The host that supplies application and navigation bar controls.</param>
    extension(IHaveAppBar dummy)
    {
        /// <summary>Registers handlers for reading and changing whether the application bar stays open.</summary>
        /// <param name="getValue">Returns whether the bar stays open.</param>
        /// <param name="setValue">Changes whether the bar stays open.</param>
        public void AppBarIsStickyListener(Func<bool> getValue, Action<bool> setValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_setAppBarIsStickyFunc, dummy, setValue);
            Add(_getAppBarIsStickyFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for navigation bar controls.</summary>
        /// <param name="getValue">Returns the host's navigation bar controls.</param>
        public void NavBarListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_getNavBarFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for main menu controls.</summary>
        /// <param name="getValue">Returns the host's main menu controls.</param>
        public void MainMenuListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_getMainMenuFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for controls on the left side of the navigation bar.</summary>
        /// <param name="getValue">Returns the controls on that side.</param>
        public void NavBarLeftListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_getNavBarLeftFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for controls on the left side of the application bar.</summary>
        /// <param name="getValue">Returns the controls on that side.</param>
        public void AppBarLeftListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_getAppBarLeftFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for controls on the right side of the application bar.</summary>
        /// <param name="getValue">Returns the controls on that side.</param>
        public void AppBarRightListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_getAppBarRightFunc, dummy, getValue);
        }

        /// <summary>Registers the handler that opens the application bar.</summary>
        /// <param name="e">Opens the bar. Its argument indicates whether the bar should stay open.</param>
        public void ShowAppBarListener(Action<bool> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_showAppBarFunc, dummy, e);
        }

        /// <summary>Registers the handler that closes the application bar.</summary>
        /// <param name="e">Closes the bar when called.</param>
        public void HideAppBarListener(Action e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            Add(_hideAppBarFunc, dummy, e);
        }

        /// <summary>Removes the handlers and control collections that the host registered.</summary>
        /// <remarks>Call it for a host that no window shows. Handlers of a window are also removed when it closes.</remarks>
        public void StopAppBarListeners()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);
            _setAppBarIsStickyFunc.Remove(dummy);
            _getAppBarIsStickyFunc.Remove(dummy);
            _showAppBarFunc.Remove(dummy);
            _hideAppBarFunc.Remove(dummy);
            _getAppBarLeftFunc.Remove(dummy);
            _getAppBarRightFunc.Remove(dummy);
            _getNavBarLeftFunc.Remove(dummy);
            _getNavBarFunc.Remove(dummy);
            _getMainMenuFunc.Remove(dummy);
        }
    }

    /// <summary>Registers a handler and drops it when its owner goes away.</summary>
    /// <typeparam name="T">The type of handler.</typeparam>
    /// <param name="listeners">The handlers, oldest first.</param>
    /// <param name="owner">What registers the handler.</param>
    /// <param name="handler">The handler.</param>
    /// <remarks>A window owns its handlers until it closes; another element until it is unloaded.</remarks>
    private static void Add<T>(ListenerList<T> listeners, object owner, T handler)
        where T : class
    {
        if (!listeners.Add(owner, handler))
        {
            return;
        }

        if (owner is System.Windows.Window window)
        {
            EventHandler? closed = null;
            closed = (_, _) =>
            {
                window.Closed -= closed;
                listeners.Remove(owner);
            };
            window.Closed += closed;
        }
        else if (owner is FrameworkElement element)
        {
            RoutedEventHandler? unloaded = null;
            unloaded = (_, _) =>
            {
                element.Unloaded -= unloaded;
                listeners.Remove(owner);
            };
            element.Unloaded += unloaded;
        }
    }
}
