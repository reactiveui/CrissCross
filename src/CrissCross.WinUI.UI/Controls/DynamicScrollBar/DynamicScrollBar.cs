// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Keeps a scroll bar active during scrolling or while the pointer is over it.</summary>
/// <remarks>The native scroll bar cannot be derived from, so this control hosts one in its template.</remarks>
[TemplatePart(Name = PartScrollBar, Type = typeof(ScrollBar))]
[TemplateVisualState(GroupName = "InteractionStates", Name = "Idle")]
[TemplateVisualState(GroupName = "InteractionStates", Name = "Interacted")]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class DynamicScrollBar : RangeBase
{
    /// <summary>Property for <see cref="IsScrolling"/>.</summary>
    public static readonly DependencyProperty IsScrollingProperty = DependencyProperty.Register(
        nameof(IsScrolling),
        typeof(bool),
        typeof(DynamicScrollBar),
        new(false, static (d, _) => ((DynamicScrollBar)d).StartInteractionCheck()));

    /// <summary>Property for <see cref="IsInteracted"/>.</summary>
    public static readonly DependencyProperty IsInteractedProperty = DependencyProperty.Register(
        nameof(IsInteracted),
        typeof(bool),
        typeof(DynamicScrollBar),
        new(false, static (d, _) => ((DynamicScrollBar)d).OnIsInteractedChanged()));

    /// <summary>Property for <see cref="Timeout"/>.</summary>
    public static readonly DependencyProperty TimeoutProperty = DependencyProperty.Register(
        nameof(Timeout),
        typeof(int),
        typeof(DynamicScrollBar),
        new(DefaultTimeoutMilliseconds));

    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation),
        typeof(Orientation),
        typeof(DynamicScrollBar),
        new(Orientation.Vertical));

    /// <summary>Property for <see cref="ViewportSize"/>.</summary>
    public static readonly DependencyProperty ViewportSizeProperty = DependencyProperty.Register(
        nameof(ViewportSize),
        typeof(double),
        typeof(DynamicScrollBar),
        new(0D, static (d, _) => ((DynamicScrollBar)d).CopyRangeToPart()));

    /// <summary>The name of the native scroll bar in the template.</summary>
    private const string PartScrollBar = "PART_ScrollBar";

    /// <summary>The default inactivity delay, in milliseconds.</summary>
    private const int DefaultTimeoutMilliseconds = 1000;

    /// <summary>Identifies which interaction check should publish its result.</summary>
    private readonly EventIdentifier _interactiveIdentifier = new();

    /// <summary>The values that change.</summary>
    private DynamicScrollBarState _state;

    /// <summary>Initializes a new instance of the <see cref="DynamicScrollBar"/> class.</summary>
    public DynamicScrollBar() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(DynamicScrollBar));

    /// <summary>Occurs when the user moves the thumb or presses a part of the bar.</summary>
    public event EventHandler<ScrollEventArgs>? Scroll;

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
        set => SetValue(IsInteractedProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the inactivity delay in milliseconds before the bar becomes inactive.</summary>
    /// <value>
    /// The delay after scrolling ends and the pointer leaves. The default is 1,000 milliseconds.
    /// Negative values skip the delay.
    /// </value>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Gets or sets the direction in which the bar scrolls.</summary>
    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>Gets or sets how much of the content is visible, which sets the length of the thumb.</summary>
    public double ViewportSize
    {
        get => (double)GetValue(ViewportSizeProperty);
        set => SetValue(ViewportSizeProperty, value);
    }

    /// <summary>Records where the pointer is and rechecks whether the bar should be active.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="isOver">Whether the pointer is over the bar.</param>
    internal static void SetPointerOver(DynamicScrollBar bar, bool isOver)
    {
        bar._state = bar._state with { IsPointerOver = isOver };
        bar.StartInteractionCheck();
    }

    /// <summary>Takes over a scroll of the native scroll bar and announces it.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="value">The position that was scrolled to.</param>
    /// <param name="e">The scroll event data.</param>
    internal static void Scrolled(DynamicScrollBar bar, double value, ScrollEventArgs e)
    {
        bar.Value = value;
        bar.Scroll?.Invoke(bar, e);
    }

    /// <summary>Forwards the scroll event of the native scroll bar.</summary>
    /// <param name="sender">The native scroll bar.</param>
    /// <param name="e">The scroll event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void OnScrollBarScroll(object sender, ScrollEventArgs e) => Scrolled(this, e.NewValue, e);

    /// <summary>Connects the native scroll bar of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_state.ScrollBar is { } previous)
        {
            previous.Scroll -= OnScrollBarScroll;
            previous.ValueChanged -= OnScrollBarValueChanged;
        }

        _state = _state with { ScrollBar = GetTemplateChild(PartScrollBar) as ScrollBar };
        if (_state.ScrollBar is { } current)
        {
            CopyRangeToPart();
            current.Scroll += OnScrollBarScroll;
            current.ValueChanged += OnScrollBarValueChanged;
        }

        UpdateInteractionState(false);
    }

    /// <summary>Shows the new smallest value in the native scroll bar.</summary>
    /// <param name="oldMinimum">The previous smallest value.</param>
    /// <param name="newMinimum">The new smallest value.</param>
    protected override void OnMinimumChanged(double oldMinimum, double newMinimum)
    {
        base.OnMinimumChanged(oldMinimum, newMinimum);
        CopyRangeToPart();
    }

    /// <summary>Shows the new largest value in the native scroll bar.</summary>
    /// <param name="oldMaximum">The previous largest value.</param>
    /// <param name="newMaximum">The new largest value.</param>
    protected override void OnMaximumChanged(double oldMaximum, double newMaximum)
    {
        base.OnMaximumChanged(oldMaximum, newMaximum);
        CopyRangeToPart();
    }

    /// <summary>Moves the thumb of the native scroll bar to the new value.</summary>
    /// <param name="oldValue">The previous value.</param>
    /// <param name="newValue">The new value.</param>
    protected override void OnValueChanged(double oldValue, double newValue)
    {
        base.OnValueChanged(oldValue, newValue);
        CopyRangeToPart();
    }

    /// <summary>Rechecks whether the bar should be active when the pointer enters.</summary>
    /// <param name="e">The pointer enter event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        SetPointerOver(this, true);
    }

    /// <summary>Rechecks whether the bar should be active when the pointer leaves.</summary>
    /// <param name="e">The pointer leave event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        SetPointerOver(this, false);
    }

    /// <summary>Shows the new interaction state and rechecks whether it should end.</summary>
    private void OnIsInteractedChanged()
    {
        UpdateInteractionState(true);
        StartInteractionCheck();
    }

    /// <summary>Shows or fades the bar to match <see cref="IsInteracted"/>.</summary>
    /// <param name="useTransitions">Whether the change is animated.</param>
    private void UpdateInteractionState(bool useTransitions) =>
        _ = VisualStateManager.GoToState(this, IsInteracted ? "Interacted" : "Idle", useTransitions);

    /// <summary>Copies the range, the value and the viewport to the native scroll bar.</summary>
    private void CopyRangeToPart()
    {
        if (_state.ScrollBar is not { } scrollBar)
        {
            return;
        }

        _state = _state with { IsCopyingRange = true };
        scrollBar.Minimum = Minimum;
        scrollBar.Maximum = Maximum;
        scrollBar.SmallChange = SmallChange;
        scrollBar.LargeChange = LargeChange;
        scrollBar.ViewportSize = ViewportSize;
        scrollBar.Value = Value;
        _state = _state with { IsCopyingRange = false };
    }

    /// <summary>Takes over the value that the user chose in the native scroll bar.</summary>
    /// <param name="sender">The native scroll bar.</param>
    /// <param name="e">The value change data.</param>
    private void OnScrollBarValueChanged(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (_state.IsCopyingRange)
        {
            return;
        }

        Value = e.NewValue;
    }

    /// <summary>Rechecks the interaction state without waiting for the result.</summary>
    private void StartInteractionCheck() => _ = UpdateInteractionAsync();

    /// <summary>Activates the bar immediately. Delays deactivation and skips updates superseded by a later check.</summary>
    /// <returns>A task that ends when the check applies or skips the state change.</returns>
    private async Task UpdateInteractionAsync()
    {
        var currentEvent = _interactiveIdentifier.GetNext();
        var shouldInteract = _state.IsPointerOver || IsScrolling;
        if (shouldInteract == IsInteracted)
        {
            return;
        }

        if (!shouldInteract && Timeout > 0)
        {
            await Task.Delay(Timeout);
        }

        if (!_interactiveIdentifier.IsEqual(currentEvent))
        {
            return;
        }

        IsInteracted = shouldInteract;
    }
}
