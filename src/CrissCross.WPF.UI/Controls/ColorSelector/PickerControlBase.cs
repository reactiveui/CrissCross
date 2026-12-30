// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A base for a WPF color picker that keeps its selected color and editable components in sync.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class PickerControlBase : System.Windows.Controls.UserControl, IColorPickerHost
{
    /// <summary>Identifies the dependency property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(PickerControlBase),
        ColorPickers.ColorStateMetadata());

    /// <summary>Identifies the dependency property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(PickerControlBase),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Identifies the dependency property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(PickerControlBase),
        new((object?)null));

    /// <summary>Identifies the <see cref="ColorChanged"/> event that bubbles up the control tree.</summary>
    public static readonly RoutedEvent ColorChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ColorChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(PickerControlBase));

    /// <summary>Occurs when the picker reports a different color in <see cref="ColorRoutedEventArgs"/>.</summary>
    public event EventHandler<RoutedEventArgs> ColorChanged
    {
        add => AddHandler(ColorChangedEvent, value);
        remove => RemoveHandler(ColorChangedEvent, value);
    }

    /// <summary>Gets or sets the component values for the picker's color models.</summary>
    public ColorState ColorState
    {
        get => (ColorState)GetValue(ColorStateProperty);
        set => SetCurrentValue(ColorStateProperty, value);
    }

    /// <summary>Gets or sets the selected color. Changing it updates the opacity and RGB components.</summary>
    public Color SelectedColor
    {
        get => (Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the color model that supplies editable components to WPF bindings.</summary>
    public NotifyableColor Color
    {
        get => (NotifyableColor)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <inheritdoc />
    PickerControlBaseState IColorPickerHost.PickerState { get; set; } = ColorPickers.NewState();

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        ColorPickers.EnsureColor(this);
    }
}
