// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a button with two parts that can be invoked separately. One part behaves like a standard button
/// and the other part invokes a flyout.</summary>
[TemplatePart(Name = TemplateElementToggleButton, Type = typeof(System.Windows.Controls.Primitives.ToggleButton))]
[DebuggerDisplay("{ToString(),nq}")]
public partial class SplitButton : System.Windows.Controls.Button, IStyledButton, IDisposable
{
    /// <summary>Property for <see cref="Flyout"/>.</summary>
    public static readonly DependencyProperty FlyoutProperty = DependencyProperty.Register(
        nameof(Flyout),
        typeof(object),
        typeof(SplitButton),
        new(null, OnFlyoutChangedCallback));

    /// <summary>Property for <see cref="IsDropDownOpen"/>.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
        nameof(IsDropDownOpen),
        typeof(bool),
        typeof(SplitButton),
        new(false, OnIsDropDownOpenChanged));

    /// <summary>Template element represented by the <c>ToggleButton</c> name.</summary>
    private const string TemplateElementToggleButton = "ToggleButton";

    /// <summary>The values that change while the instance is in use.</summary>
    private SplitButtonState _state;

    /// <summary>Prevents repeated disposal from detaching the same handler twice.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="SplitButton"/> class.</summary>
    public SplitButton() => Unloaded += OnUnloaded;

    /// <summary>Gets or sets the flyout. The drop-down part uses a context menu.</summary>
    [Bindable(true)]
    public object? Flyout
    {
        get => GetValue(FlyoutProperty);
        set => SetValue(FlyoutProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the drop-down is open.</summary>
    /// <value>The state reported by the menu. The initial value is <c>false</c>.</value>
    /// <remarks>The base control does not open or close the menu when this property is assigned.</remarks>
    [Bindable(true)]
    [Browsable(false)]
    [Category("Appearance")]
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the control responsible for toggling the drop-down button.</summary>
    /// <remarks>A template that uses a plain WPF toggle button works, but this property gives <see langword="null"/> for it.</remarks>
    protected ToggleButton SplitButtonToggleButton
    {
        get => (_state.SplitButtonToggleButton as ToggleButton)!;
        set => _state = _state with { SplitButtonToggleButton = value };
    }

    /// <summary>Attaches the open-menu action to the toggle button in the template.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // The arrow of an earlier template must stop opening the menu. A template may leave the arrow out.
        _state.SplitButtonToggleButton?.Click -= OnSplitButtonToggleButtonOnClick;
        _state = _state with { SplitButtonToggleButton = GetTemplateChild(TemplateElementToggleButton) as System.Windows.Controls.Primitives.ToggleButton };
        _state.SplitButtonToggleButton?.Click += OnSplitButtonToggleButtonOnClick;
    }

    /// <summary>Detaches the unload handler.</summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Marks the drop-down as closed when the menu closes.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnContextMenuClosed(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.Of(false));

    /// <summary>Marks the drop-down as open when the menu opens.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnContextMenuOpened(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.Of(true));

    /// <summary>Lets subclasses respond to an open-state change. The base method takes no action.</summary>
    /// <param name="currentValue">The new open state.</param>
    protected virtual void OnIsDropDownOpenChanged(bool currentValue) { }

    /// <summary>Detaches the click handler from the template toggle button.</summary>
    protected virtual void ReleaseTemplateResources()
    {
        // There is no toggle button until the template has been applied.
        _state.SplitButtonToggleButton?.Click -= OnSplitButtonToggleButtonOnClick;
    }

    /// <summary>Marks the button disposed and can detach its unload handler.</summary>
    /// <param name="disposing"><c>true</c> to detach the managed handler; otherwise, <c>false</c>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (disposing)
        {
            Unloaded -= OnUnloaded;
        }

        // TODO: free unmanaged resources (unmanaged objects) and override finalizer
        // TODO: set large fields to null
    }

    /// <summary>Records a context menu and listens for its open and close events.</summary>
    /// <param name="value">The new flyout. Values other than context menus open nothing.</param>
    protected virtual void OnFlyoutChangedCallback(object value)
    {
        if (_state.ContextMenu is { } previous)
        {
            previous.Opened -= OnContextMenuOpened;
            previous.Closed -= OnContextMenuClosed;
        }

        var menu = value as ContextMenu;
        _state = _state with { ContextMenu = menu };
        if (menu is null)
        {
            return;
        }

        menu.Opened += OnContextMenuOpened;
        menu.Closed += OnContextMenuClosed;
    }

    /// <summary>Passes the new open state to the control's override.</summary>
    /// <param name="d">The split button whose open state changed.</param>
    /// <param name="e">The property change data containing the new state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnIsDropDownOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((SplitButton)d).OnIsDropDownOpenChanged((bool)e.NewValue);

    /// <summary>Passes the new flyout to the control's menu setup method.</summary>
    /// <param name="d">The split button whose flyout changed.</param>
    /// <param name="e">The property change data containing the new flyout.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnFlyoutChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((SplitButton)d).OnFlyoutChangedCallback(e.NewValue);

    /// <summary>Opens the context menu below the control at no less than the control's width.</summary>
    /// <param name="sender">The template toggle button that opened the menu.</param>
    /// <param name="e">The routed click event data.</param>
    private void OnSplitButtonToggleButtonOnClick(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Primitives.ToggleButton || _state.ContextMenu is not { } menu)
        {
            return;
        }

        menu.SetCurrentValue(MinWidthProperty, ActualWidth);
        menu.SetCurrentValue(ContextMenu.PlacementTargetProperty, this);
        menu.SetCurrentValue(
            ContextMenu.PlacementProperty,
            System.Windows.Controls.Primitives.PlacementMode.Bottom);
        menu.SetCurrentValue(ContextMenu.IsOpenProperty, BooleanBoxes.Of(true));
    }

    /// <summary>Releases the template click handler when the control unloads.</summary>
    /// <param name="sender">The split button that unloaded.</param>
    /// <param name="e">The routed unload event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded(object sender, RoutedEventArgs e) => ReleaseTemplateResources();
}
