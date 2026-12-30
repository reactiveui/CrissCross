// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Windows;

/// <summary>Creates WPF application services.</summary>
public static class Make
{
    /// <summary>Stores whether the primary instance is running.</summary>
    private static int _mainInstanceRunning;

    /// <summary>Makes the specified application Single Instance.</summary>
    /// <param name="appName">Name of the application, use a Guid in the Name to ensure unique.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName) => SingleInstance(appName, true);

    /// <summary>Ensures that only one application instance is running.</summary>
    /// <param name="appName">Name of the application.</param>
    /// <param name="uniquePerUser">if set to <c>true</c> [unique per user].</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName, bool uniquePerUser) =>
        SingleInstance(ref _mainInstanceRunning, appName, uniquePerUser, Application.Current);

    /// <summary>Claims the application's instance event once for each launch.</summary>
    /// <param name="launchClaimed">Zero until this launch of the application has made its claim.</param>
    /// <param name="appName">Name of the application.</param>
    /// <param name="uniquePerUser">Whether each user may run their own instance.</param>
    /// <param name="app">The application whose main window a later instance activates.</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    internal static void SingleInstance(ref int launchClaimed, string appName, bool uniquePerUser, Application? app)
    {
        if (Interlocked.Exchange(ref launchClaimed, 1) != 0)
        {
            return;
        }

        var eventName = BuildEventName(
            appName,
            uniquePerUser,
            Environment.MachineName,
            Environment.UserDomainName,
            Environment.UserName);

        ClaimOrThrow(eventName, app);
    }

    /// <summary>Claims the instance event, and fails when another instance holds it.</summary>
    /// <param name="eventName">The event name.</param>
    /// <param name="app">The application whose main window a later instance activates.</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    internal static void ClaimOrThrow(string eventName, Application? app)
    {
        if (TryClaimInstance(eventName, app))
        {
            return;
        }

        throw new InvalidOperationException("Another application instance is already running.");
    }

    /// <summary>Builds the name of the system event that marks a running instance.</summary>
    /// <param name="appName">Name of the application.</param>
    /// <param name="uniquePerUser">Whether each user may run their own instance.</param>
    /// <param name="machineName">The machine name.</param>
    /// <param name="domainName">The user's domain name.</param>
    /// <param name="userName">The user name.</param>
    /// <returns>The event name.</returns>
    internal static string BuildEventName(
        string appName,
        bool uniquePerUser,
        string machineName,
        string domainName,
        string userName) =>
        uniquePerUser ? $"{appName}-{machineName}-{domainName}-{userName}" : $"{appName}-{machineName}";

    /// <summary>Creates the instance event, or signals it when another instance already created it.</summary>
    /// <param name="eventName">The event name.</param>
    /// <param name="app">The application whose main window a later instance activates.</param>
    /// <returns><see langword="true"/> for the first instance.</returns>
    internal static bool TryClaimInstance(string eventName, Application? app)
    {
        // One call both creates and tests the event, so two instances starting together cannot both win.
        var eventWaitHandle = new EventWaitHandle(false, EventResetMode.AutoReset, eventName, out var createdNew);
        if (createdNew)
        {
            // The registration keeps the native event open after this wrapper closes.
            _ = ThreadPool.RegisterWaitForSingleObject(eventWaitHandle, OnActivationRequested, app, Timeout.Infinite, false);
        }
        else
        {
            _ = eventWaitHandle.Set();
        }

        eventWaitHandle.Close();
        return createdNew;
    }

    /// <summary>Asks the application's dispatcher to activate its main window.</summary>
    /// <param name="state">The application, if there was one.</param>
    /// <param name="timedOut">Always false, because the wait has no time limit.</param>
    internal static void OnActivationRequested(object? state, bool timedOut)
    {
        if (state is not Application app)
        {
            return;
        }

        _ = app.Dispatcher.BeginInvoke(new Action<Application>(ActivateMainWindow), app);
    }

    /// <summary>Activates the main window, which may not exist while the application starts.</summary>
    /// <param name="app">The application.</param>
    internal static void ActivateMainWindow(Application app) => _ = app.MainWindow?.Activate();
}
