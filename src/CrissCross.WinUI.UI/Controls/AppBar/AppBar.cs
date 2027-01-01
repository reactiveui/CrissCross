// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows a command bar at the bottom of its window when the user right-clicks outside the bar.</summary>
[TemplatePart(Name = BarPart, Type = typeof(FrameworkElement))]
[TemplateVisualState(Name = ShownState, GroupName = "BarStates")]
[TemplateVisualState(Name = HiddenState, GroupName = "BarStates")]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class AppBar : Control, IHaveAppBar
{
    /// <summary>Identifies the dependency property that allows the bar to open.</summary>
    public static readonly DependencyProperty AppBarEnabledProperty = DependencyProperty.Register(
        nameof(AppBarEnabled),
        typeof(bool),
        typeof(AppBar),
        new(true, static (d, e) => ((AppBar)d).OnAppBarEnabledChanged((bool)e.NewValue)));

    /// <summary>Identifies the left-side items property. The bar is 88 effective pixels high.</summary>
    public static readonly DependencyProperty AppBarLeftProperty = DependencyProperty.Register(
        nameof(AppBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar),
        new(null));

    /// <summary>Identifies the right-side items property. The bar is 88 effective pixels high.</summary>
    public static readonly DependencyProperty AppBarRightProperty = DependencyProperty.Register(
        nameof(AppBarRight),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar),
        new(null));

    /// <summary>The name of the part that grows and shrinks.</summary>
    private const string BarPart = "BottomAppBar";

    /// <summary>The state of an open bar.</summary>
    private const string ShownState = "Shown";

    /// <summary>The state of a closed bar.</summary>
    private const string HiddenState = "Hidden";

    /// <summary>Receives every press in the window, also those that a control has handled.</summary>
    private readonly PointerEventHandler _rootPointerPressed;

    /// <summary>Initializes a new instance of the <see cref="AppBar"/> class.</summary>
    public AppBar()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(AppBar));
        _rootPointerPressed = OnRootPointerPressed;
        AppBarLeft = [];
        AppBarRight = [];
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<AppBar>(static element => element.OnUnloaded());
    }

    /// <summary>Gets or sets a value indicating whether the bar may open.</summary>
    /// <value><c>true</c> to allow opening, the default. Setting <c>false</c> hides the bar.</value>
    [Description("Gets or Sets the Visibility of the Nav Bar")]
    [Category("CrissCross")]
    public bool AppBarEnabled
    {
        get => (bool)GetValue(AppBarEnabledProperty);
        set => SetValue(AppBarEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Checks whether a press outside the bar opens it.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <returns>True for a right click while the bar is closed; otherwise, false.</returns>
    internal static bool Opens(bool isVisible, bool isRightButton) =>
        CrissCross.ControlRules.AppBarPresses.Decide(overBar: false, isVisible, sticky: false, isRightButton) is true;

    /// <summary>Checks whether a press outside the bar closes it.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="isSticky">Whether the bar stays open.</param>
    /// <returns>True for any other click while an open bar is not sticky; otherwise, false.</returns>
    internal static bool Closes(bool isVisible, bool isRightButton, bool isSticky) =>
        CrissCross.ControlRules.AppBarPresses.Decide(overBar: false, isVisible, isSticky, isRightButton) is false;

    /// <summary>Notes whether the pointer is over the bar.</summary>
    /// <param name="appBar">The app bar.</param>
    /// <param name="isOver">Whether the pointer is over it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void SetPointerOver(AppBar appBar, bool isOver) => appBar._state = appBar._state with { IsPointerOver = isOver };

    /// <summary>Opens or closes the bar after a press, unless the pointer is over the bar.</summary>
    /// <param name="appBar">The app bar.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    internal static void HandleRootPress(AppBar appBar, bool isRightButton)
    {
        if (appBar._state.IsPointerOver)
        {
            return;
        }

        if (Opens(appBar._state.AppBarVisible, isRightButton))
        {
            appBar.ShowAppBar(false);
        }
        else if (Closes(appBar._state.AppBarVisible, isRightButton, appBar.AppBarIsSticky))
        {
            appBar.HideAppBar();
        }
    }

    /// <summary>Gets the content of the window that shows an element.</summary>
    /// <param name="root">The root of the element, or null when it is not shown.</param>
    /// <returns>The content, or null when there is none.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static UIElement? GetContent(XamlRoot? root) => root?.Content;

    /// <summary>Listens to the presses in the content of the window, instead of any earlier content.</summary>
    /// <param name="root">The content, or null to listen to none.</param>
    internal void ListenTo(UIElement? root)
    {
        DetachRoot();
        _state = _state with { Root = root };
        _state.Root?.AddHandler(PointerPressedEvent, _rootPointerPressed, true);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (!_state.AppBarVisible)
        {
            return;
        }

        _ = VisualStateManager.GoToState(this, ShownState, true);
    }

    /// <summary>Notes that the pointer is over the bar.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        SetPointerOver(this, true);
    }

    /// <summary>Notes that the pointer has left the bar.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        SetPointerOver(this, false);
    }

    /// <summary>Hides the bar when it is no longer allowed to open.</summary>
    /// <param name="isEnabled">Whether the bar may open.</param>
    private void OnAppBarEnabledChanged(bool isEnabled)
    {
        if (isEnabled)
        {
            return;
        }

        HideAppBar();
    }

    /// <summary>Registers the window input and the message listeners.</summary>
    /// <param name="sender">The bar.</param>
    /// <param name="e">Not used.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ListenTo(GetContent(XamlRoot));
        this.AppBarIsStickyListener(() => AppBarIsSticky, isSticky => AppBarIsSticky = isSticky);
        this.AppBarLeftListener(() => AppBarLeft);
        this.AppBarRightListener(() => AppBarRight);
        this.ShowAppBarListener(ShowAppBar);
        this.HideAppBarListener(HideAppBar);
    }

    /// <summary>Releases the window input and the message listeners. Loading registers both again.</summary>
    private void OnUnloaded()
    {
        _state = _state with { IsPointerOver = false };
        DetachRoot();
        AppBarMixins.RemoveElementListeners(this);
    }

    /// <summary>Stops listening to the window content.</summary>
    private void DetachRoot()
    {
        _state.Root?.RemoveHandler(PointerPressedEvent, _rootPointerPressed);
        _state = _state with { Root = null };
    }

    /// <summary>Passes a press in the window on.</summary>
    /// <param name="sender">The window content.</param>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRootPointerPressed(object sender, PointerRoutedEventArgs e) =>
        HandleRootPress(this, e.GetCurrentPoint(this).Properties.IsRightButtonPressed);

    /// <summary>Opens the bar if it is enabled and closed.</summary>
    /// <param name="isSticky"><c>true</c> to keep the bar open on outside clicks; otherwise, <c>false</c>.</param>
    private void ShowAppBar(bool isSticky)
    {
        if (!AppBarEnabled)
        {
            HideAppBar();
            return;
        }

        AppBarIsSticky = isSticky;
        SetVisible(true);
    }

    /// <summary>Closes the bar if it is open.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void HideAppBar() => SetVisible(false);

    /// <summary>Opens or closes the bar, unless it is already in that state.</summary>
    /// <param name="isVisible">Whether the bar should be open.</param>
    private void SetVisible(bool isVisible)
    {
        if (_state.AppBarVisible == isVisible)
        {
            return;
        }

        _state = _state with { AppBarVisible = isVisible };
        _ = VisualStateManager.GoToState(this, isVisible ? ShownState : HiddenState, true);
    }
}
