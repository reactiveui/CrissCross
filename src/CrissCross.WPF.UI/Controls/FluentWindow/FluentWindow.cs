// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Shell;
using CrissCross.ControlRules;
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

/// <summary>Provides a WPF window with Fluent chrome, corner options and Windows backdrop effects.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(FluentWindow), "FluentWindow.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public class FluentWindow : System.Windows.Window, IFluentWindowHost
{
    /// <summary>Property for <see cref="WindowCornerPreference"/>.</summary>
    public static readonly DependencyProperty WindowCornerPreferenceProperty = DependencyProperty.Register(
        nameof(WindowCornerPreference),
        typeof(WindowCornerPreference),
        typeof(FluentWindow),
        FluentWindows.CornerPreferenceMetadata());

    /// <summary>Property for <see cref="WindowBackdropType"/>.</summary>
    public static readonly DependencyProperty WindowBackdropTypeProperty = DependencyProperty.Register(
        nameof(WindowBackdropType),
        typeof(WindowBackdropType),
        typeof(FluentWindow),
        FluentWindows.BackdropTypeMetadata());

    /// <summary>Property for <see cref="ExtendsContentIntoTitleBar"/>.</summary>
    public static readonly DependencyProperty ExtendsContentIntoTitleBarProperty = DependencyProperty.Register(
        nameof(ExtendsContentIntoTitleBar),
        typeof(bool),
        typeof(FluentWindow),
        FluentWindows.ExtendsContentIntoTitleBarMetadata());

    /// <summary>Initializes static members of the <see cref="FluentWindow"/> class.</summary>
    static FluentWindow() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(FluentWindow),
            new FrameworkPropertyMetadata(typeof(FluentWindow)));

    /// <summary>Initializes a new instance of the <see cref="FluentWindow"/> class.</summary>
    public FluentWindow() => SetResourceReference(StyleProperty, typeof(FluentWindow));

    /// <summary>Gets or sets how the corners of the window are rounded.</summary>
    public WindowCornerPreference WindowCornerPreference
    {
        get => (WindowCornerPreference)GetValue(WindowCornerPreferenceProperty);
        set => SetValue(WindowCornerPreferenceProperty, value);
    }

    /// <summary>Gets or sets the backdrop material of the window.</summary>
    public WindowBackdropType WindowBackdropType
    {
        get => (WindowBackdropType)GetValue(WindowBackdropTypeProperty);
        set => SetValue(WindowBackdropTypeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the content reaches into the title bar.</summary>
    public bool ExtendsContentIntoTitleBar
    {
        get => (bool)GetValue(ExtendsContentIntoTitleBarProperty);
        set => SetValue(ExtendsContentIntoTitleBarProperty, BooleanBoxes.Of(value));
    }

    /// <inheritdoc />
    string ICanShowMessages.Owner => Name;

    /// <summary>Gets the helper that holds the window handle.</summary>
    protected WindowInteropHelper InteropHelper => field ??= new WindowInteropHelper(this);

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IFluentWindowHost.ChangeCornerPreference(WindowCornerPreference oldValue, WindowCornerPreference newValue) =>
        OnCornerPreferenceChanged(oldValue, newValue);

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IFluentWindowHost.ChangeBackdropType(WindowBackdropType oldValue, WindowBackdropType newValue) =>
        OnBackdropTypeChanged(oldValue, newValue);

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IFluentWindowHost.ChangeExtendsContentIntoTitleBar(bool oldValue, bool newValue) =>
        OnExtendsContentIntoTitleBarChanged(oldValue, newValue);

    /// <summary>Gets the backdrop a theme allows: high contrast allows none.</summary>
    /// <param name="theme">The theme of the application.</param>
    /// <param name="requested">The backdrop asked for.</param>
    /// <returns>The backdrop to apply.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static WindowBackdropType BackdropFor(ApplicationTheme theme, WindowBackdropType requested) =>
        theme == ApplicationTheme.HighContrast ? WindowBackdropType.None : requested;

    /// <inheritdoc />
    protected override void OnSourceInitialized(EventArgs e)
    {
        FluentWindows.ApplyAll(this);
        base.OnSourceInitialized(e);
    }

    /// <summary>Runs when the corner preference changes.</summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    protected virtual void OnCornerPreferenceChanged(WindowCornerPreference oldValue, WindowCornerPreference newValue) =>
        FluentWindows.ApplyCornerPreference(InteropHelper.Handle, newValue);

    /// <summary>Runs when the backdrop changes.</summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    protected virtual void OnBackdropTypeChanged(WindowBackdropType oldValue, WindowBackdropType newValue) =>
        FluentWindows.ApplyBackdrop(this, InteropHelper.Handle, newValue, ExtendsContentIntoTitleBar);

    /// <summary>Runs when the title bar choice changes.</summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    protected virtual void OnExtendsContentIntoTitleBarChanged(bool oldValue, bool newValue) =>
        FluentWindows.ExtendIntoTitleBar(this);
}
