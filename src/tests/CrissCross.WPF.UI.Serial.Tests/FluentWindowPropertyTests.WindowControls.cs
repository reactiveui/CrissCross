// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>FluentWindow</c>.</summary>
public sealed class FluentWindowPropertyTests
{
    /// <summary>Verifies the window settings can change before and after it has a handle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FluentWindow_AcceptsEverySetting()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new ProbeWindow { Name = "fluent" };
            try
            {
                window.WindowBackdropType = WindowBackdropType.Acrylic;
                window.WindowCornerPreference = WindowCornerPreference.DoNotRound;
                var handle = window.Handle;
                window.ExtendsContentIntoTitleBar = true;
                var unsourced = window.Handle == IntPtr.Zero;

                // With a handle, each later change reaches the desktop window manager.
                // WPF's window chrome refuses a source notification for a window that has no handle.
                _ = window.Ensure();
                window.SourceReady();
                Gen.Select(Gen.Enum<WindowBackdropType>(), Gen.Enum<WindowCornerPreference>(), Drawn.Of).Sample(
                    (backdrop, corner) =>
                    {
                        window.WindowBackdropType = backdrop;
                        window.WindowCornerPreference = corner;
                        return window.WindowBackdropType == backdrop && window.WindowCornerPreference == corner;
                    },
                    iter: 15,
                    threads: 1);
                window.ResizeMode = ResizeMode.NoResize;
                window.Extend(true);
                return handle == IntPtr.Zero && unsourced && window.Handle != IntPtr.Zero
                    && window.WindowStyle == WindowStyle.SingleBorderWindow;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a backdrop needs the content to reach into the title bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FluentWindow_Backdrop_NeedsTheTitleBarContent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new ProbeWindow();
            try
            {
                var handle = window.Ensure();
                if (ApplicationThemeManager.GetAppTheme() == ApplicationTheme.HighContrast)
                {
                    return handle != IntPtr.Zero;
                }

                window.Backdrop(WindowBackdropType.None);
                try
                {
                    window.Backdrop(WindowBackdropType.Mica);
                    return false;
                }
                catch (InvalidOperationException)
                {
                    return true;
                }
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>A fluent window that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeWindow: {Title}")]
    private sealed class ProbeWindow : FluentWindow
    {
        /// <summary>Gets the native handle, or zero before one exists.</summary>
        internal IntPtr Handle => InteropHelper.Handle;

        /// <summary>Creates the native handle.</summary>
        /// <returns>The handle.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal IntPtr Ensure() => InteropHelper.EnsureHandle();

        /// <summary>Reports the source ready.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void SourceReady() => OnSourceInitialized(EventArgs.Empty);

        /// <summary>Applies a backdrop change.</summary>
        /// <param name="backdrop">The backdrop.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Backdrop(WindowBackdropType backdrop) => OnBackdropTypeChanged(WindowBackdropType.None, backdrop);

        /// <summary>Applies the title bar extension and reapplies the corners.</summary>
        /// <param name="extends">The new value.</param>
        internal void Extend(bool extends)
        {
            OnExtendsContentIntoTitleBarChanged(!extends, extends);
            OnCornerPreferenceChanged(WindowCornerPreference.Default, WindowCornerPreference.Round);
        }
    }
}
