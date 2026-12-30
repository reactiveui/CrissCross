// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.UI.Xaml;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Creates WinUI application services.</summary>
public static class Make
{
    /// <summary>Gets the registration the public methods share.</summary>
    internal static SingleInstanceRegistration Shared { get; } = new();

    /// <summary>Ensures that only one instance runs for the current user.</summary>
    /// <param name="appName">The unique application name.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName) => SingleInstance(appName, true);

    /// <summary>Ensures that only one application instance runs.</summary>
    /// <param name="appName">The unique application name.</param>
    /// <param name="uniquePerUser">Whether the instance name includes the current user.</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName, bool uniquePerUser) => RegisterInstance(appName, uniquePerUser, null);

    /// <summary>Ensures one instance runs for the current user and activates its window on subsequent launches.</summary>
    /// <param name="appName">The unique application name.</param>
    /// <param name="window">The primary window.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName, Window window) => SingleInstance(appName, window, true);

    /// <summary>Ensures one instance runs and activates its window when another instance starts.</summary>
    /// <param name="appName">The unique application name.</param>
    /// <param name="window">The window to activate on subsequent launches.</param>
    /// <param name="uniquePerUser">Whether the instance name includes the current user.</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    public static void SingleInstance(string appName, Window window, bool uniquePerUser)
    {
        ArgumentExceptionHelper.ThrowIfNull(window);
        RegisterInstance(appName, uniquePerUser, window);
    }

    /// <summary>Builds the name of the event that identifies the primary instance.</summary>
    /// <param name="appName">The unique application name.</param>
    /// <param name="uniquePerUser">Whether the instance name includes the current user.</param>
    /// <param name="machineName">The machine name.</param>
    /// <param name="userDomainName">The domain of the current user.</param>
    /// <param name="userName">The current user.</param>
    /// <returns>The event name.</returns>
    internal static string InstanceEventName(string appName, bool uniquePerUser, string machineName, string userDomainName, string userName) =>
        uniquePerUser
            ? $"{appName}-{machineName}-{userDomainName}-{userName}"
            : $"{appName}-{machineName}";

    /// <summary>Creates the primary instance event, or signals the instance that already owns it.</summary>
    /// <param name="eventName">The event name.</param>
    /// <returns>The event owned by this instance.</returns>
    /// <exception cref="InvalidOperationException">Another application instance is running.</exception>
    internal static EventWaitHandle ClaimInstance(string eventName)
    {
        var activationEvent = new EventWaitHandle(false, EventResetMode.AutoReset, eventName, out var createdNew);
        if (createdNew)
        {
            return activationEvent;
        }

        using (activationEvent)
        {
            _ = activationEvent.Set();
        }

        throw new InvalidOperationException("Another application instance is already running.");
    }

    /// <summary>Activates the primary window on its own thread when another instance signals.</summary>
    /// <param name="state">The primary window.</param>
    /// <param name="timedOut">Whether the wait ended without a signal.</param>
    internal static void ActivateWindow(object? state, bool timedOut)
    {
        if (timedOut || state is not Window primaryWindow)
        {
            return;
        }

        // Not the method group: CsWinRT treats a delegate that targets a WinRT object as native and fails the cast.
        _ = primaryWindow.DispatcherQueue.TryEnqueue(() => primaryWindow.Activate());
    }

    /// <summary>Atomically registers the primary instance or signals the existing instance.</summary>
    /// <param name="appName">The appName.</param>
    /// <param name="uniquePerUser">The uniquePerUser.</param>
    /// <param name="window">The window.</param>
    /// <exception cref="InvalidOperationException">Another application instance is running.</exception>
    private static void RegisterInstance(string appName, bool uniquePerUser, Window? window)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(appName);
        Shared.Register(
            InstanceEventName(appName, uniquePerUser, Environment.MachineName, Environment.UserDomainName, Environment.UserName),
            window);
    }
}
