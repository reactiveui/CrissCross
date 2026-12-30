// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Designer;
#else
using CrissCross.WinUI.UI.Designer;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws the title bar of a window: an icon, a title, extra content and the window buttons.</summary>
/// <remarks>
/// The title bar replaces the one that Windows draws. Users can drag the window by it, except by the buttons and by the
/// elements in <see cref="Header"/>, <see cref="TitleContent"/> and <see cref="Content"/>.
/// </remarks>
[TemplatePart(Name = ElementIcon, Type = typeof(ContentPresenter))]
[TemplatePart(Name = ElementTitleStackPanel, Type = typeof(FrameworkElement))]
[TemplatePart(Name = ElementHelpButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementMinimizeButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementMaximizeButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementCloseButton, Type = typeof(TitleBarButton))]
[DebuggerDisplay("TitleBar: {Title}")]
public partial class TitleBar : Control, IThemeControl
{
    /// <summary>Property for <see cref="Content"/>.</summary>
    public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
        nameof(Content),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(TitleBar),
        new(null));

    /// <summary>The template part around the icon and the title.</summary>
    private const string ElementTitleStackPanel = "TitleStackPanel";

    /// <summary>The values that change.</summary>
    private TitleBarState _state;

    /// <summary>Initializes a new instance of the <see cref="TitleBar"/> class.</summary>
    public TitleBar()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(TitleBar));
        Content = [];
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<TitleBarButtonType>(OnTemplateButtonClick));
        Loaded += (_, args) => OnLoaded(args);
        Unloaded += UnloadedEvents.Create<TitleBar>(static titleBar => titleBar.Detach());
        LayoutUpdated += (_, _) => UpdateRegions();
        RightTapped += OnRightTapped;
    }

    /// <summary>Occurs when the close button is clicked, before the window closes.</summary>
    public event EventHandler<RoutedEventArgs>? CloseClicked;

    /// <summary>Occurs when the maximize or restore button is clicked.</summary>
    public event EventHandler<RoutedEventArgs>? MaximizeClicked;

    /// <summary>Occurs when the minimize button is clicked, before the window is minimized.</summary>
    public event EventHandler<RoutedEventArgs>? MinimizeClicked;

    /// <summary>Occurs when the help button is clicked.</summary>
    public event EventHandler<RoutedEventArgs>? HelpClicked;

    /// <summary>Gets or sets the icon displayed on the left.</summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the elements displayed after the title.</summary>
    public ObservableCollection<FrameworkElement> Content
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Gets or sets the action that replaces maximizing and restoring the window.</summary>
    public Action<TitleBar, Microsoft.UI.Xaml.Window>? MaximizeActionOverride { get; set; }

    /// <summary>Gets or sets the action that replaces minimizing the window.</summary>
    public Action<TitleBar, Microsoft.UI.Xaml.Window>? MinimizeActionOverride { get; set; }

    /// <summary>Gets or sets what exits the application when <see cref="ForceShutdown"/> is set.</summary>
    internal Action Shutdown { get; set; } = UiApplication.Current.Shutdown;

    /// <summary>Gets the areas of the title bar that Windows handles.</summary>
    private TitleBarRegions Regions => field ??= new(this, OnMaximizeRegionClick);

    /// <summary>Gets a value indicating whether Windows may handle the maximize button, which then offers snap layouts.</summary>
    private bool UsesNativeMaximize => ShowMaximize && CanMaximize && MaximizeActionOverride is null;

    /// <summary>Gets the window that an action replacing the default one works on.</summary>
    /// <param name="window">The window that shows the title bar, if it is registered.</param>
    /// <returns>The window.</returns>
    /// <exception cref="InvalidOperationException">The window is not registered.</exception>
    internal static Microsoft.UI.Xaml.Window RequireRegistered(Microsoft.UI.Xaml.Window? window) =>
        window ?? throw new InvalidOperationException(
            $"Register the window with {nameof(UiApplication)}.{nameof(UiApplication.RegisterWindow)} to use this action.");

    /// <summary>Converts a position in a window to the screen and shows the system menu there.</summary>
    /// <param name="windowHandle">The window.</param>
    /// <param name="position">The position in effective pixels.</param>
    /// <param name="scale">The display scale.</param>
    /// <param name="isMaximized">Whether the window is maximized.</param>
    /// <param name="show">Shows the menu at a screen position.</param>
    internal static void OpenSystemMenu(
        nint windowHandle,
        Windows.Foundation.Point position,
        double scale,
        bool isMaximized,
        Action<nint, int, int, bool> show)
    {
        var point = new ScreenPoint((int)(position.X * scale), (int)(position.Y * scale));
        if (!NativeMethods.ClientToScreen(windowHandle, ref point))
        {
            return;
        }

        show(windowHandle, point.X, point.Y, isMaximized);
    }

    /// <summary>Shows the system menu of the window at a position in it.</summary>
    /// <param name="position">The position in effective pixels.</param>
    /// <param name="show">Shows the menu at a screen position.</param>
    /// <returns><see langword="true"/> if the title bar is connected to a window.</returns>
    internal bool ShowSystemMenuAt(Windows.Foundation.Point position, Action<nint, int, int, bool> show)
    {
        if (_state.AppWindow is null)
        {
            return false;
        }

        OpenSystemMenu(
            Microsoft.UI.Win32Interop.GetWindowFromWindowId(_state.AppWindow.Id),
            position,
            WindowPlacement.GetRootScale(XamlRoot),
            IsMaximized,
            show);
        return true;
    }

    /// <summary>Connects the title bar to its window, unless a designer hosts it.</summary>
    /// <param name="isInDesignMode">Whether a designer hosts the title bar.</param>
    internal void Connect(bool isInDesignMode)
    {
        if (isInDesignMode)
        {
            return;
        }

        Detach();
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        ApplicationThemeManager.Changed += OnThemeChanged;

        var window = WindowLocator.GetWindow(this);
        _state = _state with { Window = window };
        var appWindow = WindowLocator.GetAppWindow(this);
        _state = _state with { AppWindow = appWindow };
        if (_state.AppWindow is null)
        {
            return;
        }

        if (_state.Window is not null)
        {
            _state.Window.ExtendsContentIntoTitleBar = true;
            _state.Window.SetTitleBar(this);
        }
        else
        {
            _state.AppWindow.TitleBar.ExtendsContentIntoTitleBar = true;
        }

        _state.AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Collapsed;
        _state.AppWindow.Changed += OnWindowChanged;
        IsMaximized = WindowLocator.IsMaximized(_state.AppWindow);
        Regions.Attach(_state.AppWindow);
        UpdateRegions();
    }

    /// <summary>Reports a click on the maximize button that Windows delivered.</summary>
    /// <param name="wasMaximized">Whether the window was maximized when the button went down.</param>
    internal void OnMaximizeRegionClick(bool wasMaximized)
    {
        // Windows may already have changed the window for this click.
        if (WindowLocator.IsMaximized(_state.AppWindow) != wasMaximized)
        {
            MaximizeClicked?.Invoke(this, new());
            return;
        }

        _state.MaximizeButton?.InvokeClick();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _state = _state with
        {
            Icon = GetTemplateChild(ElementIcon) as FrameworkElement,
            TitlePanel = GetTemplateChild(ElementTitleStackPanel) as FrameworkElement,
        };
        var helpButton = ReplaceButton(_state.HelpButton, ElementHelpButton);
        _state = _state with { HelpButton = helpButton };
        var minimizeButton = ReplaceButton(_state.MinimizeButton, ElementMinimizeButton);
        _state = _state with { MinimizeButton = minimizeButton };
        var maximizeButton = ReplaceButton(_state.MaximizeButton, ElementMaximizeButton);
        _state = _state with { MaximizeButton = maximizeButton };
        var closeButton = ReplaceButton(_state.CloseButton, ElementCloseButton);
        _state = _state with { CloseButton = closeButton };
        UpdateParts();
    }

    /// <summary>Connects the title bar to its window.</summary>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected virtual void OnLoaded(RoutedEventArgs e) => Connect(DesignerHelper.IsInDesignMode);

    /// <summary>Runs when the application theme changes.</summary>
    /// <param name="sender">The source of the change.</param>
    /// <param name="args">The new theme.</param>
    protected virtual void OnThemeChanged(object? sender, ThemeChangedEventArgs args) =>
        ApplicationTheme = args.CurrentApplicationTheme;

    /// <summary>Shows or hides a part.</summary>
    /// <param name="part">The part, if the template has it.</param>
    /// <param name="isVisible">Whether to show the part.</param>
    private static void SetVisible(FrameworkElement? part, bool isVisible)
    {
        if (part is null)
        {
            return;
        }

        part.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>The default and the change callback of <see cref="Title"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata TitleMetadata() =>
        new(null, static (d, _) => ((TitleBar)d).UpdateParts());

    /// <summary>The default and the change callback of <see cref="TitleContent"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata TitleContentMetadata() =>
        TitleMetadata();

    /// <summary>The default and the change callback of <see cref="ButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata ButtonsForegroundMetadata() =>
        new(null);

    /// <summary>The default and the change callback of <see cref="ButtonsBackground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata ButtonsBackgroundMetadata() =>
        ButtonsForegroundMetadata();

    /// <summary>The default and the change callback of <see cref="IsMaximized"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsMaximizedMetadata() =>
        new(false, static (d, _) => ((TitleBar)d).UpdateParts());

    /// <summary>The default and the change callback of <see cref="ShowMaximize"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata ShowMaximizeMetadata() =>
        new(true, static (d, _) => ((TitleBar)d).UpdateParts());

    /// <summary>Stops following the window and the theme.</summary>
    private void Detach()
    {
        ApplicationThemeManager.Changed -= OnThemeChanged;
        Regions.Detach();
        if (_state.AppWindow is null)
        {
            return;
        }

        _state.AppWindow.Changed -= OnWindowChanged;
        _state = _state with { AppWindow = null, Window = null };
    }

    /// <summary>Gets a button from the template and listens for its clicks.</summary>
    /// <param name="previous">The button of the earlier template, which is no longer listened to.</param>
    /// <param name="name">The name of the part.</param>
    /// <returns>The button of the new template, or null when it has none.</returns>
    private TitleBarButton? ReplaceButton(TitleBarButton? previous, string name)
    {
        if (previous is not null)
        {
            previous.Click -= OnButtonClick;
        }

        if (GetTemplateChild(name) is not TitleBarButton button)
        {
            return null;
        }

        button.Click += OnButtonClick;
        return button;
    }

    /// <summary>Applies the properties to the parts.</summary>
    private void UpdateParts()
    {
        SetVisible(_state.Icon, Icon is not null);
        SetVisible(_state.TitlePanel, Icon is not null || Title is not null || TitleContent is not null);
        SetVisible(_state.HelpButton, ShowHelp);
        SetVisible(_state.MinimizeButton, ShowMinimize);
        SetVisible(_state.MaximizeButton, ShowMaximize);
        SetVisible(_state.CloseButton, ShowClose);
        if (_state.MaximizeButton is null)
        {
            return;
        }

        _state.MaximizeButton.ButtonType = IsMaximized ? TitleBarButtonType.Restore : TitleBarButtonType.Maximize;
    }

    /// <summary>Tells Windows which areas are buttons and which take part in dragging.</summary>
    private void UpdateRegions()
    {
        if (_state.AppWindow is null)
        {
            return;
        }

        Regions.Begin();
        Regions.AddInteractive(_state.HelpButton);
        Regions.AddInteractive(_state.MinimizeButton);
        Regions.AddInteractive(_state.CloseButton);
        Regions.AddInteractive(Header as FrameworkElement);
        Regions.AddInteractive(TitleContent as FrameworkElement);
        for (var index = 0; index < Content?.Count; index++)
        {
            Regions.AddInteractive(Content[index]);
        }

        if (UsesNativeMaximize)
        {
            Regions.SetMaximize(_state.MaximizeButton);
        }
        else
        {
            Regions.AddInteractive(_state.MaximizeButton);
        }

        Regions.SetIcon(CloseWindowByDoubleClickOnIcon ? _state.Icon : null);
        Regions.Commit(_state.Window is null);
    }

    /// <summary>Shows the system menu when an element in the title bar is right-clicked.</summary>
    /// <param name="sender">The title bar.</param>
    /// <param name="e">The position of the pointer.</param>
    /// <remarks>Windows shows the menu itself for the empty parts of the title bar.</remarks>
    [ExcludeFromCodeCoverage]
    private void OnRightTapped(object sender, RightTappedRoutedEventArgs e) =>
        e.Handled = ShowSystemMenuAt(e.GetPosition(null), NativeMethods.ShowSystemMenu);

    /// <summary>Runs the command with the type of the clicked button.</summary>
    /// <param name="sender">The clicked button.</param>
    /// <param name="e">The event data.</param>
    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (TemplateButtonCommand is not ICommand command)
        {
            return;
        }

        command.Execute(((TitleBarButton)sender).ButtonType);
    }

    /// <summary>Follows the state of the window.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">What changed.</param>
    private void OnWindowChanged(AppWindow sender, AppWindowChangedEventArgs args) =>
        IsMaximized = WindowLocator.IsMaximized(sender);

    /// <summary>Raises the event of a button and performs its action.</summary>
    /// <param name="buttonType">The type of the button.</param>
    private void OnTemplateButtonClick(TitleBarButtonType buttonType)
    {
        switch (buttonType)
        {
            case TitleBarButtonType.Maximize or TitleBarButtonType.Restore:
            {
                MaximizeClicked?.Invoke(this, new());
                MaximizeWindow();
                break;
            }

            case TitleBarButtonType.Close:
            {
                CloseClicked?.Invoke(this, new());
                CloseWindow();
                break;
            }

            case TitleBarButtonType.Minimize:
            {
                MinimizeClicked?.Invoke(this, new());
                MinimizeWindow();
                break;
            }

            case TitleBarButtonType.Help:
            {
                HelpClicked?.Invoke(this, new());
                break;
            }

            default:
            {
                break;
            }
        }
    }

    /// <summary>Closes the window, or exits the application when <see cref="ForceShutdown"/> is set.</summary>
    private void CloseWindow()
    {
        if (ForceShutdown)
        {
            Shutdown();
            return;
        }

        if (_state.AppWindow is null)
        {
            return;
        }

        _ = NativeMethods.RequestClose(Microsoft.UI.Win32Interop.GetWindowFromWindowId(_state.AppWindow.Id));
    }

    /// <summary>Minimizes the window, or runs the action that replaces it.</summary>
    private void MinimizeWindow()
    {
        if (MinimizeActionOverride is { } action)
        {
            action(this, RequireRegistered(_state.Window));
            return;
        }

        if (_state.AppWindow?.Presenter is not OverlappedPresenter presenter)
        {
            return;
        }

        presenter.Minimize();
    }

    /// <summary>Maximizes or restores the window, or runs the action that replaces it.</summary>
    private void MaximizeWindow()
    {
        if (!CanMaximize)
        {
            return;
        }

        if (MaximizeActionOverride is { } action)
        {
            action(this, RequireRegistered(_state.Window));
            return;
        }

        if (_state.AppWindow?.Presenter is not OverlappedPresenter presenter)
        {
            return;
        }

        if (WindowLocator.IsMaximized(_state.AppWindow))
        {
            presenter.Restore();
        }
        else
        {
            presenter.Maximize();
        }
    }
}
