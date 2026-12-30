// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Media.Animation;

#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class ModernWindow
{
    /// <summary>Gets the control at the root of the window.</summary>
    public ModernWindowChrome Chrome { get; } = new();

    /// <summary>Gets or sets the name of the window. Message requests and navigation use it to find the window.</summary>
    /// <value>A unique name by default. Set it before the window is first activated.</value>
    public string Name
    {
        get => Frame.Name;
        set
        {
            Frame.Name = value;
            NavigationFrame.Name = value;
        }
    }

    /// <summary>Gets or sets the title of the window.</summary>
    public new string Title
    {
        get => base.Title;
        set
        {
            base.Title = value;
            Chrome.Title = value ?? string.Empty;
        }
    }

    /// <summary>Gets or sets the width of the window in effective pixels.</summary>
    public double Width
    {
        get => Frame.Width;
        set => Frame.Width = value;
    }

    /// <summary>Gets or sets the height of the window in effective pixels.</summary>
    public double Height
    {
        get => Frame.Height;
        set => Frame.Height = value;
    }

    /// <summary>Gets or sets the smallest width in effective pixels.</summary>
    public double MinWidth
    {
        get => Frame.MinWidth;
        set => Frame.MinWidth = value;
    }

    /// <summary>Gets or sets the smallest height in effective pixels.</summary>
    public double MinHeight
    {
        get => Frame.MinHeight;
        set => Frame.MinHeight = value;
    }

    /// <summary>Gets or sets the command that navigates back.</summary>
    public ICommand? BrowseBack
    {
        get => Chrome.BrowseBack;
        set => Chrome.BrowseBack = value;
    }

    /// <summary>Gets or sets a value indicating whether the app bar can open.</summary>
    public bool AppBarEnabled
    {
        get => Chrome.AppBarEnabled;
        set => Chrome.AppBarEnabled = value;
    }

    /// <summary>Gets a value indicating whether the app bar stays open when the user clicks outside it.</summary>
    public bool AppBarIsSticky => Chrome.AppBarIsSticky;

    /// <summary>Gets the elements on the left side of the app bar. They can be 88 high.</summary>
    public ObservableCollection<FrameworkElement> AppBarLeft => Chrome.AppBarLeft;

    /// <summary>Gets the elements on the right side of the app bar. They can be 88 high.</summary>
    public ObservableCollection<FrameworkElement> AppBarRight => Chrome.AppBarRight;

    /// <summary>Gets or sets the content behind everything else in the window.</summary>
    public object? BackgroundContent
    {
        get => Chrome.BackgroundContent;
        set => Chrome.BackgroundContent = value;
    }

    /// <summary>Gets the elements shown in front of the current view.</summary>
    public ObservableCollection<FrameworkElement> ForegroundContent => Chrome.ForegroundContent;

    /// <summary>Gets or sets a value indicating whether the window title is shown at the top.</summary>
    public bool IsTitleVisible
    {
        get => Chrome.IsTitleVisible;
        set => Chrome.IsTitleVisible = value;
    }

    /// <summary>Gets or sets the image of the logo in the top right corner.</summary>
    public ImageSource? Logo
    {
        get => Chrome.Logo;
        set => Chrome.Logo = value;
    }

    /// <summary>Gets or sets the shape of the logo in the top right corner.</summary>
    public Geometry? LogoData
    {
        get => Chrome.LogoData;
        set => Chrome.LogoData = value;
    }

    /// <summary>Gets or sets whether the main menu is shown.</summary>
    public Visibility MainMenuVisible
    {
        get => Chrome.MainMenuVisible;
        set => Chrome.MainMenuVisible = value;
    }

    /// <summary>Gets or sets the large title next to the back button.</summary>
    public string MainTitle
    {
        get => Chrome.MainTitle;
        set => Chrome.MainTitle = value;
    }

    /// <summary>Gets or sets the font of the large title.</summary>
    public FontFamily MainTitleFont
    {
        get => Chrome.MainTitleFont;
        set => Chrome.MainTitleFont = value;
    }

    /// <summary>Gets the elements of the main menu.</summary>
    public ObservableCollection<FrameworkElement> MainMenu => Chrome.MainMenu;

    /// <summary>Gets the elements next to the large title.</summary>
    public ObservableCollection<FrameworkElement> NavBar => Chrome.NavBar;

    /// <summary>Gets or sets whether the back button is shown.</summary>
    public Visibility NavBarBackButtonVisible
    {
        get => Chrome.NavBarBackButtonVisible;
        set => Chrome.NavBarBackButtonVisible = value;
    }

    /// <summary>Gets the elements to the left of the current view.</summary>
    public ObservableCollection<FrameworkElement> NavBarLeft => Chrome.NavBarLeft;

    /// <summary>Gets or sets whether the logo next to the back button is shown.</summary>
    public Visibility NavBarLogoVisible
    {
        get => Chrome.NavBarLogoVisible;
        set => Chrome.NavBarLogoVisible = value;
    }

    /// <summary>Gets or sets whether the back button, the logo, the large title and the navigation elements are shown.</summary>
    public Visibility NavBarVisible
    {
        get => Chrome.NavBarVisible;
        set => Chrome.NavBarVisible = value;
    }

    /// <summary>Gets the elements at the top edge of the window.</summary>
    public ObservableCollection<FrameworkElement> StatusBar => Chrome.StatusBar;

    /// <summary>Gets or sets the image of the logo next to the back button.</summary>
    public ImageSource? TitleLogo
    {
        get => Chrome.TitleLogo;
        set => Chrome.TitleLogo = value;
    }

    /// <summary>Gets or sets the shape of the logo next to the back button. It is drawn upside down, as font glyphs are stored.</summary>
    public Geometry? TitleLogoData
    {
        get => Chrome.TitleLogoData;
        set => Chrome.TitleLogoData = value;
    }

    /// <summary>Gets or sets the space around the large title.</summary>
    public Thickness TitleMargin
    {
        get => Chrome.TitleMargin;
        set => Chrome.TitleMargin = value;
    }

    /// <summary>Gets the running work by name, with the status text of each item.</summary>
    public OrderedDictionary<string, string> BusyCalls { get; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets a value indicating whether the window is closed and its resources are released.</summary>
    public bool IsDisposed => _state.IsDisposed;

    /// <inheritdoc/>
    public ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets or sets the stable route name used by this window.</summary>
    /// <remarks>A unique name is generated on first activation if no name was supplied.</remarks>
    public string HostName
    {
        get => NavigationFrame.HostName;
        set => NavigationWindowLifetime.Rename(this, NavigationFrame, _lifetime, value);
    }

    /// <inheritdoc/>
    public bool? NavigateBackIsEnabled
    {
        get => NavigationFrame.NavigateBackIsEnabled;
        set => NavigationFrame.NavigateBackIsEnabled = value;
    }

    /// <inheritdoc/>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets the transitions applied to routed content.</summary>
    public TransitionCollection? NavigationTransitions => NavigationFrame.NavigationTransitions;

    /// <summary>Gets a stream that reports the status text of the most recent work that still runs.</summary>
    /// <value>The text is empty when no work runs.</value>
    protected IObservable<string> BusyStatusText => _resources.BusyStatusText;

    /// <summary>Gets a stream that reports whether a busy indicator should be visible.</summary>
    /// <value>It is visible while any work runs.</value>
    protected IObservable<Visibility> BusyVisibility => _resources.BusyVisibility;

    /// <inheritdoc />
    string ICanShowMessages.Owner => Name;

    /// <summary>Gets the name and the size of the window.</summary>
    private WindowFrame Frame => field ??= new(this, Chrome);

    /// <inheritdoc/>
    string ISetNavigation.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    string IUseNavigation.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    string? INavigationHostWindow.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    string IUseHostedNavigation.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Activated => _resources.Activated;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Deactivated => _resources.Deactivated;

    /// <summary>Lets derived windows respond to a theme change.</summary>
    /// <param name="theme">The name of the new theme.</param>
    public virtual void ThemeChanged(string theme)
    {
    }

    /// <summary>Closes the window and releases the navigation and activation resources.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the window's managed resources after it closes.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual void Dispose(bool disposing) =>
        ModernWindows.Release(
            this,
            NavigationFrame,
            ref _lifetime,
            ref _state,
            _resources,
            new(OnActivationChanged, OnWindowActivated, OnWindowClosed),
            disposing);

    /// <summary>Forwards changes in the native activation state.</summary>
    /// <param name="sender">The window raising the event.</param>
    /// <param name="args">The native activation state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnWindowActivated(object sender, WindowActivatedEventArgs args) =>
        ApplyActivation(this, args.WindowActivationState != WindowActivationState.Deactivated);

    /// <summary>Releases the navigation host and activation subscriptions when the window closes.</summary>
    /// <param name="sender">The window raising the event.</param>
    /// <param name="args">The native close event.</param>
    private void OnWindowClosed(object sender, WindowEventArgs args)
    {
        _lifetime = _lifetime with { CloseRequest = args };

        // Handlers attached after this one can still cancel the close, so decide once they have all run.
        _ = DispatcherQueue.TryEnqueue(() => CompleteClose(this, args.Handled));
    }

    /// <summary>Colors the border of the active window.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The new activation state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnActivationChanged(object sender, WindowActivatedEventArgs args) =>
        Chrome.SetActive(args.WindowActivationState != WindowActivationState.Deactivated);
}
