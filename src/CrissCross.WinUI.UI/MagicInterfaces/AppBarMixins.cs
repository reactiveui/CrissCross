// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Lets a view control the application bar and lets the host register the controls and actions it provides.</summary>
public static class AppBarMixins
{
    /// <summary>The handler that sets whether the application bar stays open.</summary>
    private static readonly HandlerList<Action<bool>> _setAppBarIsStickyFunc = new();

    /// <summary>The handler that reports whether the application bar stays open.</summary>
    private static readonly HandlerList<Func<bool>> _getAppBarIsStickyFunc = new();

    /// <summary>The handler that opens the application bar.</summary>
    private static readonly HandlerList<Action<bool>> _showAppBarFunc = new();

    /// <summary>The handler that closes the application bar.</summary>
    private static readonly HandlerList<Action> _hideAppBarFunc = new();

    /// <summary>The provider for controls on the left side of the application bar.</summary>
    private static readonly HandlerList<Func<ObservableCollection<FrameworkElement>>> _getAppBarLeftFunc = new();

    /// <summary>The provider for controls on the right side of the application bar.</summary>
    private static readonly HandlerList<Func<ObservableCollection<FrameworkElement>>> _getAppBarRightFunc = new();

    /// <summary>The provider for controls on the left side of the navigation bar.</summary>
    private static readonly HandlerList<Func<ObservableCollection<FrameworkElement>>> _getNavBarLeftFunc = new();

    /// <summary>The provider for controls in the navigation bar.</summary>
    private static readonly HandlerList<Func<ObservableCollection<FrameworkElement>>> _getNavBarFunc = new();

    /// <summary>The provider for controls in the main menu.</summary>
    private static readonly HandlerList<Func<ObservableCollection<FrameworkElement>>> _getMainMenuFunc = new();

    /// <summary>Exposes host controls and actions to views that can control the application bar.</summary>
    /// <param name="dummy">The view that requests an application bar operation.</param>
    extension(IControlAppBar dummy)
    {
        /// <summary>Gets the controls on the left side of the application bar.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? AppBarLeft()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getAppBarLeftFunc.Current?.Invoke();
        }

