// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using System.Windows.Media.Animation;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI.Controls;
#endif
using ReactiveUI.Hosting.Extensions.Wpf;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
#else
using CrissCross;
#endif

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Windows.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Windows.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Represents a Modern UI styled window.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class ModernWindow : System.Windows.Window, IModernWindowHost
{
    /// <summary>The application bar enabled property.</summary>
    public static readonly DependencyProperty AppBarEnabledProperty = DependencyProperty.Register(
        nameof(AppBarEnabled),
        typeof(bool),
        typeof(ModernWindow),
        new(true));

    /// <summary>Holds AppBar open until explicitly closed.</summary>
    public static readonly DependencyProperty AppBarIsStickyProperty = DependencyProperty.Register(
        nameof(AppBarIsSticky),
        typeof(bool),
        typeof(ModernWindow),
        new(false));

    /// <summary>Recommended Height 88.</summary>
    public static readonly DependencyProperty AppBarLeftProperty = DependencyProperty.Register(
        nameof(AppBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>Recommended Height 88.</summary>
    public static readonly DependencyProperty AppBarRightProperty = DependencyProperty.Register(
        nameof(AppBarRight),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>Identifies the BackgroundContent dependency property.</summary>
    public static readonly DependencyProperty BackgroundContentProperty = DependencyProperty.Register(
        nameof(BackgroundContent),
        typeof(object),
        typeof(ModernWindow));

    /// <summary>The foreground content property.</summary>
    public static readonly DependencyProperty ForegroundContentProperty = DependencyProperty.Register(
        nameof(ForegroundContent),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>Identifies the IsTitleVisible dependency property.</summary>
    public static readonly DependencyProperty IsTitleVisibleProperty = DependencyProperty.Register(
        nameof(IsTitleVisible),
        typeof(bool),
        typeof(ModernWindow),
        new(false));

    /// <summary>Identifies the LogoData dependency property.</summary>
    public static readonly DependencyProperty LogoDataProperty = DependencyProperty.Register(
        nameof(LogoData),
        typeof(Geometry),
        typeof(ModernWindow));

    /// <summary>Identifies the Logo dependency property.</summary>
    public static readonly DependencyProperty LogoProperty = DependencyProperty.Register(
        nameof(Logo),
        typeof(ImageSource),
        typeof(ModernWindow));

    /// <summary>The main menu visible property.</summary>
    public static readonly DependencyProperty MainMenuVisibleProperty = DependencyProperty.Register(
        nameof(MainMenuVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The main title font property.</summary>
    public static readonly DependencyProperty MainTitleFontProperty = DependencyProperty.Register(
        nameof(MainTitleFont),
        typeof(FontFamily),
        typeof(ModernWindow),
        new(new FontFamily("Segoe UI")));

    /// <summary>The main title property.</summary>
    public static readonly DependencyProperty MainTitleProperty = DependencyProperty.Register(
        nameof(MainTitle),
        typeof(string),
        typeof(ModernWindow),
        new("CrissCross"));

    /// <summary>Identifies the MenuLinkGroups dependency property.</summary>
    public static readonly DependencyProperty MainMenuProperty = DependencyProperty.Register(
        nameof(MainMenu),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The navigation bar back button visible property.</summary>
    public static readonly DependencyProperty NavBarBackButtonVisibleProperty = DependencyProperty.Register(
        nameof(NavBarBackButtonVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The navigation bar left property.</summary>
    public static readonly DependencyProperty NavBarLeftProperty = DependencyProperty.Register(
        nameof(NavBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The navigation bar logo visible property.</summary>
    public static readonly DependencyProperty NavBarLogoVisibleProperty = DependencyProperty.Register(
        nameof(NavBarLogoVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The navigation bar property.</summary>
    public static readonly DependencyProperty NavBarProperty = DependencyProperty.Register(
        nameof(NavBar),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The navigation bar visible property.</summary>
    public static readonly DependencyProperty NavBarVisibleProperty = DependencyProperty.Register(
        nameof(NavBarVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The status bar property.</summary>
    public static readonly DependencyProperty StatusBarProperty = DependencyProperty.Register(
        nameof(StatusBar),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The title logo data property.</summary>
    public static readonly DependencyProperty TitleLogoDataProperty = DependencyProperty.Register(
        nameof(TitleLogoData),
        typeof(Geometry),
        typeof(ModernWindow));

    /// <summary>The title logo property.</summary>
    public static readonly DependencyProperty TitleLogoProperty = DependencyProperty.Register(
        nameof(TitleLogo),
        typeof(ImageSource),
        typeof(ModernWindow));

    /// <summary>The title margin property.</summary>
    public static readonly DependencyProperty TitleMarginProperty = DependencyProperty.Register(
        nameof(TitleMargin),
        typeof(Thickness),
        typeof(ModernWindow),
        new(new Thickness(0)));

    /// <summary>The browse back property.</summary>
    public static readonly DependencyProperty BrowseBackProperty = DependencyProperty.Register(
        nameof(BrowseBack),
        typeof(ICommand),
        typeof(ModernWindow),
        new(null));

    /// <summary>Property for <see cref="NavigateBackIsEnabled"/>.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty =
        NavigationWindow.NavigateBackIsEnabledProperty.AddOwner(typeof(ModernWindow));

    /// <summary>Property for <see cref="NavigationFrame"/>.</summary>
    public static readonly DependencyProperty NavigationFrameProperty =
        NavigationWindow.NavigationFrameProperty.AddOwner(typeof(ModernWindow));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty =
        NavigationWindow.TransitionProperty.AddOwner(typeof(ModernWindow));

    /// <summary>The busy calls of the window.</summary>
    private readonly ModernWindowBusy _busy = ModernWindows.NewBusy();

    /// <summary>What disposing releases.</summary>
    private readonly CompositeDisposable _cleanUp = [];

    /// <summary>The route name of the navigation frame.</summary>
    private NavigationHostNameState _hostName;

    /// <summary>Set to 1 once disposed.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="ModernWindow"/> class.</summary>
    public ModernWindow()
    {
        DefaultStyleKey = typeof(ModernWindow);
        NavBar = [];
        StatusBar = [];
        AppBarLeft = [];
        AppBarRight = [];
        NavBarLeft = [];
        ForegroundContent = [];
        SetCurrentValue(MainMenuProperty, new ObservableCollection<FrameworkElement>());

        // associate window commands with this instance
        _ = CommandBindings.Add(new(SystemCommands.CloseWindowCommand, ModernWindows.OnCloseWindow));
        CanExecuteRoutedEventHandler canResize = ModernWindows.OnCanResizeWindow;
        _ = CommandBindings.Add(new(SystemCommands.MaximizeWindowCommand, ModernWindows.OnMaximizeWindow, canResize));
        _ = CommandBindings.Add(
            new(SystemCommands.MinimizeWindowCommand, ModernWindows.OnMinimizeWindow, ModernWindows.OnCanMinimizeWindow));
        _ = CommandBindings.Add(
            new(SystemCommands.RestoreWindowCommand, ModernWindows.OnRestoreWindow, canResize));
        PreviewMouseDown += ModernWindows.OnPreviewMouseDown;
        PreviewKeyDown += ModernWindows.OnPreviewKeyDown;
    }

    /// <summary>Gets or sets the browse back.</summary>
    /// <value>
    /// The browse back.
    /// </value>
    public ICommand BrowseBack
    {
        get => (ICommand)GetValue(BrowseBackProperty);
        set => SetValue(BrowseBackProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether [application bar enabled].</summary>
    /// <value><c>true</c> if [application bar enabled]; otherwise, <c>false</c> .</value>
    [Description("Gets or Sets the Visibility of the Nav Bar")]
    [Category("CrissCross Metro")]
    public bool AppBarEnabled
    {
        get => (bool)GetValue(AppBarEnabledProperty);
        set
        {
            SetValue(AppBarEnabledProperty, BooleanBoxes.Of(value));
            if (value)
            {
                return;
            }

            ModernWindows.HideAppBar(this);
        }
    }

    /// <summary>Gets a value indicating whether [application bar is sticky].</summary>
    /// <value><c>true</c> if [application bar is sticky]; otherwise, <c>false</c> .</value>
    [Description("Gets the AppBar Sticky state.")]
    [Category("CrissCross Metro")]
    public bool AppBarIsSticky
    {
        get => (bool)GetValue(AppBarIsStickyProperty);
        private set => SetValue(AppBarIsStickyProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the AppBarLeft content.</summary>
    [Description("Gets or sets the AppBarLeft content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> AppBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarLeftProperty);
        set => SetValue(AppBarLeftProperty, value);
    }

    /// <summary>Gets or sets the AppBarRight content.</summary>
    [Description("Gets or sets the AppBarRight content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> AppBarRight
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarRightProperty);
        set => SetValue(AppBarRightProperty, value);
    }

    /// <summary>Gets or sets the background content of this window instance.</summary>
    [Description("Gets or sets the Background Content.")]
    [Category("CrissCross Metro")]
    public object BackgroundContent
    {
        get => GetValue(BackgroundContentProperty);
        set => SetValue(BackgroundContentProperty, value);
    }

    /// <summary>Gets or sets the content of the foreground.</summary>
    /// <value>The content of the foreground.</value>
    [Description("Gets or sets the Foreground Content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> ForegroundContent
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(ForegroundContentProperty);
        set => SetValue(ForegroundContentProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the window title is visible in the UI.</summary>
    [Description("Gets or sets if the Title is visible.")]
    [Category("CrissCross MVVM")]
    public bool IsTitleVisible
    {
        get => (bool)GetValue(IsTitleVisibleProperty);
        set => SetValue(IsTitleVisibleProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the Image for the logo displayed in the title area of the window.</summary>
    [Description("Gets or sets the Image for the logo displayed in the title area of the window.")]
    [Category("CrissCross Metro")]
    public ImageSource Logo
    {
        get => (ImageSource)GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    /// <summary>Gets or sets the path data for the logo displayed in the title area of the window.</summary>
    [Description("Gets or sets the path data for the logo displayed in the title area of the window.")]
    [Category("CrissCross Metro")]
    public Geometry LogoData
    {
        get => (Geometry)GetValue(LogoDataProperty);
        set => SetValue(LogoDataProperty, value);
    }

    /// <summary>Gets or sets the main menu visible.</summary>
    /// <value>The main menu visible.</value>
    [Description("Gets or Sets the Visibility of the Main Navigation Menu (MenuLinkGroups)")]
    [Category("CrissCross Metro")]
    public Visibility MainMenuVisible
    {
        get => (Visibility)GetValue(MainMenuVisibleProperty);
        set => SetValue(MainMenuVisibleProperty, value);
    }

    /// <summary>Gets or sets the main title.</summary>
    /// <value>The main title.</value>
    [Description("Gets or sets the Main Page Title.")]
    [Category("CrissCross Metro")]
    public string MainTitle
    {
        get => (string)GetValue(MainTitleProperty);
        set => SetValue(MainTitleProperty, value);
    }

    /// <summary>Gets or sets the main title font.</summary>
    /// <value>The main title font.</value>
    [Description("Gets or sets the Title Font.")]
    [Category("CrissCross Metro")]
    public FontFamily MainTitleFont
    {
        get => (FontFamily)GetValue(MainTitleFontProperty);
        set => SetValue(MainTitleFontProperty, value);
    }

    /// <summary>Gets or sets the collection of link groups shown in the window's menu.</summary>
    /// <value>The menu link groups.</value>
    [Description("Gets or sets the collection of link groups shown in the window's menu.")]
    [Category("CrissCross MVVM")]
    public ObservableCollection<FrameworkElement> MainMenu
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(MainMenuProperty);
        set => SetValue(MainMenuProperty, value);
    }

    /// <summary>Gets or sets the Navigation Bar content.</summary>
    /// <value>The navigation bar.</value>
    [Description("Gets or sets the NavBar content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> NavBar
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(NavBarProperty);
        set => SetValue(NavBarProperty, value);
    }

    /// <summary>Gets or sets Visibility of Navigation Bar Back Button.</summary>
    /// <value>The navigation bar back button visible.</value>
    [Description("Gets or Sets Visibility of Nav Bar Back Button")]
    [Category("CrissCross Metro")]
    public Visibility NavBarBackButtonVisible
    {
        get => (Visibility)GetValue(NavBarBackButtonVisibleProperty);
        set => SetValue(NavBarBackButtonVisibleProperty, value);
    }

    /// <summary>Gets or sets the Navigation Bar Left content.</summary>
    [Description("Gets or sets the NavBarLeft content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> NavBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(NavBarLeftProperty);
        set => SetValue(NavBarLeftProperty, value);
    }

    /// <summary>Gets or sets Visibility of Navigation Bar Logo.</summary>
    /// <value>The navigation bar logo visible.</value>
    [Description("Gets or Sets Visibility of Nav Bar Logo")]
    [Category("CrissCross Metro")]
    public Visibility NavBarLogoVisible
    {
        get => (Visibility)GetValue(NavBarLogoVisibleProperty);
        set => SetValue(NavBarLogoVisibleProperty, value);
    }

    /// <summary>Gets or sets the Visibility of the Navigation Bar.</summary>
    /// <value>The navigation bar visible.</value>
    [Description("Gets or sets Sets the Visibility of the Nav Bar")]
    [Category("CrissCross Metro")]
    public Visibility NavBarVisible
    {
        get => (Visibility)GetValue(NavBarVisibleProperty);
        set => SetValue(NavBarVisibleProperty, value);
    }

    /// <summary>Gets or sets the StatusBar content.</summary>
    /// <value>The status bar.</value>
    [Description("Gets or sets the StatusBar content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> StatusBar
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(StatusBarProperty);
        set => SetValue(StatusBarProperty, value);
    }

    /// <summary>Gets or sets the title logo.</summary>
    /// <value>The title logo.</value>
    [Description("Gets or sets the Title Logo Image.")]
    [Category("CrissCross Metro")]
    public ImageSource? TitleLogo
    {
        get => (ImageSource?)GetValue(TitleLogoProperty);
        set => SetValue(TitleLogoProperty, value);
    }

    /// <summary>Gets or sets the title logo data.</summary>
    /// <value>The title logo data.</value>
    [Description("Gets or sets the Title logo.")]
    [Category("CrissCross MVVM")]
    public Geometry? TitleLogoData
    {
        get => (Geometry?)GetValue(TitleLogoDataProperty);
        set => SetValue(TitleLogoDataProperty, value);
    }

    /// <summary>Gets or sets the title margin.</summary>
    /// <value>The title margin.</value>
    [Description("Gets or sets the Title Margin.")]
    [Category("CrissCross Metro")]
    public Thickness TitleMargin
    {
        get => (Thickness)GetValue(TitleMarginProperty);
        set => SetValue(TitleMarginProperty, value);
    }

    /// <inheritdoc />
    public IObservable<bool?> CanNavigateBack => NavigationFrame?.CanNavigateBackObservable ?? Observable.Return<bool?>(false);

    /// <summary>Gets or sets the route name of the navigation frame. The window name is used when none is set.</summary>
    public string? HostName
    {
        get => _hostName.Name ?? Name;
        set
        {
            _hostName = new(string.IsNullOrWhiteSpace(value) ? null : value, false);
            if (NavigationFrame is null)
            {
                return;
            }

            NavigationWindowHosting.Register(this, NavigationFrame, ref _hostName);
        }
    }

    /// <summary>Gets or sets whether back navigation is enabled.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the frame the window navigates in, once the template has one.</summary>
    public ViewModelRoutedViewHost NavigationFrame
    {
        get => (ViewModelRoutedViewHost)GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <summary>Gets or sets the transition between pages.</summary>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <summary>Gets the calls that are keeping the window busy, with their messages.</summary>
    public Dictionary<string, string> BusyCalls => _busy.Calls;

    /// <summary>Gets a value indicating whether the window has been disposed.</summary>
    public bool IsDisposed => _cleanUp.IsDisposed;

    /// <inheritdoc />
    ModernWindowBusy IModernWindowHost.Busy => _busy;

    /// <inheritdoc />
    ModernWindowState IModernWindowHost.ShellState { get; set; }

    /// <inheritdoc />
    bool IModernWindowHost.AppBarIsSticky
    {
        get => AppBarIsSticky;
        set => AppBarIsSticky = value;
    }

    /// <inheritdoc />
    string ICanShowMessages.Owner => Name;

    /// <inheritdoc />
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc />
    string? IUseNavigation.Name => HostName;

    /// <inheritdoc />
    string? INavigationHostWindow.Name => HostName;

    /// <summary>Gets the status text of the latest busy call.</summary>
    protected IObservable<string> BusyStatusText => _busy.Status.Publish().RefCount();

    /// <summary>Gets whether the busy indicator should be visible.</summary>
    protected IObservable<Visibility> BusyVisibility => _busy.Visibility.Publish().RefCount();

    /// <summary>Runs when the theme changes.</summary>
    /// <param name="theme">The name of the theme.</param>
    public virtual void ThemeChanged(string theme)
    {
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // A template may leave out the frame; the window then has nowhere to navigate and carries on.
        if (NavigationWindowHosting.FindFrame(this) is { } frame)
        {
            NavigationFrame = frame;
            NavigationWindowHosting.Register(this, frame, ref _hostName);
        }

        ModernWindows.ApplyTemplate(this);
    }

    /// <summary>Releases the resources of the window.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Records that a call started or finished.</summary>
    /// <param name="call">The name of the call.</param>
    /// <param name="busy">Whether it is running.</param>
    /// <param name="message">What to show while it runs.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void IsBusy(string call, bool busy, string message = "") => ModernWindows.Report(_busy, call, busy, message);

    /// <summary>Releases the resources of the window.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual void Dispose(bool disposing) =>
        ModernWindows.Release(ref _disposedValue, disposing, _busy, _cleanUp);

    /// <inheritdoc />
    protected override void OnClosed(EventArgs e)
    {
        this.StopAppBarListeners();
        NavigationFrame?.Dispose();
        base.OnClosed(e);
    }
}
