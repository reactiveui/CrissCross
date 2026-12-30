// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Tracks the placement of a window.</summary>
public static class WindowTrackingMixins
{
    /// <summary>The name of the event that saves a window's settings and ends their tracking.</summary>
    private const string ClosingEvent = nameof(Window.Closing);

    /// <summary>Provides window tracking for a typed configuration.</summary>
    /// <typeparam name="T">The window type.</typeparam>
    /// <param name="configuration">The configuration to add to.</param>
    extension<T>(TrackingConfiguration<T> configuration)
        where T : Window
    {
        /// <summary>Saves the size, position and state of the window when it closes, and restores them.</summary>
        /// <returns>The configuration.</returns>
        public TrackingConfiguration<T> TrackWindowPlacement()
        {
            ArgumentExceptionHelper.ThrowIfNull(configuration);

            Func<Window, Action, IDisposable> closing = OnClosing;
            return configuration
                .Property(nameof(Window.Height), static window => window.Height, static (window, value) => window.Height = value)
                .Property(nameof(Window.Width), static window => window.Width, static (window, value) => window.Width = value)
                .Property(nameof(Window.Left), static window => window.Left, static (window, value) => window.Left = value)
                .Property(nameof(Window.Top), static window => window.Top, static (window, value) => window.Top = value)
                .Property(nameof(Window.WindowState), static window => window.WindowState, static (window, value) => window.WindowState = value)
                .PersistOn(ClosingEvent, closing)
                .StopTrackingOn(ClosingEvent, closing);
        }
    }

    /// <summary>Runs an action each time a window is closing.</summary>
    /// <param name="window">The window.</param>
    /// <param name="action">The action.</param>
    /// <returns>Stops running it.</returns>
    internal static IDisposable OnClosing(Window window, Action action)
    {
        CancelEventHandler handler = (_, _) => action();
        window.Closing += handler;
        return new ActionDisposable(() => window.Closing -= handler);
    }
}
