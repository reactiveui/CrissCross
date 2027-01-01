// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Hosts view-model navigation in a WPF window with a Fluent title bar and optional content around the frame.</summary>
/// <seealso cref="FluentWindow" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[DebuggerDisplay("{ToString(),nq}")]
public class FluentNavigationWindow : System.Windows.Window, IFluentWindowHost, IFluentNavigationWindow, IActivatableView
{
    /// <summary>The navigate back is enabled property.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(FluentNavigationWindow),
        new(true));

    /// <summary>The navigation frame property.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(FluentNavigationWindow));

    /// <summary>The transition property.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(TransitionType),
        typeof(FluentNavigationWindow),
        new(TransitionType.Fade));

    /// <summary>The TitleIcon property.</summary>
    public static readonly DependencyProperty TitleIconProperty = DependencyProperty.Register(
        nameof(TitleIcon),
        typeof(ImageSource),
        typeof(FluentNavigationWindow));

    /// <summary>The title content property.</summary>
    public static readonly DependencyProperty TitleContentProperty = DependencyProperty.Register(
        nameof(TitleContent),
        typeof(object),
        typeof(FluentNavigationWindow));

    /// <summary>The top content property.</summary>
    public static readonly DependencyProperty TopContentProperty = DependencyProperty.Register(
        nameof(TopContent),
        typeof(object),
        typeof(FluentNavigationWindow));

    /// <summary>The left content property.</summary>
    public static readonly DependencyProperty LeftContentProperty = DependencyProperty.Register(
        nameof(LeftContent),
        typeof(object),
        typeof(FluentNavigationWindow));

    /// <summary>The right content property.</summary>
    public static readonly DependencyProperty RightContentProperty = DependencyProperty.Register(
        nameof(RightContent),
        typeof(object),
        typeof(FluentNavigationWindow));

    /// <summary>The bottom content property.</summary>
    public static readonly DependencyProperty BottomContentProperty = DependencyProperty.Register(
        nameof(BottomContent),
        typeof(object),
        typeof(FluentNavigationWindow));

    /// <summary>The title header property.</summary>
    public static readonly DependencyProperty TitleHeaderProperty = DependencyProperty.Register(
        nameof(TitleHeader),
        typeof(object),
        typeof(FluentNavigationWindow));

    /// <summary>Property for <see cref="ShowMaximize"/>.</summary>
    public static readonly DependencyProperty ShowMaximizeProperty = DependencyProperty.Register(
        nameof(ShowMaximize),
        typeof(bool),
        typeof(FluentNavigationWindow),
        new(true));

    /// <summary>Property for <see cref="ShowMinimize"/>.</summary>
    public static readonly DependencyProperty ShowMinimizeProperty = DependencyProperty.Register(
        nameof(ShowMinimize),
        typeof(bool),
        typeof(FluentNavigationWindow),
        new(true));

    /// <summary>Property for <see cref="ShowHelp"/>.</summary>
    public static readonly DependencyProperty ShowHelpProperty = DependencyProperty.Register(
        nameof(ShowHelp),
        typeof(bool),
        typeof(FluentNavigationWindow),
        new(false));

    /// <summary>Property for <see cref="ShowClose"/>.</summary>
    public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
        nameof(ShowClose),
        typeof(bool),
        typeof(FluentNavigationWindow),
        new(true));

    /// <summary>Property for <see cref="WindowCornerPreference"/>.</summary>
    public static readonly DependencyProperty WindowCornerPreferenceProperty = FluentWindow.WindowCornerPreferenceProperty.AddOwner(
        typeof(FluentNavigationWindow),
        FluentWindows.CornerPreferenceMetadata());

    /// <summary>Property for <see cref="WindowBackdropType"/>.</summary>
    public static readonly DependencyProperty WindowBackdropTypeProperty = FluentWindow.WindowBackdropTypeProperty.AddOwner(
        typeof(FluentNavigationWindow),
        FluentWindows.BackdropTypeMetadata());

    /// <summary>Property for <see cref="ExtendsContentIntoTitleBar"/>.</summary>
    public static readonly DependencyProperty ExtendsContentIntoTitleBarProperty = FluentWindow.ExtendsContentIntoTitleBarProperty.AddOwner(
        typeof(FluentNavigationWindow),
        FluentWindows.ExtendsContentIntoTitleBarMetadata());

    /// <summary>Initializes static members of the <see cref="FluentNavigationWindow"/> class.</summary>
    static FluentNavigationWindow() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(FluentNavigationWindow),
            new FrameworkPropertyMetadata(typeof(FluentNavigationWindow)));

    /// <summary>Initializes a new instance of the <see cref="FluentNavigationWindow"/> class.</summary>
    public FluentNavigationWindow() => SetResourceReference(StyleProperty, typeof(FluentNavigationWindow));

    /// <summary>Gets the frame's stream of back-navigation availability.</summary>
    /// <remarks>Read this property after the template has supplied the navigation frame.</remarks>
    public IObservable<bool?> CanNavigateBack => NavigationFrame?.CanNavigateBackObservable ?? Observable.Return<bool?>(false);

    /// <summary>Gets or sets a value indicating whether the template enables back navigation in the frame.</summary>
    /// <value>The setting passed to the frame. The default is <c>true</c>.</value>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets the icon shown in the title bar, if supplied.</summary>
    public ImageSource? TitleIcon
    {
        get => (ImageSource)GetValue(TitleIconProperty);
        set => SetValue(TitleIconProperty, value);
    }

    /// <summary>Gets or sets the custom content for the title bar's title area.</summary>
    public object? TitleContent
    {
        get => GetValue(TitleContentProperty);
        set => SetValue(TitleContentProperty, value);
    }

    /// <summary>Gets or sets the content above the navigation frame.</summary>
    public object? TopContent
    {
        get => GetValue(TopContentProperty);
        set => SetValue(TopContentProperty, value);
    }

    /// <summary>Gets or sets the content below the navigation frame.</summary>
    public object? BottomContent
    {
        get => GetValue(BottomContentProperty);
        set => SetValue(BottomContentProperty, value);
    }

    /// <summary>Gets or sets the content to the left of the navigation frame.</summary>
    public object? LeftContent
    {
        get => GetValue(LeftContentProperty);
        set => SetValue(LeftContentProperty, value);
    }

    /// <summary>Gets or sets the content to the right of the navigation frame.</summary>
    public object? RightContent
    {
        get => GetValue(RightContentProperty);
        set => SetValue(RightContentProperty, value);
    }

    /// <summary>Gets or sets the header content passed to the title bar.</summary>
    public object? TitleHeader
    {
        get => GetValue(TitleHeaderProperty);
        set => SetValue(TitleHeaderProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the maximize button.</summary>
    /// <value>The button is shown by default.</value>
    public bool ShowMaximize
    {
        get => (bool)GetValue(ShowMaximizeProperty);
        set => SetValue(ShowMaximizeProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the minimize button.</summary>
    /// <value>The button is shown by default.</value>
    public bool ShowMinimize
    {
        get => (bool)GetValue(ShowMinimizeProperty);
        set => SetValue(ShowMinimizeProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the help button.</summary>
    /// <value>The button is hidden by default.</value>
    public bool ShowHelp
    {
        get => (bool)GetValue(ShowHelpProperty);
        set => SetValue(ShowHelpProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the close button.</summary>
    /// <value>The button is shown by default.</value>
    public bool ShowClose
    {
        get => (bool)GetValue(ShowCloseProperty);
        set => SetValue(ShowCloseProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the view host supplied by the window template.</summary>
    /// <remarks>The window sets the frame when it applies the template.</remarks>
    public ViewModelRoutedViewHost NavigationFrame
    {
        get => (ViewModelRoutedViewHost)GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <summary>Gets or sets the animation the frame uses when the displayed view changes.</summary>
    /// <value>The transition to pass to the host. The default is a fade.</value>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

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

    /// <summary>Finds the template's navigation frame and registers it as the main host under the window name.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // A template may leave out the frame; the window then has nowhere to navigate and carries on.
        if (Template?.FindName(nameof(NavigationFrame), this) is not ViewModelRoutedViewHost frame)
        {
            return;
        }

        NavigationFrame = frame;
        frame.HostName = Name;
        this.SetMainNavigationHost(frame);
    }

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