        /// <summary>Gets the main menu controls.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? MainMenu()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getMainMenuFunc.Current?.Invoke();
        }

        /// <summary>Gets the controls on the left side of the navigation bar.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? NavBarLeft()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getNavBarLeftFunc.Current?.Invoke();
        }

        /// <summary>Gets the controls on the right side of the application bar.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? AppBarRight()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getAppBarRightFunc.Current?.Invoke();
        }

        /// <summary>Gets the navigation bar controls.</summary>
        /// <returns>The host's control collection, or <see langword="null"/> if no provider is registered.</returns>
        public ObservableCollection<FrameworkElement>? NavBar()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getNavBarFunc.Current?.Invoke();
        }

        /// <summary>Opens the application bar without keeping it open.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ShowAppBar() => dummy.ShowAppBar(false);

        /// <summary>Shows the application bar.</summary>
        /// <param name="isSticky"><see langword="true"/> to keep the bar open; otherwise, <see langword="false"/>.</param>
        public void ShowAppBar(bool isSticky)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Run(_showAppBarFunc, isSticky);
        }

        /// <summary>Hides the application bar.</summary>
        public void HideAppBar()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Run(_hideAppBarFunc);
        }

        /// <summary>Sets whether the application bar stays open.</summary>
        /// <param name="value"><see langword="true"/> to keep the bar open; otherwise, <see langword="false"/>.</param>
        public void AppBarIsSticky(bool value)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Run(_setAppBarIsStickyFunc, value);
        }

        /// <summary>Gets whether the application bar stays open.</summary>
        /// <returns>The host's setting, or <see langword="null"/> if no provider is registered.</returns>
        public bool? AppBarIsSticky()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            return _getAppBarIsStickyFunc.Current?.Invoke();
        }
    }

    /// <summary>Registers host actions and control collections. The first registered window is used until it closes.</summary>
    /// <param name="dummy">The host that supplies application and navigation bar controls.</param>
    extension(IHaveAppBar dummy)
    {
        /// <summary>Registers handlers for reading and changing whether the application bar stays open.</summary>
        /// <param name="getValue">Returns whether the bar stays open.</param>
        /// <param name="setValue">Changes whether the bar stays open.</param>
        public void AppBarIsStickyListener(Func<bool> getValue, Action<bool> setValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_setAppBarIsStickyFunc, dummy, setValue);
            HandlerHosts.Register(_getAppBarIsStickyFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for navigation bar controls.</summary>
        /// <param name="getValue">Returns the host's navigation bar controls.</param>
        public void NavBarListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_getNavBarFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for main menu controls.</summary>
        /// <param name="getValue">Returns the host's main menu controls.</param>
        public void MainMenuListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_getMainMenuFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for controls on the left side of the navigation bar.</summary>
        /// <param name="getValue">Returns the controls on that side.</param>
        public void NavBarLeftListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_getNavBarLeftFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for controls on the left side of the application bar.</summary>
        /// <param name="getValue">Returns the controls on that side.</param>
        public void AppBarLeftListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_getAppBarLeftFunc, dummy, getValue);
        }

        /// <summary>Registers the provider for controls on the right side of the application bar.</summary>
        /// <param name="getValue">Returns the controls on that side.</param>
        public void AppBarRightListener(Func<ObservableCollection<FrameworkElement>> getValue)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_getAppBarRightFunc, dummy, getValue);
        }

        /// <summary>Registers the handler that opens the application bar.</summary>
        /// <param name="e">Opens the bar. Its argument indicates whether the bar should stay open.</param>
        public void ShowAppBarListener(Action<bool> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_showAppBarFunc, dummy, e);
        }

        /// <summary>Registers the handler that closes the application bar.</summary>
        /// <param name="e">Closes the bar when called.</param>
        public void HideAppBarListener(Action e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            HandlerHosts.Register(_hideAppBarFunc, dummy, e);
        }

        /// <summary>Removes the handlers and control collections that the host registered.</summary>
        /// <remarks>Call it for a host that no window shows. Handlers of a window are also removed when it closes.</remarks>
        public void StopAppBarListeners()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            var window = HandlerHosts.GetWindow(dummy);
            var key = window is ICanShowMessages ? window : (object)dummy;
            Forget(dummy, key, _setAppBarIsStickyFunc);
            Forget(dummy, key, _getAppBarIsStickyFunc);
            Forget(dummy, key, _showAppBarFunc);
            Forget(dummy, key, _hideAppBarFunc);
            Forget(dummy, key, _getAppBarLeftFunc);
            Forget(dummy, key, _getAppBarRightFunc);
            Forget(dummy, key, _getNavBarLeftFunc);
            Forget(dummy, key, _getNavBarFunc);
            Forget(dummy, key, _getMainMenuFunc);
        }
    }

    /// <summary>Removes the entries that an element registered under itself, and leaves the entries of its window.</summary>
    /// <param name="element">The element.</param>
    internal static void RemoveElementListeners(object element)
    {
        _setAppBarIsStickyFunc.Remove(element);
        _getAppBarIsStickyFunc.Remove(element);
        _showAppBarFunc.Remove(element);
        _hideAppBarFunc.Remove(element);
        _getAppBarLeftFunc.Remove(element);
        _getAppBarRightFunc.Remove(element);
        _getNavBarLeftFunc.Remove(element);
        _getNavBarFunc.Remove(element);
        _getMainMenuFunc.Remove(element);
    }

    /// <summary>Removes the entry of a host from one list.</summary>
    /// <typeparam name="T">The type of the handler.</typeparam>
    /// <param name="host">The host.</param>
    /// <param name="key">The window that the host registered under, or the host.</param>
    /// <param name="handlers">The list.</param>
    private static void Forget<T>(object host, object key, HandlerList<T> handlers)
        where T : class
    {
        handlers.Remove(host);
        handlers.Remove(key);
    }
}
