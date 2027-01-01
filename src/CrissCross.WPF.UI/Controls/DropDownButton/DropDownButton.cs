// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Opens a context menu below the button when the user clicks it.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class DropDownButton : System.Windows.Controls.Button, IStyledButton
{
    /// <summary>Property for <see cref="Flyout"/>.</summary>
    public static readonly DependencyProperty FlyoutProperty = DependencyProperty.Register(
        nameof(Flyout),
        typeof(object),
        typeof(DropDownButton),
        new(null, OnFlyoutChangedCallback));

    /// <summary>Property for <see cref="IsDropDownOpen"/>.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
        nameof(IsDropDownOpen),
        typeof(bool),
        typeof(DropDownButton),
        new(false, OnIsDropDownOpenChanged));

    /// <summary>The values that change while the instance is in use.</summary>
    private DropDownButtonState _state;

    /// <summary>Gets or sets the flyout associated with this button. The button uses context menus as flyouts.</summary>
    [Bindable(true)]
    public object? Flyout
    {
        get => GetValue(FlyoutProperty);
        set => SetValue(FlyoutProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the drop-down is open.</summary>
    /// <value>The open state reported by the menu. The initial value is <c>false</c>.</value>
    /// <remarks>Assigning this property does not open or close the context menu.</remarks>
    [Bindable(true)]
    [Browsable(false)]
    [Category("Appearance")]
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Tracks the open and closed events of a context menu assigned as the flyout.</summary>
    /// <param name="value">The new flyout. Values other than context menus open nothing.</param>
    protected virtual void OnFlyoutChangedCallback(object value)
    {
        if (_state.ContextMenu is not null)
        {
            _state.ContextMenu.Opened -= OnContextMenuOpened;
            _state.ContextMenu.Closed -= OnContextMenuClosed;
        }

        _state = _state with { ContextMenu = value as ContextMenu };
        if (_state.ContextMenu is null)
        {
            return;
        }

        _state.ContextMenu.Opened += OnContextMenuOpened;
        _state.ContextMenu.Closed += OnContextMenuClosed;
    }

    /// <summary>Marks the drop-down as closed when the context menu closes.</summary>
    /// <param name="sender">The context menu that closed.</param>
    /// <param name="e">The data for the close event.</param>
    protected virtual void OnContextMenuClosed(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.Of(false));

    /// <summary>Marks the drop-down as open when the context menu opens.</summary>
    /// <param name="sender">The context menu that opened.</param>
    /// <param name="e">The data for the open event.</param>
    protected virtual void OnContextMenuOpened(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.Of(true));

    /// <summary>Provides an extension point for handling the drop-down state. The base method takes no action.</summary>
    /// <param name="currentValue">The open state supplied by the caller.</param>
    protected virtual void OnIsDropDownOpenChanged(bool currentValue) { }

    /// <summary>Runs the normal click action, then opens the menu below the button at no less than the button's width.</summary>
    protected override void OnClick()
    {
        base.OnClick();

        if (_state.ContextMenu is null)
        {
            return;
        }

        _state.ContextMenu.SetCurrentValue(MinWidthProperty, ActualWidth);
        _state.ContextMenu.SetCurrentValue(ContextMenu.PlacementTargetProperty, this);
        _state.ContextMenu.SetCurrentValue(
            ContextMenu.PlacementProperty,
            System.Windows.Controls.Primitives.PlacementMode.Bottom);
        _state.ContextMenu.SetCurrentValue(ContextMenu.IsOpenProperty, BooleanBoxes.Of(true));
    }

    /// <summary>Passes a changed flyout value to the button's menu setup method.</summary>
    /// <param name="d">The button whose flyout changed.</param>
    /// <param name="e">The property change data containing the new flyout.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnFlyoutChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((DropDownButton)d).OnFlyoutChangedCallback(e.NewValue);

    /// <summary>Passes a changed drop-down state to the button's extension point.</summary>
    /// <param name="d">The button whose state changed.</param>
    /// <param name="e">The property change data containing the new state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnIsDropDownOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((DropDownButton)d).OnIsDropDownOpenChanged((bool)e.NewValue);
}
