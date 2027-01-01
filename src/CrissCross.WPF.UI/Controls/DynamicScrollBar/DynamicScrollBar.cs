// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Input;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps a scroll bar active during scrolling or while the pointer is over it.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(DynamicScrollBar), "DynamicScrollBar.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public class DynamicScrollBar : System.Windows.Controls.Primitives.ScrollBar
{
    /// <summary>Property for <see cref="IsScrolling"/>.</summary>
    public static readonly DependencyProperty IsScrollingProperty = DependencyProperty.Register(
        nameof(IsScrolling),
        typeof(bool),
        typeof(DynamicScrollBar),
        new(false, IsScrollingProperty_OnChange));

    /// <summary>Property for <see cref="IsInteracted"/>.</summary>
    public static readonly DependencyProperty IsInteractedProperty = DependencyProperty.Register(
        nameof(IsInteracted),
        typeof(bool),
        typeof(DynamicScrollBar),
        new(false, IsInteractedProperty_OnChange));

    /// <summary>Property for <see cref="Timeout"/>.</summary>
    public static readonly DependencyProperty TimeoutProperty = DependencyProperty.Register(
        nameof(Timeout),
        typeof(int),
        typeof(DynamicScrollBar),
        new(1000));

    /// <summary>Identifies which interaction check should publish its result.</summary>
    private readonly EventIdentifier _interactiveIdentifier = new();

    /// <summary>The values that change while the instance is in use.</summary>
    private DynamicScrollBarState _state;

    /// <summary>Gets or sets a value indicating whether scrolling should keep the bar active.</summary>
    public bool IsScrolling
    {
        get => (bool)GetValue(IsScrollingProperty);
        set => SetValue(IsScrollingProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether scrolling or pointer activity keeps the bar active.</summary>
    public bool IsInteracted
    {
        get => (bool)GetValue(IsInteractedProperty);
        set
        {
            if ((bool)GetValue(IsInteractedProperty) == value)
            {
                return;
            }

            SetValue(IsInteractedProperty, BooleanBoxes.Of(value));
        }
    }

    /// <summary>Gets or sets the inactivity delay in milliseconds before the bar becomes inactive.</summary>
    /// <value>The delay after scrolling ends and the pointer leaves. The default is 1,000 milliseconds.</value>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Decides whether the bar should be shown large.</summary>
    /// <param name="pointerOver">Whether the pointer is over the bar.</param>
    /// <param name="scrolling">Whether the content is being scrolled.</param>
    /// <returns><see langword="true"/> while either is so.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool ShouldShow(bool pointerOver, bool scrolling) => pointerOver || scrolling;

    /// <summary>Rechecks whether the bar should be active when the pointer enters.</summary>
    /// <param name="e">The pointer enter event data.</param>
    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);

        _ = UpdateScroll().GetAwaiter();
    }

    /// <summary>Rechecks whether the bar should be active when the pointer leaves.</summary>
    /// <param name="e">The pointer leave event data.</param>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);

        _ = UpdateScroll().GetAwaiter();
    }

    /// <summary>Records a scrolling change and rechecks whether the bar should be active.</summary>
    /// <param name="d">The scroll bar whose scrolling state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsScrollingProperty_OnChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var bar = (DynamicScrollBar)d;

        bar._state = bar._state with { IsScrolling = bar.IsScrolling };

        _ = bar.UpdateScroll().GetAwaiter();
    }

    /// <summary>Records an interaction change and rechecks whether the bar should be active.</summary>
    /// <param name="d">The scroll bar whose interaction state changed.</param>
    /// <param name="e">The property change data.</param>
    private static void IsInteractedProperty_OnChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var bar = (DynamicScrollBar)d;

        bar._state = bar._state with { IsInteracted = bar.IsInteracted };

        _ = bar.UpdateScroll().GetAwaiter();
    }

    /// <summary>Activates the bar immediately. Delays deactivation and skips updates superseded by a later check.</summary>
    /// <returns>A task that ends when the check applies or skips the state change.</returns>
    private async Task UpdateScroll()
    {
        var currentEvent = _interactiveIdentifier.GetNext();
        var shouldScroll = ShouldShow(IsMouseOver, _state.IsScrolling);

        if (shouldScroll == _state.IsInteracted)
        {
            return;
        }

        if (!shouldScroll)
        {
            await Task.Delay(Timeout);
        }

        if (!_interactiveIdentifier.IsEqual(currentEvent))
        {
            return;
        }

        IsInteracted = shouldScroll;
    }
}
