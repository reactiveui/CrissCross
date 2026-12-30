// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Shell;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the protected members of the window.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>The interop helper is made once for a window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteropHelper_IsMadeOnce()
    {
        FluentNavigationWindow window = new();
        var first = HelperOf(window);
        await Assert.That(first.Handle == IntPtr.Zero && ReferenceEquals(first, HelperOf(window))).IsTrue();
    }

    /// <summary>A window with no handle yet takes any corner and backdrop choice without changing it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerAndBackdropHooks_WithoutAHandle_KeepTheChoices()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<WindowCornerPreference>(), Gen.Enum<WindowBackdropType>(), Drawn.Of).Sample(
                static (corner, backdrop) =>
                {
                    FluentNavigationWindow window = new();
                    var keptCorner = window.WindowCornerPreference;
                    var keptBackdrop = window.WindowBackdropType;
                    CornerChanged(window, keptCorner, corner);
                    BackdropChanged(window, keptBackdrop, backdrop);
                    return window.WindowCornerPreference == keptCorner && window.WindowBackdropType == keptBackdrop;
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>Extending into the title bar, whether by the hook or at source initialization, sets the window frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleBarHooks_SizeTheBorderByTheResizeMode()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<ResizeMode>(), Gen.Bool, Drawn.Of).Sample(
                static (mode, atInitialization) =>
                {
                    FluentNavigationWindow window = new() { ResizeMode = mode };
                    if (atInitialization)
                    {
                        // Making the handle raises the source initialization.
                        _ = new WindowInteropHelper(window).EnsureHandle();
                    }
                    else
                    {
                        TitleBarChanged(window, false, true);
                    }

                    var border = WindowChrome.GetWindowChrome(window).ResizeBorderThickness;
                    var framed = window.WindowStyle == WindowStyle.SingleBorderWindow && (border == default) == (mode == ResizeMode.NoResize);
                    window.Close();
                    return framed;
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>Reads the protected interop helper.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The helper.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_InteropHelper")]
    private static extern WindowInteropHelper HelperOf(FluentNavigationWindow window);

    /// <summary>Calls the protected corner hook.</summary>
    /// <param name="window">The window.</param>
    /// <param name="oldValue">The old choice.</param>
    /// <param name="newValue">The new choice.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnCornerPreferenceChanged")]
    private static extern void CornerChanged(FluentNavigationWindow window, WindowCornerPreference oldValue, WindowCornerPreference newValue);

    /// <summary>Calls the protected backdrop hook.</summary>
    /// <param name="window">The window.</param>
    /// <param name="oldValue">The old choice.</param>
    /// <param name="newValue">The new choice.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnBackdropTypeChanged")]
    private static extern void BackdropChanged(FluentNavigationWindow window, WindowBackdropType oldValue, WindowBackdropType newValue);

    /// <summary>Calls the protected title bar hook.</summary>
    /// <param name="window">The window.</param>
    /// <param name="oldValue">The old choice.</param>
    /// <param name="newValue">The new choice.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnExtendsContentIntoTitleBarChanged")]
    private static extern void TitleBarChanged(FluentNavigationWindow window, bool oldValue, bool newValue);
}
