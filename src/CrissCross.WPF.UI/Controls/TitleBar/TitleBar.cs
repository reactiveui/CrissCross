// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Designer;
#else
using CrissCross.WPF.UI.Designer;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Custom navigation buttons for the window.</summary>
[TemplatePart(Name = ElementIcon, Type = typeof(System.Windows.Controls.Image))]
[TemplatePart(Name = ElementHelpButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementMinimizeButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementMaximizeButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementRestoreButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementCloseButton, Type = typeof(TitleBarButton))]
[DebuggerDisplay("{ToString(),nq}")]
public partial class TitleBar : Control, IThemeControl
{
    /// <summary>The content property.</summary>
    public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
        nameof(Content),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(TitleBar));

    /// <summary>Routed event for <see cref="CloseClicked"/>.</summary>
    public static readonly RoutedEvent CloseClickedEvent = EventManager.RegisterRoutedEvent(
        nameof(CloseClicked),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(TitleBar));

    /// <summary>Routed event for <see cref="MaximizeClicked"/>.</summary>
    public static readonly RoutedEvent MaximizeClickedEvent = EventManager.RegisterRoutedEvent(
        nameof(MaximizeClicked),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(TitleBar));

    /// <summary>Routed event for <see cref="MinimizeClicked"/>.</summary>
    public static readonly RoutedEvent MinimizeClickedEvent = EventManager.RegisterRoutedEvent(
        nameof(MinimizeClicked),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(TitleBar));

    /// <summary>Routed event for <see cref="HelpClicked"/>.</summary>
    public static readonly RoutedEvent HelpClickedEvent = EventManager.RegisterRoutedEvent(
        nameof(HelpClicked),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(TitleBar));

    /// <summary>The template part name for the restore button.</summary>
    private const string ElementRestoreButton = "PART_RestoreButton";

    /// <summary>Provides the number of title bar buttons tracked by the control.</summary>
    private const int TitleBarButtonCount = 4;

    /// <summary>Provides the maximize button index.</summary>
    private const int MaximizeButtonIndex = 0;

    /// <summary>Provides the minimize button index.</summary>
    private const int MinimizeButtonIndex = 1;

    /// <summary>Provides the close button index.</summary>
    private const int CloseButtonIndex = 2;

    /// <summary>Provides the help button index.</summary>
    private const int HelpButtonIndex = 3;

    /// <summary>The system display scale, read once for the process.</summary>
    private static TitleBarDpiState _dpi;

    /// <summary>The title bar buttons that receive native mouse messages. Maximize and restore share a slot.</summary>
    private readonly TitleBarButton?[] _buttons = new TitleBarButton?[TitleBarButtonCount];

    /// <summary>The values that change while the instance is in use.</summary>
    private TitleBarState _state = new() { CurrentWindow = null!, Icon = null! };

    /// <summary>Initializes a new instance of the <see cref="TitleBar"/> class.</summary>
    public TitleBar() => Content = [];

    /// <summary>Event triggered after clicking close button.</summary>
    public event EventHandler<RoutedEventArgs> CloseClicked
    {
        add => AddHandler(CloseClickedEvent, value);
        remove => RemoveHandler(CloseClickedEvent, value);
    }

    /// <summary>Event triggered after clicking maximize or restore button.</summary>
    public event EventHandler<RoutedEventArgs> MaximizeClicked
    {
        add => AddHandler(MaximizeClickedEvent, value);
        remove => RemoveHandler(MaximizeClickedEvent, value);
    }

    /// <summary>Event triggered after clicking minimize button.</summary>
    public event EventHandler<RoutedEventArgs> MinimizeClicked
    {
        add => AddHandler(MinimizeClickedEvent, value);
        remove => RemoveHandler(MinimizeClickedEvent, value);
    }

    /// <summary>Event triggered after clicking help button</summary>
    public event EventHandler<RoutedEventArgs> HelpClicked
    {
        add => AddHandler(HelpClickedEvent, value);
        remove => RemoveHandler(HelpClickedEvent, value);
    }

    /// <summary>Gets or sets titlebar icon.</summary>
    public IIconElement? Icon
    {
        get => (IIconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the content.</summary>
    /// <value>
    /// The content.
    /// </value>
    public ObservableCollection<FrameworkElement> Content
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Gets or sets lets you override the behavior of the Maximize/Restore button with an Action.</summary>
    public Action<TitleBar, System.Windows.Window>? MaximizeActionOverride { get; set; }

    /// <summary>Gets or sets lets you override the behavior of the Minimize button with an Action.</summary>
    public Action<TitleBar, System.Windows.Window>? MinimizeActionOverride { get; set; }

    /// <summary>
    /// Invoked whenever application code or an internal process,
    /// such as a rebuilding layout pass, calls the ApplyTemplate method.
    /// </summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // The template can be applied more than once; the menu must still open only once per click.
        MouseRightButtonUp -= TitleBar_MouseRightButtonUp;
        MouseRightButtonUp += TitleBar_MouseRightButtonUp;
        var icon = FindPart<ContentPresenter>(ElementIcon);
        _state = _state with { Icon = icon };

        var helpButton = FindPart<TitleBarButton>(ElementHelpButton);
        var minimizeButton = FindPart<TitleBarButton>(ElementMinimizeButton);
        var maximizeButton = FindPart<TitleBarButton>(ElementMaximizeButton);
        var closeButton = FindPart<TitleBarButton>(ElementCloseButton);

        _buttons[MaximizeButtonIndex] = maximizeButton;
        _buttons[MinimizeButtonIndex] = minimizeButton;
        _buttons[CloseButtonIndex] = closeButton;
        _buttons[HelpButtonIndex] = helpButton;
    }

    /// <summary>Does what the close button asks.</summary>
    /// <param name="force">Whether the whole application shuts down.</param>
    /// <param name="shutDown">Shuts the application down.</param>
    /// <param name="close">Closes the window.</param>
    internal static void CloseOrShutDown(bool force, Action shutDown, Action close)
    {
        if (force)
        {
            shutDown();
            return;
        }

        close();
    }

    /// <summary>Follows the window a loaded title bar is in.</summary>
    /// <param name="titleBar">The title bar.</param>
    /// <param name="window">The window, or null inside a designer.</param>
    internal static void Attach(TitleBar titleBar, System.Windows.Window? window)
    {
        if (window is null)
        {
            return;
        }

        titleBar._state = titleBar._state with { CurrentWindow = window };
        titleBar.AddWindowEvents(window);
    }

    /// <summary>Finds the window a title bar follows. Inside a designer there is none.</summary>
    /// <param name="titleBar">The title bar.</param>
    /// <param name="designing">Whether the bar is shown by a designer.</param>
    /// <returns>The window, or null in a designer.</returns>
    /// <exception cref="ArgumentNullException">The bar is in no window outside a designer.</exception>
    internal static System.Windows.Window? HostWindow(DependencyObject titleBar, bool designing) =>
        designing ? null : System.Windows.Window.GetWindow(titleBar) ?? throw new ArgumentNullException("Window is null");

    /// <summary>Routes a native mouse message to the title bar's buttons and identifies the caption and system menu.</summary>
    /// <param name="buttons">The bar's buttons; missing ones are null.</param>
    /// <param name="parts">The parts that decide the caption and system menu.</param>
    /// <param name="msg">The native window message identifier.</param>
    /// <param name="longParameter">The native message parameter that carries the pointer position for hit tests.</param>
    /// <param name="handled">Set to <see langword="true"/> when the title bar handles the message; otherwise unchanged.</param>
    /// <returns>The native hit-test code, or zero when the message has no hit-test result.</returns>
    internal static IntPtr HandleWindowMessage(TitleBarButton?[] buttons, in TitleBarFrameParts parts, int msg, IntPtr longParameter, ref bool handled)
    {
        if (!IsFrameMessage(msg))
        {
            return IntPtr.Zero;
        }

        var message = (User32.WindowMessage)msg;

        if (TryHandleButtonHook(buttons, message, longParameter, out var handledButtonResult))
        {
            handled = true;
            return handledButtonResult;
        }

        if (message != User32.WindowMessage.NCHITTEST || FrameHit(parts, longParameter) is not { } hit)
        {
            return IntPtr.Zero;
        }

        handled = true;
        return (IntPtr)hit;
    }

    /// <summary>Gets whether a window message is one that the title bar answers.</summary>
    /// <param name="msg">The native window message identifier.</param>
    /// <returns><see langword="true"/> for the non-client hit test, mouse leave and left button messages.</returns>
    internal static bool IsFrameMessage(int msg) => (User32.WindowMessage)msg
        is User32.WindowMessage.NCHITTEST
        or User32.WindowMessage.NCMOUSELEAVE
        or User32.WindowMessage.NCLBUTTONDOWN
        or User32.WindowMessage.NCLBUTTONUP;

    /// <summary>Gets where to open the system menu, in device-independent units.</summary>
    /// <param name="screen">The pointer position in screen pixels.</param>
    /// <param name="scale">The display scale of the title bar.</param>
    /// <returns>The position of the menu.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Point SystemMenuPoint(Point screen, DpiScale scale) =>
        new(screen.X / scale.DpiScaleX, screen.Y / scale.DpiScaleY);

    /// <summary>Determines whether the pointer is over content that takes the mouse itself.</summary>
    /// <param name="content">The header or title content.</param>
    /// <param name="longParameter">The packed screen position of the pointer.</param>
    /// <returns><see langword="true"/> if the content is an element under the pointer; otherwise, <see langword="false"/>.</returns>
    internal static bool IsOverContent(object? content, IntPtr longParameter) =>
        content is UIElement element && element.IsMouseOverElement(longParameter);

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        ApplicationThemeManager.Changed += OnThemeChanged;
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<TitleBarButtonType>(OnTemplateButtonClick));
        if (_dpi.Scale is null)
        {
            var scale = VisualTreeHelper.GetDpi(this);
            _dpi = _dpi with { Scale = scale };
        }

        Loaded += (_, args) =>
        {
            // Unloading stops following the theme, so a reloaded title bar follows it again.
            ApplicationThemeManager.Changed -= OnThemeChanged;
            ApplicationThemeManager.Changed += OnThemeChanged;
            ApplicationTheme = ApplicationThemeManager.GetAppTheme();
            OnLoaded(args);
        };
        Unloaded += (_, _) => OnUnloaded();
    }

    /// <summary>Called when [loaded].</summary>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    /// <exception cref="ArgumentNullException">Window is null.</exception>
    protected virtual void OnLoaded(RoutedEventArgs e) => Attach(this, HostWindow(this, DesignerHelper.IsInDesignMode));

    /// <summary>This virtual method is triggered when the app's theme changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    protected virtual void OnThemeChanged(object? sender, ThemeChangedEventArgs args)
    {
        Debug.WriteLine(
            $"INFO | {typeof(TitleBar)} received theme -  {args.CurrentApplicationTheme}",
            "CrissCross.WPF.UI.TitleBar");

        ApplicationTheme = args.CurrentApplicationTheme;
    }

    /// <summary>Ends the whole application, as the close button asks when shutdown is forced.</summary>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ShutDownApplication() => UiApplication.Current.Shutdown();

    /// <summary>Removes hover state from all buttons except the active button.</summary>
    /// <param name="buttons">The bar's buttons.</param>
    /// <param name="activeButton">The active button.</param>
    private static void RemoveHoverFromOtherButtons(TitleBarButton?[] buttons, TitleBarButton activeButton)
    {
        foreach (var button in buttons)
        {
            if (button is not null && !ReferenceEquals(button, activeButton) && button.IsHovered && activeButton.IsHovered)
            {
                button.RemoveHover();
            }
        }
    }

    /// <summary>Tries to handle a hook message with a title bar button.</summary>
    /// <param name="buttons">The bar's buttons.</param>
    /// <param name="message">The window message.</param>
    /// <param name="longParameter">The message long parameter.</param>
    /// <param name="result">The result pointer.</param>
    /// <returns><c>true</c> if a button handled the hook; otherwise, <c>false</c>.</returns>
    private static bool TryHandleButtonHook(TitleBarButton?[] buttons, User32.WindowMessage message, IntPtr longParameter, out IntPtr result)
    {
        foreach (var button in buttons)
        {
            if (button is null || !button.ReactToHwndHook(message, longParameter, out result))
            {
                continue;
            }

            RemoveHoverFromOtherButtons(buttons, button);
            return true;
        }

        result = IntPtr.Zero;
        return false;
    }

    /// <summary>Finds which part of the window frame the bar stands for at a position.</summary>
    /// <param name="parts">The parts of the bar.</param>
    /// <param name="longParameter">The packed screen position of the pointer.</param>
    /// <returns>The system menu or the caption, or null where the bar leaves the message alone.</returns>
    private static User32.HitTest? FrameHit(in TitleBarFrameParts parts, IntPtr longParameter)
    {
        if (parts.IconIsSystemMenu && parts.Icon?.IsMouseOverElement(longParameter) == true)
        {
            return User32.HitTest.HTSYSMENU;
        }

        return parts.Bar.IsMouseOverElement(longParameter)
            && !IsOverContent(parts.Header, longParameter)
            && !IsOverContent(parts.TitleContent, longParameter)
            ? User32.HitTest.HTCAPTION
            : null;
    }

    /// <summary>The default and the change callback of <see cref="Title"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata TitleMetadata() =>
        new(null);

    /// <summary>The default and the change callback of <see cref="TitleContent"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata TitleContentMetadata() =>
        TitleMetadata();

    /// <summary>The default and the change callback of <see cref="ButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata ButtonsForegroundMetadata() =>
        new(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits);

    /// <summary>The default and the change callback of <see cref="ButtonsBackground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata ButtonsBackgroundMetadata() =>
        new(SystemColors.ControlBrush, FrameworkPropertyMetadataOptions.Inherits);

    /// <summary>The default and the change callback of <see cref="IsMaximized"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsMaximizedMetadata() =>
        new(false);

    /// <summary>The default and the change callback of <see cref="ShowMaximize"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata ShowMaximizeMetadata() =>
        new(true);

    /// <summary>Show 'SystemMenu' on mouse right button up.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    [ExcludeFromCodeCoverage]
    private void TitleBar_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        var point = PointToScreen(e.GetPosition(this));
        SystemCommands.ShowSystemMenu(_state.CurrentWindow, SystemMenuPoint(point, _dpi.Scale!.Value));
    }

    /// <summary>Stops listening for application theme changes when the title bar unloads.</summary>
    private void OnUnloaded()
    {
        ApplicationThemeManager.Changed -= OnThemeChanged;
        RemoveWindowEvents();
    }

    /// <summary>Closes the host window or shuts down the application when <see cref="ForceShutdown"/> is enabled.</summary>
    private void CloseWindow()
    {
        Debug.WriteLine(
            $"INFO | {typeof(TitleBar)}.CloseWindow:ForceShutdown -  {ForceShutdown}",
            "CrissCross.WPF.UI.TitleBar");

        CloseOrShutDown(ForceShutdown, ShutDownApplication, _state.CurrentWindow.Close);
    }

    /// <summary>Minimizes the host window unless a custom minimize action replaces the default.</summary>
    private void MinimizeWindow()
    {
        if (MinimizeActionOverride is not null)
        {
            MinimizeActionOverride(this, _state.CurrentWindow);

            return;
        }

        _state.CurrentWindow.WindowState = WindowState.Minimized;
    }

    /// <summary>Toggles the host window between normal and maximized when <see cref="CanMaximize"/> is enabled.</summary>
    /// <remarks>A custom maximize action replaces the default toggle.</remarks>
    private void MaximizeWindow()
    {
        if (!CanMaximize)
        {
            return;
        }

        if (MaximizeActionOverride is not null)
        {
            MaximizeActionOverride(this, _state.CurrentWindow);

            return;
        }

        if (_state.CurrentWindow.WindowState == WindowState.Normal)
        {
            IsMaximized = true;
            _state.CurrentWindow.WindowState = WindowState.Maximized;
        }
        else
        {
            IsMaximized = false;
            _state.CurrentWindow.WindowState = WindowState.Normal;
        }
    }

    /// <summary>Updates the title bar's maximized state when the host window changes state.</summary>
    /// <param name="sender">The window that raised the event.</param>
    /// <param name="e">The state change event data.</param>
    private void OnParentWindowStateChanged(object? sender, EventArgs e)
    {
        if (IsMaximized == (_state.CurrentWindow.WindowState == WindowState.Maximized))
        {
            return;
        }

        IsMaximized = _state.CurrentWindow.WindowState == WindowState.Maximized;
    }

    /// <summary>Raises the event for the clicked title bar button and performs its window action, if any.</summary>
    /// <param name="buttonType">The role of the clicked button. The unknown role does nothing.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="buttonType"/> is not a defined button role.</exception>
    private void OnTemplateButtonClick(TitleBarButtonType buttonType) =>
        _ = buttonType switch
        {
            TitleBarButtonType.Maximize or TitleBarButtonType.Restore => RaiseMaximizeAndReturnTrue(),
            TitleBarButtonType.Close => RaiseCloseAndReturnTrue(),
            TitleBarButtonType.Minimize => RaiseMinimizeAndReturnTrue(),
            TitleBarButtonType.Help => RaiseHelpAndReturnTrue(),
            TitleBarButtonType.Unknown => false,
            _ => throw new ArgumentOutOfRangeException(nameof(buttonType), buttonType, null),
        };

    /// <summary>Raises the maximize command and reports the button as handled.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool RaiseMaximizeAndReturnTrue()
    {
        RaiseEvent(new(MaximizeClickedEvent, this));
        MaximizeWindow();
        return true;
    }

    /// <summary>Raises the close command and reports the button as handled.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool RaiseCloseAndReturnTrue()
    {
        RaiseEvent(new(CloseClickedEvent, this));
        CloseWindow();
        return true;
    }

    /// <summary>Raises the minimize command and reports the button as handled.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool RaiseMinimizeAndReturnTrue()
    {
        RaiseEvent(new(MinimizeClickedEvent, this));
        MinimizeWindow();
        return true;
    }

    /// <summary>Raises the help command and reports the button as handled.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool RaiseHelpAndReturnTrue()
    {
        RaiseEvent(new(HelpClickedEvent, this));
        return true;
    }

    /// <summary>Starts listening for window state changes and native mouse messages.</summary>
    /// <param name="window">The host window whose events and native messages to listen for.</param>
    /// <exception cref="ArgumentNullException">The host window has no associated WPF window source.</exception>
    /// <remarks>Attach the native hook after the window renders its content to support sizing to content.</remarks>
    private void AddWindowEvents(System.Windows.Window window)
    {
        // The bar can be loaded again, in the same window or another, and listens to each only once.
        RemoveWindowEvents();
        window.StateChanged += OnParentWindowStateChanged;
        var handle = new WindowInteropHelper(window).Handle;
        var windowSource = HwndSource.FromHwnd(handle)!;

        // The hook sees every message of the window, so the parts are only read for the messages the frame answers.
        HwndSourceHook hook = (IntPtr _, int msg, IntPtr _, IntPtr longParameter, ref bool handled) =>
            IsFrameMessage(msg)
                ? HandleWindowMessage(_buttons, new(this, _state.Icon, CloseWindowByDoubleClickOnIcon, Header, TitleContent), msg, longParameter, ref handled)
                : IntPtr.Zero;
        _state = _state with { WindowSource = windowSource, WindowHook = hook };
        windowSource.AddHook(hook);
        _state = _state with { ListenedWindow = window };
    }

    /// <summary>Stops listening to the window the bar was last loaded in.</summary>
    private void RemoveWindowEvents()
    {
        _state.ListenedWindow?.StateChanged -= OnParentWindowStateChanged;
        _state = _state with { ListenedWindow = null };
        if (_state.WindowSource is { IsDisposed: false })
        {
            _state.WindowSource.RemoveHook(_state.WindowHook);
        }

        _state = _state with { WindowSource = null, WindowHook = null };
    }

    /// <summary>Gets a part of the template.</summary>
    /// <typeparam name="T">The type of the part.</typeparam>
    /// <param name="name">The name of the part.</param>
    /// <returns>The part, or null when the template has none of that name and type.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private T? FindPart<T>(string name)
        where T : DependencyObject => GetTemplateChild(name) as T;
}
