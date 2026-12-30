// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Host naming, activation and disposal of a window that shows a navigation frame.</summary>
public static class NavigationWindowLifetime
{
    /// <summary>Creates a frame with a unique name.</summary>
    /// <returns>The frame.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ViewModelRoutedViewHost CreateFrame() => new() { Name = $"CrissCrossWindow_{Guid.NewGuid():N}" };

    /// <summary>Gets the host name, or the generated name the window registers under on first activation.</summary>
    /// <param name="frame">The window's frame.</param>
    /// <returns>The route name.</returns>
    public static string RouteName(ViewModelRoutedViewHost frame)
    {
        ArgumentExceptionHelper.ThrowIfNull(frame);
        return RouteNames.Select(frame.HostName, null, frame.Name);
    }

    /// <summary>Registers the frame under a new host name. The same name does nothing.</summary>
    /// <typeparam name="TWindow">The window type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="frame">The window's frame.</param>
    /// <param name="state">The window's state.</param>
    /// <param name="hostName">The new name.</param>
    /// <exception cref="ArgumentException"><paramref name="hostName"/> is blank.</exception>
    /// <exception cref="ObjectDisposedException">The window is disposed.</exception>
    public static void Rename<TWindow>(TWindow window, ViewModelRoutedViewHost frame, in NavigationWindowState state, string hostName)
        where TWindow : Window, ISetNavigation
    {
        ArgumentExceptionHelper.ThrowIfNull(window);
        ArgumentExceptionHelper.ThrowIfNull(frame);
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(hostName);
        ObjectDisposedExceptionHelper.ThrowIf(state.IsDisposed, window);
        if (string.Equals(frame.HostName, hostName, StringComparison.Ordinal))
        {
            return;
        }

        frame.Unregister();
        frame.HostName = hostName;
        window.SetMainNavigationHost(frame);
    }

    /// <summary>
    /// Records a change of activation. A deactivation is published. An activation registers a window that has no
    /// host name yet, and leaves the caller to publish it.
    /// </summary>
    /// <typeparam name="TWindow">The window type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="frame">The window's frame.</param>
    /// <param name="state">The window's state.</param>
    /// <param name="isActive">Whether the window is now active.</param>
    /// <param name="deactivated">Publishes deactivation.</param>
    /// <returns><see langword="true"/> if the window has just become active.</returns>
    public static bool TryActivate<TWindow>(
        TWindow window,
        ViewModelRoutedViewHost frame,
        ref NavigationWindowState state,
        bool isActive,
        IObserver<Unit> deactivated)
        where TWindow : Window, ISetNavigation
    {
        ArgumentExceptionHelper.ThrowIfNull(frame);
        ArgumentExceptionHelper.ThrowIfNull(deactivated);
        if (state.IsDisposed || state.IsActive == isActive)
        {
            return false;
        }

        state = state with { IsActive = isActive };
        if (!isActive)
        {
            deactivated.OnNext(Unit.Default);
            return false;
        }

        if (string.IsNullOrWhiteSpace(frame.HostName))
        {
            Rename(window, frame, state, frame.Name);
        }

        return true;
    }

    /// <summary>Gets whether a window is already closing: it has closed, or a close was asked for that no handler took.</summary>
    /// <param name="isClosed">Whether the window has closed.</param>
    /// <param name="isCloseHandled">Whether a handler took the latest close request; <see langword="null"/> when none was made.</param>
    /// <returns><see langword="true"/> if the window is already closing.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsClosing(bool isClosed, bool? isCloseHandled) => isClosed || isCloseHandled == false;

    /// <summary>Marks a window disposed, once.</summary>
    /// <param name="state">The window's state.</param>
    /// <param name="disposing">Whether managed resources should be released.</param>
    /// <param name="isClosing">
    /// Whether the window is already closing, so it must not be closed again and its events need no detaching.
    /// </param>
    /// <returns><see langword="true"/> if the caller should now release the window.</returns>
    public static bool TryDispose(ref NavigationWindowState state, bool disposing, out bool isClosing)
    {
        isClosing = IsClosing(state.IsClosed, state.CloseRequest?.Handled);
        if (!disposing || state.IsDisposed)
        {
            return false;
        }

        state = state with { IsDisposed = true };
        return true;
    }

    /// <summary>Publishes a last deactivation and releases the frame and the activation streams.</summary>
    /// <param name="frame">The window's frame.</param>
    /// <param name="wasActive">Whether the window was active.</param>
    /// <param name="activated">Publishes activation.</param>
    /// <param name="deactivated">Publishes deactivation.</param>
    /// <param name="window">The window to close, or <see langword="null"/> if it is already closing.</param>
    public static void Release(
        ViewModelRoutedViewHost frame,
        bool wasActive,
        Signal<Unit> activated,
        Signal<Unit> deactivated,
        Window? window)
    {
        ArgumentExceptionHelper.ThrowIfNull(frame);
        ArgumentExceptionHelper.ThrowIfNull(activated);
        ArgumentExceptionHelper.ThrowIfNull(deactivated);
        if (wasActive)
        {
            deactivated.OnNext(Unit.Default);
        }

        frame.Dispose();
        activated.Dispose();
        deactivated.Dispose();
        window?.Close();
    }
}
