// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>UnsafeNativeMethods</c>.</summary>
public sealed partial class UnsafeNativeMethodsPropertyTests
{
    /// <summary>Verifies every call refuses a missing window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithoutAWindow_ReturnFalse()
    {
        Window? none = null;
        bool[] answers =
        [
            UnsafeNativeMethods.ApplyWindowCornerPreference(none!, WindowCornerPreference.Round),
            UnsafeNativeMethods.ApplyWindowDarkMode(none),
            UnsafeNativeMethods.RemoveWindowDarkMode(none),
            UnsafeNativeMethods.RemoveWindowTitlebarContents(none),
            UnsafeNativeMethods.IsWindowHasLegacyMica(none),
            UnsafeNativeMethods.ApplyWindowLegacyMicaEffect(none),
            UnsafeNativeMethods.ApplyWindowLegacyAcrylicEffect(none),
            UnsafeNativeMethods.RemoveWindowCaption(none!),
            UnsafeNativeMethods.ExtendClientAreaIntoTitleBar(none!),
        ];
        await Assert.That(Array.TrueForAll(answers, static answer => !answer)).IsTrue();
    }

    /// <summary>Verifies every call refuses the empty handle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithoutAHandle_ReturnFalse()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<WindowCornerPreference>(), Gen.Enum<WindowBackdropType>(), Drawn.Of).Sample(
                static (corner, backdrop) =>
                {
                    var none = IntPtr.Zero;
                    bool[] answers =
                    [
                        UnsafeNativeMethods.ApplyWindowCornerPreference(none, corner),
                        UnsafeNativeMethods.ApplyWindowDarkMode(none),
                        UnsafeNativeMethods.RemoveWindowDarkMode(none),
                        UnsafeNativeMethods.RemoveWindowTitlebarContents(none),
                        UnsafeNativeMethods.ApplyWindowBackdrop(none, backdrop),
                        UnsafeNativeMethods.IsWindowHasBackdrop(none, backdrop),
                        UnsafeNativeMethods.IsWindowHasLegacyMica(none),
                        UnsafeNativeMethods.ApplyWindowLegacyMicaEffect(none),
                        UnsafeNativeMethods.ApplyWindowLegacyAcrylicEffect(none),
                        UnsafeNativeMethods.RemoveWindowCaption(none),
                        UnsafeNativeMethods.ExtendClientAreaIntoTitleBar(none),
                        UnsafeNativeMethods.IsValidWindow(none),
                    ];
                    return Array.TrueForAll(answers, static answer => !answer);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the calls accept a real window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithAWindow_AreAccepted()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                bool[] answers =
                [
                    UnsafeNativeMethods.IsValidWindow(handle),
                    UnsafeNativeMethods.ApplyWindowCornerPreference(window, WindowCornerPreference.Round),
                    UnsafeNativeMethods.ApplyWindowDarkMode(window),
                    UnsafeNativeMethods.RemoveWindowDarkMode(window),
                    UnsafeNativeMethods.ApplyWindowLegacyMicaEffect(window),
                    UnsafeNativeMethods.ApplyWindowLegacyAcrylicEffect(window),
                    UnsafeNativeMethods.RemoveWindowCaption(window),

                    // Windows extends the frame only on a desktop with composition.
                    UnsafeNativeMethods.ExtendClientAreaIntoTitleBar(window) == UnsafeNativeMethods.IsCompositionEnabled(),
                    UnsafeNativeMethods.RemoveWindowTitlebarContents(window),
                ];
                var color = UnsafeNativeMethods.GetDwmColor();

                // These answers depend on the Windows version and desktop settings, so only the calls are checked.
                _ = UnsafeNativeMethods.IsCompositionEnabled();
                _ = UnsafeNativeMethods.IsWindowHasLegacyMica(window);
                _ = UnsafeNativeMethods.IsWindowHasBackdrop(handle, WindowBackdropType.None);
                return color.A == byte.MaxValue && Array.TrueForAll(answers, static answer => answer);
            }
            finally
            {
                window.Close();
            }
        }
    }
}
