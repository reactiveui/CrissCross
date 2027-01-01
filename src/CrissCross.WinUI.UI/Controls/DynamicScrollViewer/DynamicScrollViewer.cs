// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Reports recent horizontal and vertical scrolling separately.</summary>
[TemplatePart(Name = PartVerticalScrollBar, Type = typeof(DynamicScrollBar))]
[TemplatePart(Name = PartHorizontalScrollBar, Type = typeof(DynamicScrollBar))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class DynamicScrollViewer : ContentControl, IPassiveScrollHost
{
    /// <summary>Property for <see cref="IsScrollSpillEnabled"/>.</summary>
    public static readonly DependencyProperty IsScrollSpillEnabledProperty = DependencyProperty.Register(
        nameof(IsScrollSpillEnabled),
        typeof(bool),
        typeof(DynamicScrollViewer),
        new(true, static (d, _) => PassiveScrolling.Apply((DynamicScrollViewer)d)));

    /// <summary>Property for <see cref="VerticalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty VerticalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(VerticalScrollBarVisibility),
        typeof(ScrollBarVisibility),
        typeof(DynamicScrollViewer),
        new(ScrollBarVisibility.Visible, static (d, _) => PassiveScrolling.Apply((DynamicScrollViewer)d)));

    /// <summary>Property for <see cref="HorizontalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty HorizontalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(HorizontalScrollBarVisibility),
        typeof(ScrollBarVisibility),
        typeof(DynamicScrollViewer),
        new(ScrollBarVisibility.Disabled, static (d, _) => PassiveScrolling.Apply((DynamicScrollViewer)d)));

    /// <summary>Property for <see cref="VerticalScrollMode"/>.</summary>
    public static readonly DependencyProperty VerticalScrollModeProperty = DependencyProperty.Register(
        nameof(VerticalScrollMode),
        typeof(ScrollMode),
        typeof(DynamicScrollViewer),
        new(ScrollMode.Auto, static (d, _) => PassiveScrolling.Apply((DynamicScrollViewer)d)));

    /// <summary>Property for <see cref="HorizontalScrollMode"/>.</summary>
    public static readonly DependencyProperty HorizontalScrollModeProperty = DependencyProperty.Register(
        nameof(HorizontalScrollMode),
        typeof(ScrollMode),
        typeof(DynamicScrollViewer),
        new(ScrollMode.Auto, static (d, _) => PassiveScrolling.Apply((DynamicScrollViewer)d)));

    /// <summary>Property for <see cref="ComputedVerticalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty ComputedVerticalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(ComputedVerticalScrollBarVisibility),
        typeof(Visibility),
        typeof(DynamicScrollViewer),
        new(Visibility.Collapsed));

    /// <summary>Property for <see cref="ComputedHorizontalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty ComputedHorizontalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(ComputedHorizontalScrollBarVisibility),
        typeof(Visibility),
        typeof(DynamicScrollViewer),
        new(Visibility.Collapsed));

    /// <summary>Property for <see cref="IsScrollingVertically"/>.</summary>
    public static readonly DependencyProperty IsScrollingVerticallyProperty = DependencyProperty.Register(
        nameof(IsScrollingVertically),
        typeof(bool),
        typeof(DynamicScrollViewer),
        new(false));

    /// <summary>Property for <see cref="IsScrollingHorizontally"/>.</summary>
    public static readonly DependencyProperty IsScrollingHorizontallyProperty = DependencyProperty.Register(
        nameof(IsScrollingHorizontally),
        typeof(bool),
        typeof(DynamicScrollViewer),
        new(false));

    /// <summary>Property for <see cref="MinimalChange"/>.</summary>
    public static readonly DependencyProperty MinimalChangeProperty = DependencyProperty.Register(
        nameof(MinimalChange),
        typeof(double),
        typeof(DynamicScrollViewer),
        new(DefaultMinimalChange));

    /// <summary>Property for <see cref="Timeout"/>.</summary>
    public static readonly DependencyProperty TimeoutProperty = DependencyProperty.Register(
        nameof(Timeout),
        typeof(int),
        typeof(DynamicScrollViewer),
        new(DefaultTimeoutMilliseconds));

    /// <summary>The name of the scroll viewer in the template.</summary>
    private const string PartScrollViewer = "PART_ScrollViewer";

    /// <summary>The name of the content in the template.</summary>
    private const string PartContent = "PART_Content";

    /// <summary>The name of the vertical scroll bar in the template.</summary>
    private const string PartVerticalScrollBar = "PART_VerticalScrollBar";

    /// <summary>The name of the horizontal scroll bar in the template.</summary>
    private const string PartHorizontalScrollBar = "PART_HorizontalScrollBar";

    /// <summary>The default offset threshold, in pixels.</summary>
    private const double DefaultMinimalChange = 40D;

    /// <summary>The default inactivity delay, in milliseconds.</summary>
    private const int DefaultTimeoutMilliseconds = 1200;

    /// <summary>The requested timeout from which the delay is replaced.</summary>
    private const int MaximumRequestedDelayMilliseconds = 10_000;

    /// <summary>The timeout used when the requested delay is too large.</summary>
    private const int MaximumScrollDelayMilliseconds = 1000;

    /// <summary>The distance that an arrow button of a scroll bar moves, in pixels.</summary>
    private const double SmallScrollStep = 16D;

    /// <summary>Identifies the latest vertical scroll check.</summary>
    private readonly EventIdentifier _verticalIdentifier = new();

    /// <summary>Identifies the latest horizontal scroll check.</summary>
    private readonly EventIdentifier _horizontalIdentifier = new();

    /// <summary>The template parts, handlers and last metrics.</summary>
    private PassiveScrollViewerState _scrolling;

    /// <summary>The values that change.</summary>
    private DynamicScrollViewerState _state;

    /// <summary>Initializes a new instance of the <see cref="DynamicScrollViewer"/> class.</summary>
    public DynamicScrollViewer()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(DynamicScrollViewer));
        _scrolling = PassiveScrolling.CreateState(this);
    }

    /// <summary>Gets or sets a value indicating whether recent vertical scrolling keeps the axis active.</summary>
    public bool IsScrollingVertically
    {
        get => (bool)GetValue(IsScrollingVerticallyProperty);
        set => SetValue(IsScrollingVerticallyProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether recent horizontal scrolling keeps the axis active.</summary>
    public bool IsScrollingHorizontally
    {
        get => (bool)GetValue(IsScrollingHorizontallyProperty);
        set => SetValue(IsScrollingHorizontallyProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the offset threshold that a single scroll event must exceed to mark an axis active.</summary>
    /// <value>The threshold in the viewer's scroll units. The default is 40.</value>
    public double MinimalChange
    {
        get => (double)GetValue(MinimalChangeProperty);
        set => SetValue(MinimalChangeProperty, value);
    }

    /// <summary>Gets or sets the inactivity delay in milliseconds before clearing a scrolling flag.</summary>
    /// <value>
    /// The default is 1,200 milliseconds. Values of 10,000 milliseconds or more use a 1,000 millisecond delay.
    /// Negative values skip the delay.
    /// </value>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <inheritdoc/>
    ref PassiveScrollViewerState IPassiveScrollHost.ScrollState => ref _scrolling;

    /// <summary>Works out how long an axis stays active after its last scroll event.</summary>
    /// <param name="timeout">The requested delay, in milliseconds.</param>
    /// <returns>The delay to wait, in milliseconds. It is never negative.</returns>
    internal static int GetInactivityDelay(int timeout) =>
        timeout >= MaximumRequestedDelayMilliseconds ? MaximumScrollDelayMilliseconds : Math.Max(timeout, 0);

    /// <summary>Checks whether an offset change is large enough to mark its axis active.</summary>
    /// <param name="change">The offset change of one scroll event.</param>
    /// <param name="minimalChange">The threshold that the change must exceed in either direction.</param>
    /// <returns><c>true</c> if the change exceeds the threshold; otherwise, <c>false</c>.</returns>
    internal static bool ExceedsMinimalChange(double change, double minimalChange) =>
        change > minimalChange || change < -minimalChange;

    /// <summary>Connects the scroll bars of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        _state.VerticalScrollBar?.Scroll -= OnVerticalScroll;
        _state.HorizontalScrollBar?.Scroll -= OnHorizontalScroll;
        _state = _state with
        {
            VerticalScrollBar = GetTemplateChild(PartVerticalScrollBar) as DynamicScrollBar,
            HorizontalScrollBar = GetTemplateChild(PartHorizontalScrollBar) as DynamicScrollBar,
        };
        _state.VerticalScrollBar?.Scroll += OnVerticalScroll;
        _state.HorizontalScrollBar?.Scroll += OnHorizontalScroll;

        base.OnApplyTemplate();
        PassiveScrolling.Attach(this, GetTemplateChild(PartScrollViewer) as ScrollViewer, GetTemplateChild(PartContent) as UIElement);
        UpdateScrollBars();
    }

    /// <summary>Updates each axis whose offset change exceeds the threshold after raising the scroll event.</summary>
    /// <param name="e">The scroll event data, including both offset changes.</param>
    /// <remarks>Overrides of a derived class should call this method to keep the scroll event and axis updates.</remarks>
    protected virtual void OnScrollChanged(ScrollChangedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        UpdateScrollBars();
        ScrollChanged?.Invoke(this, e);

        var minimalChange = MinimalChange;
        if (ExceedsMinimalChange(e.HorizontalChange, minimalChange))
        {
            _ = KeepAxisActiveAsync(IsScrollingHorizontallyProperty, _horizontalIdentifier);
        }

        if (!ExceedsMinimalChange(e.VerticalChange, minimalChange))
        {
            return;
        }

        _ = KeepAxisActiveAsync(IsScrollingVerticallyProperty, _verticalIdentifier);
    }

    /// <summary>Copies the range of one axis to its scroll bar.</summary>
    /// <param name="scrollBar">The scroll bar to update.</param>
    /// <param name="maximum">The largest offset of the axis.</param>
    /// <param name="viewport">The visible length of the axis.</param>
    /// <param name="offset">The current offset of the axis.</param>
    private static void UpdateScrollBar(DynamicScrollBar? scrollBar, double maximum, double viewport, double offset)
    {
        if (scrollBar is null)
        {
            return;
        }

        scrollBar.SmallChange = SmallScrollStep;
        scrollBar.LargeChange = viewport;
        scrollBar.Maximum = maximum;
        scrollBar.ViewportSize = viewport;
        scrollBar.Value = offset;
    }

    /// <inheritdoc/>
    void IPassiveScrollHost.SetComputedScrollBarVisibility(Visibility vertical, Visibility horizontal)
    {
        ComputedVerticalScrollBarVisibility = vertical;
        ComputedHorizontalScrollBarVisibility = horizontal;
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IPassiveScrollHost.RaiseScrollChanged(ScrollChangedEventArgs e) => OnScrollChanged(e);

    /// <summary>Copies the current offsets and sizes to both scroll bars.</summary>
    private void UpdateScrollBars()
    {
        UpdateScrollBar(_state.VerticalScrollBar, ScrollableHeight, ViewportHeight, VerticalOffset);
        UpdateScrollBar(_state.HorizontalScrollBar, ScrollableWidth, ViewportWidth, HorizontalOffset);
    }

    /// <summary>Scrolls the content to the position chosen in the vertical bar.</summary>
    /// <param name="sender">The vertical scroll bar.</param>
    /// <param name="e">The scroll event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnVerticalScroll(object? sender, ScrollEventArgs e) => ScrollToVerticalOffset(e.NewValue);

    /// <summary>Scrolls the content to the position chosen in the horizontal bar.</summary>
    /// <param name="sender">The horizontal scroll bar.</param>
    /// <param name="e">The scroll event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnHorizontalScroll(object? sender, ScrollEventArgs e) => ScrollToHorizontalOffset(e.NewValue);

    /// <summary>Marks an axis active, then clears it if no later check replaced this one.</summary>
    /// <param name="property">The property that holds the state of the axis.</param>
    /// <param name="identifier">The identifier of the latest check on the axis.</param>
    /// <returns>A task that ends after the inactivity check.</returns>
    private async Task KeepAxisActiveAsync(DependencyProperty property, EventIdentifier identifier)
    {
        var currentEvent = identifier.GetNext();
        SetValue(property, BooleanBoxes.Of(true));
        await Task.Delay(GetInactivityDelay(Timeout));
        if (!identifier.IsEqual(currentEvent))
        {
            return;
        }

        SetValue(property, BooleanBoxes.Of(false));
    }
}
