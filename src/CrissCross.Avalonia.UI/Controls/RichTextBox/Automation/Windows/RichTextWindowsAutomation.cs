// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Avalonia.Platform;
using Avalonia.Threading;
using AvaloniaWindow = Avalonia.Controls.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Enables native Windows UI Automation TextPattern for rich editors in a window.</summary>
[SupportedOSPlatform("windows")]
public static class RichTextWindowsAutomation
{
    /// <summary>The registrations already associated with windows.</summary>
    private static readonly ConditionalWeakTable<AvaloniaWindow, Automation.Windows.WindowsAutomationContext> Registrations = new();

    /// <summary>Occurs on the UI thread after a registration falls back to Avalonia automation because a native control host was added.</summary>
    public static event EventHandler<RichTextWindowsAutomationUnavailableEventArgs>? RegistrationUnavailable;

    /// <summary>Registers a Windows UI Automation tree over the window's public Avalonia automation peers.</summary>
    /// <param name="window">The Windows window containing rich editors.</param>
    /// <returns>The registration, which removes native hooks and peer subscriptions when disposed.</returns>
    /// <exception cref="PlatformNotSupportedException">The operating system or window backend is not Windows.</exception>
    /// <exception cref="NotSupportedException">The window contains native control islands.</exception>
    /// <exception cref="InvalidOperationException">The window already has an active registration.</exception>
    public static IDisposable Enable(AvaloniaWindow window)
    {
        ArgumentExceptionHelper.ThrowIfNull(window);
        Dispatcher.UIThread.VerifyAccess();
        return Enable(window, OperatingSystem.IsWindows(), window.TryGetPlatformHandle());
    }

    /// <summary>Registers a window on a platform that supports it.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isWindows">Whether the platform is Windows.</param>
    /// <param name="handle">The window's platform handle, if it has one.</param>
    /// <returns>The registration.</returns>
    internal static IDisposable Enable(AvaloniaWindow window, bool isWindows, IPlatformHandle? handle)
    {
        ThrowIfUnsupported(isWindows, handle?.HandleDescriptor);
        return Register(window);
    }

    /// <summary>Checks the platform can carry the native automation tree.</summary>
    /// <param name="isWindows">Whether the operating system is Windows.</param>
    /// <param name="handleDescriptor">The kind of native handle the window has, if any.</param>
    /// <exception cref="PlatformNotSupportedException">The operating system or window backend is not Windows.</exception>
    internal static void ThrowIfUnsupported(bool isWindows, string? handleDescriptor)
    {
        if (!isWindows)
        {
            throw new PlatformNotSupportedException("Native rich text automation requires Windows.");
        }

        if (handleDescriptor != "HWND")
        {
            throw new PlatformNotSupportedException("Native rich text automation requires an Avalonia Win32 window.");
        }
    }

    /// <summary>Creates the registration of a window that the platform supports.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The registration.</returns>
    /// <exception cref="InvalidOperationException">The window already has an active registration.</exception>
    internal static IDisposable Register(AvaloniaWindow window)
    {
        if (Registrations.TryGetValue(window, out var existing) && !existing.IsDisposed)
        {
            throw new InvalidOperationException("This window already has a rich text Windows automation registration.");
        }

        _ = Registrations.Remove(window);
        var registration = new Automation.Windows.WindowsAutomationContext(window);
        Registrations.Add(window, registration);
        return registration;
    }

    /// <summary>Reports a registration that can no longer preserve the window's automation tree.</summary>
    /// <param name="window">The affected window.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ReportUnavailable(AvaloniaWindow window) => Dispatcher.UIThread.Post(
        static state => RegistrationUnavailable?.Invoke(state, new((AvaloniaWindow)state!)),
        window);
}
