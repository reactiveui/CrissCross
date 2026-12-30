// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>WindowBackdrop</c>.</summary>
public sealed partial class WindowBackdropPropertyTests
{
    /// <summary>Verifies the answer for the running system is the rule for its Windows build.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSupported_UsesTheRunningBuild()
    {
        Gen.Enum<WindowBackdropType>().Sample(static backdrop =>
            WindowBackdrop.IsSupported(backdrop) == WindowBackdrop.IsSupported(backdrop, Environment.OSVersion.Version.Build));
        await Task.CompletedTask;
    }

    /// <summary>Verifies a window keeps its background when the backdrop cannot be applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryShowBackdrop_ThatFails_KeepsTheBackground()
    {
        var window = new Window { Background = Brushes.Red };
        Gen.Enum<WindowBackdropType>().Sample(
            backdrop => !WindowBackdrop.TryShowBackdrop(window, IntPtr.Zero, backdrop)
                && ReferenceEquals(window.Background, Brushes.Red),
            iter: 10,
            threads: 1);
        WindowBackdrop.ShowBackdropWhenReady(window, WindowBackdropType.Mica);
        await Assert.That(ReferenceEquals(window.Background, Brushes.Red)).IsTrue();
    }

    /// <summary>Verifies missing windows and handles are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithoutAWindow_ReturnFalse()
    {
        Window? none = null;
        Window unshown = new();
        bool[] answers =
        [
            WindowBackdrop.ApplyBackdrop(none, WindowBackdropType.Mica),
            WindowBackdrop.ApplyBackdrop(IntPtr.Zero, WindowBackdropType.Mica),
            WindowBackdrop.RemoveBackdrop(none),
            WindowBackdrop.RemoveBackdrop(IntPtr.Zero),
            WindowBackdrop.RemoveBackground(none),
            WindowBackdrop.RemoveTitlebarBackground(none),
            WindowBackdrop.RemoveBackground(unshown),
            WindowBackdrop.RemoveTitlebarBackground(unshown),
        ];
        await Assert.That(Array.TrueForAll(answers, static answer => !answer)).IsTrue();
    }

    /// <summary>Verifies a real window accepts removal and every backdrop.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithAWindow_Apply()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var later = WindowBackdrop.ApplyBackdrop(window, WindowBackdropType.Mica);
                window.Show();
                var handle = new WindowInteropHelper(window).Handle;
                Gen.Enum<WindowBackdropType>().Sample(
                    backdrop =>
                    {
                        _ = WindowBackdrop.ApplyBackdrop(window, backdrop);
                        _ = WindowBackdrop.ApplyBackdrop(handle, backdrop);
                        return WindowBackdrop.RemoveBackdrop(window) && WindowBackdrop.RemoveBackdrop(handle);
                    },
                    iter: 10,
                    threads: 1);
                return later
                    && WindowBackdrop.RemoveBackground(window)
                    && ReferenceEquals(window.Background, Brushes.Transparent)
                    && WindowBackdrop.RemoveTitlebarBackground(window);
            }
            finally
            {
                window.Close();
            }
        }
    }
}
