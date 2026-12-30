// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Shell;
#if REACTIVELIST_REACTIVE
using ApplicationTheme = CrissCross.Reactive.WPF.UI.Appearance.ApplicationTheme;
#else
using ApplicationTheme = CrissCross.WPF.UI.Appearance.ApplicationTheme;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The behavior the fluent windows share.</summary>
internal static class FluentWindows
{
    /// <summary>The width of the border that resizes the window.</summary>
    private const double ResizeBorderThickness = 4D;

    /// <summary>The metadata of the corner preference.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata CornerPreferenceMetadata() => new(WindowCornerPreference.Round, OnCornerPreferenceChanged);

    /// <summary>The metadata of the backdrop.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata BackdropTypeMetadata() => new(WindowBackdropType.None, OnBackdropTypeChanged);

    /// <summary>The metadata of the title bar choice.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata ExtendsContentIntoTitleBarMetadata() => new(false, OnExtendsContentIntoTitleBarChanged);

    /// <summary>Applies every setting once the window has a handle.</summary>
    /// <param name="window">The window.</param>
    internal static void ApplyAll(IFluentWindowHost window)
    {
        window.ChangeCornerPreference(default, window.WindowCornerPreference);
        window.ChangeExtendsContentIntoTitleBar(default, window.ExtendsContentIntoTitleBar);
        window.ChangeBackdropType(default, window.WindowBackdropType);
    }

    /// <summary>Rounds the corners of a window that has a handle.</summary>
    /// <param name="handle">The window handle.</param>
    /// <param name="preference">How to round them.</param>
    internal static void ApplyCornerPreference(IntPtr handle, WindowCornerPreference preference)
    {
        if (handle == IntPtr.Zero)
        {
            return;
        }

        _ = UnsafeNativeMethods.ApplyWindowCornerPreference(handle, preference);
    }

    /// <summary>Shows or removes the backdrop of a window that has a handle.</summary>
    /// <param name="window">The window.</param>
    /// <param name="handle">The window handle.</param>
    /// <param name="requested">The backdrop asked for.</param>
    /// <param name="extendsIntoTitleBar">Whether the content reaches into the title bar, which a backdrop needs.</param>
    /// <exception cref="InvalidOperationException">A backdrop is asked for and the content stays out of the title bar.</exception>
    internal static void ApplyBackdrop(System.Windows.Window window, IntPtr handle, WindowBackdropType requested, bool extendsIntoTitleBar)
    {
        var backdrop = FluentWindow.BackdropFor(Appearance.ApplicationThemeManager.GetAppTheme(), requested);
        if (handle == IntPtr.Zero)
        {
            return;
        }

        if (backdrop == WindowBackdropType.None)
        {
            _ = WindowBackdrop.RemoveBackdrop(window);
            return;
        }

        if (!extendsIntoTitleBar)
        {
            throw new InvalidOperationException("Cannot apply backdrop effect if ExtendsContentIntoTitleBar is false.");
        }

        if (!WindowBackdrop.IsSupported(backdrop) || !WindowBackdrop.TryShowBackdrop(window, handle, backdrop))
        {
            return;
        }

        _ = WindowBackdrop.RemoveTitlebarBackground(window);
    }

    /// <summary>Takes the system title bar off a window so that its content can reach there.</summary>
    /// <param name="window">The window.</param>
    internal static void ExtendIntoTitleBar(System.Windows.Window window)
    {
        window.WindowStyle = WindowStyle.SingleBorderWindow;
        WindowChrome.SetWindowChrome(
            window,
            new WindowChrome
            {
                CaptionHeight = 0,
                CornerRadius = default,
                GlassFrameThickness = new(-1),
                ResizeBorderThickness = window.ResizeMode == ResizeMode.NoResize ? default : new Thickness(ResizeBorderThickness),
                UseAeroCaptionButtons = false,
            });

        _ = UnsafeNativeMethods.RemoveWindowTitlebarContents(window);
    }

    /// <summary>Passes a change to the window.</summary>
    /// <param name="d">The window.</param>
    /// <param name="e">The change.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void OnCornerPreferenceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((IFluentWindowHost)d).ChangeCornerPreference((WindowCornerPreference)e.OldValue, (WindowCornerPreference)e.NewValue);

    /// <summary>Passes a change to the window.</summary>
    /// <param name="d">The window.</param>
    /// <param name="e">The change.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void OnBackdropTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((IFluentWindowHost)d).ChangeBackdropType((WindowBackdropType)e.OldValue, (WindowBackdropType)e.NewValue);

    /// <summary>Passes a change to the window.</summary>
    /// <param name="d">The window.</param>
    /// <param name="e">The change.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void OnExtendsContentIntoTitleBarChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((IFluentWindowHost)d).ChangeExtendsContentIntoTitleBar((bool)e.OldValue, (bool)e.NewValue);
}
