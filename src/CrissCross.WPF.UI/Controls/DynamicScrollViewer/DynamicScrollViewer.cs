// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Controls;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Reports recent horizontal and vertical scrolling separately.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(DynamicScrollViewer), "DynamicScrollViewer.bmp")]
[DefaultEvent("ScrollChangedEvent")]
[DebuggerDisplay("{ToString(),nq}")]
public class DynamicScrollViewer : ScrollViewer, IScrollSpillControl
{
    /// <summary>Identifies the <see cref="IsScrollSpillEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsScrollSpillEnabledProperty =
        PassiveScrollViewer.IsScrollSpillEnabledProperty.AddOwner(typeof(DynamicScrollViewer));

    /// <summary>Property for <see cref="IsScrollingVertically"/>.</summary>
    public static readonly DependencyProperty IsScrollingVerticallyProperty = DependencyProperty.Register(
        nameof(IsScrollingVertically),
        typeof(bool),
        typeof(DynamicScrollViewer),
        new(false, IsScrollingVerticallyProperty_OnChanged));

    /// <summary>Property for <see cref="IsScrollingHorizontally"/>.</summary>
    public static readonly DependencyProperty IsScrollingHorizontallyProperty = DependencyProperty.Register(
        nameof(IsScrollingHorizontally),
        typeof(bool),
        typeof(DynamicScrollViewer),
        new(false, IsScrollingHorizontally_OnChanged));

    /// <summary>Property for <see cref="MinimalChange"/>.</summary>
    public static readonly DependencyProperty MinimalChangeProperty = DependencyProperty.Register(
        nameof(MinimalChange),
        typeof(double),
        typeof(DynamicScrollViewer),
        new(40D, MinimalChangeProperty_OnChanged));

    /// <summary>Property for <see cref="Timeout"/>.</summary>
    public static readonly DependencyProperty TimeoutProperty = DependencyProperty.Register(
        nameof(Timeout),
        typeof(int),
        typeof(DynamicScrollViewer),
        new(1200, TimeoutProperty_OnChanged));

    /// <summary>The timeout a new viewer starts with.</summary>
    private const int DefaultTimeoutMilliseconds = 1200;

    /// <summary>The scroll change a new viewer treats as scrolling.</summary>
    private const double DefaultMinimalChange = 40D;

    /// <summary>The maximum requested timeout that is used without clamping.</summary>
    private const int MaximumRequestedDelayMilliseconds = 10_000;

    /// <summary>The timeout used when the requested delay is too large.</summary>
    private const int MaximumScrollDelayMilliseconds = 1000;

    /// <summary>Identifies the latest vertical scroll check.</summary>
    private readonly EventIdentifier _verticalIdentifier = new();

    /// <summary>Identifies the latest horizontal scroll check.</summary>
    private readonly EventIdentifier _horizontalIdentifier = new();

    /// <summary>The values that change while the instance is in use.</summary>
    private DynamicScrollViewerState _state = new() { Timeout = DefaultTimeoutMilliseconds, MinimalChange = DefaultMinimalChange };

    /// <inheritdoc />
    public bool IsScrollSpillEnabled
    {
        get => (bool)GetValue(IsScrollSpillEnabledProperty);
        set => SetValue(IsScrollSpillEnabledProperty, BooleanBoxes.Of(value));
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
    /// <value>The default is 1,200 milliseconds. Values of 10,000 milliseconds or more use a 1,000 millisecond delay.</value>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Marks one axis as scrolling, then clears the mark if no later scroll of that axis replaced this one.</summary>
    /// <param name="viewer">The viewer that scrolled.</param>
    /// <param name="isVertical">Whether the vertical axis scrolled rather than the horizontal one.</param>
    /// <returns>A task that ends after the inactivity check. A delay below zero skips the wait.</returns>
    internal static async Task ShowScrollingAsync(DynamicScrollViewer viewer, bool isVertical)
    {
        // TODO: Optimize
        // My main assumption here is that each scroll causes a new "event / thread" to be assigned.
        // If more than Timeout has passed since the last event, there is no interaction.
        // We pass this value to the ScrollBar and link it to IsMouseOver.
        // This way we have a dynamic scrollbar that responds to scroll / mouse over.
        var identifier = isVertical ? viewer._verticalIdentifier : viewer._horizontalIdentifier;
        var property = isVertical ? IsScrollingVerticallyProperty : IsScrollingHorizontallyProperty;
        var currentEvent = identifier.GetNext();

        if (!(bool)viewer.GetValue(property))
        {
            viewer.SetValue(property, BooleanBoxes.Of(true));
        }

        var timeout = viewer._state.Timeout;
        if (timeout > -1)
        {
            await Task.Delay(timeout < MaximumRequestedDelayMilliseconds ? timeout : MaximumScrollDelayMilliseconds);
        }

        if (!identifier.IsEqual(currentEvent) || !(bool)viewer.GetValue(property))
        {
            return;
        }

        viewer.SetValue(property, BooleanBoxes.Of(false));
    }

    /// <summary>Scrolls with the wheel unless the viewer cannot move or should pass the input to a parent.</summary>
    /// <param name="e">The wheel event data, including the direction of travel.</param>
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    protected override void OnMouseWheel(System.Windows.Input.MouseWheelEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        if (ScrollSpill.LeavesWheel(this, IsScrollSpillEnabled, e.Delta))
        {
            return;
        }

        base.OnMouseWheel(e);
    }

    /// <summary>Updates each axis whose offset change exceeds the threshold after raising the scroll event.</summary>
    /// <param name="e">The scroll event data, including both offset changes.</param>
    /// <remarks>Overrides should call the base method to keep the scroll event and axis updates.</remarks>
    protected override void OnScrollChanged(ScrollChangedEventArgs e)
    {
        base.OnScrollChanged(e);

        if (e.HorizontalChange > _state.MinimalChange || e.HorizontalChange < -_state.MinimalChange)
        {
            _ = ShowScrollingAsync(this, false);
        }

        if ((e is null || e.VerticalChange <= _state.MinimalChange) && (e is null || e.VerticalChange >= -_state.MinimalChange))
        {
            return;
        }

        _ = ShowScrollingAsync(this, true);
    }

    /// <summary>Copies the vertical scrolling property to the cached state.</summary>
    /// <param name="d">The viewer whose vertical state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsScrollingVerticallyProperty_OnChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var scroll = (DynamicScrollViewer)d;

        scroll._state = scroll._state with { ScrollingVertically = scroll.IsScrollingVertically };
    }

    /// <summary>Copies the horizontal scrolling property to the cached state.</summary>
    /// <param name="d">The viewer whose horizontal state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsScrollingHorizontally_OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var scroll = (DynamicScrollViewer)d;

        scroll._state = scroll._state with { ScrollingHorizontally = scroll.IsScrollingHorizontally };
    }

    /// <summary>Copies the offset threshold to the cache used by scroll events.</summary>
    /// <param name="d">The viewer whose threshold changed.</param>
    /// <param name="e">The property change data.</param>
    private static void MinimalChangeProperty_OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var scroll = (DynamicScrollViewer)d;

        scroll._state = scroll._state with { MinimalChange = scroll.MinimalChange };
    }

    /// <summary>Copies the inactivity delay to the cache used by vertical scroll checks.</summary>
    /// <param name="d">The viewer whose delay changed.</param>
    /// <param name="e">The property change data.</param>
    private static void TimeoutProperty_OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var scroll = (DynamicScrollViewer)d;

        scroll._state = scroll._state with { Timeout = scroll.Timeout };
    }
}
