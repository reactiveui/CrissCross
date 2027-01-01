// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows a command bar at the bottom of its window when the user right-clicks outside the bar.</summary>
public partial class AppBar : IHaveAppBar
{
    /// <summary>Identifies the dependency property that allows the bar to open.</summary>
    public static readonly DependencyProperty AppBarEnabledProperty = DependencyProperty.Register(
        nameof(AppBarEnabled),
        typeof(bool),
        typeof(AppBar),
        new(true));

    /// <summary>Identifies the left-side items property. The recommended bar height is 88 device-independent units.</summary>
    public static readonly DependencyProperty AppBarLeftProperty = DependencyProperty.Register(
        nameof(AppBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar));

    /// <summary>Identifies the right-side items property. The recommended bar height is 88 device-independent units.</summary>
    public static readonly DependencyProperty AppBarRightProperty = DependencyProperty.Register(
        nameof(AppBarRight),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar));

    /// <summary>The storyboard for closing the bar, if the view defines one.</summary>
    private readonly Storyboard? _hide;

    /// <summary>The storyboard for opening the bar, if the view defines one.</summary>
    private readonly Storyboard? _show;

    /// <summary>The pointer subscriptions of the current load. They are cleared, not disposed, so a later load can add to them.</summary>
    private readonly CompositeDisposable _disposables = [];

    /// <summary>Initializes a new instance of the <see cref="AppBar"/> class.</summary>
    public AppBar()
    {
        InitializeComponent();
        AppBarLeft = [];
        AppBarRight = [];
        AppBarLeftControl.ItemsSource = AppBarLeft;
        AppBarRightControl.ItemsSource = AppBarRight;
        _hide = BottomAppBar.Resources["Hide"] as Storyboard;
        _show = BottomAppBar.Resources["Show"] as Storyboard;
        HideAppBar();
        Loaded += OnLoaded;
        Unloaded += (_, _) => _disposables.Clear();
    }

    /// <summary>Gets or sets a value indicating whether the bar may open.</summary>
    /// <value><c>true</c> to allow opening, the default. Setting <c>false</c> hides the bar.</value>
    [Description("Gets or Sets the Visibility of the Nav Bar")]
    [Category("CrissCross")]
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

            HideAppBar();
        }
    }

    /// <summary>Records whether the bar stays open, unless the bar is disabled.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="isSticky">Whether the bar stays open.</param>
    /// <remarks>Writing the property of a disabled bar would replace whatever a binding gave it.</remarks>
    internal static void WriteSticky(AppBar bar, bool isSticky)
    {
        if (!bar.AppBarEnabled)
        {
            return;
        }

        bar.AppBarIsSticky = isSticky;
    }

    /// <summary>Starts the show animation if the bar is enabled, hidden and has a show storyboard.</summary>
    /// <param name="isSticky"><c>true</c> to keep the bar open on outside clicks; otherwise, <c>false</c>.</param>
    internal void ShowAppBar(bool isSticky = false)
    {
        var next = AppBarInput.Show(new(_state.AppBarVisible, AppBarIsSticky), AppBarEnabled, isSticky, _show, _hide);
        _state = _state with { AppBarVisible = next.Shown };

        WriteSticky(this, next.Sticky);
    }

    /// <summary>Shows the bar because a button press asked for it.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ShowAskedForAppBar() => ShowAppBar();

    /// <summary>Shows or hides the bar.</summary>
    /// <param name="show">True to show, false to hide and null to leave the bar as it is.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyAppBarChange(bool? show) =>
        AppBarInput.Apply(show, this, static bar => bar.ShowAskedForAppBar(), static bar => bar.HideAppBar());

    /// <summary>Starts the hide animation if the bar is visible and has a hide storyboard.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void HideAppBar() =>
        _state = _state with { AppBarVisible = AppBarInput.Turn(_hide, _state.AppBarVisible, false) };
}
