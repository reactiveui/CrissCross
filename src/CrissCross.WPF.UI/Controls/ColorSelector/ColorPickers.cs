// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Keeps the selected color of a WPF picker and its editable components in sync.</summary>
internal static class ColorPickers
{
    /// <summary>The byte used for all four components before the picker reports a color.</summary>
    private const byte PreviousColorSentinelChannel = 5;

    /// <summary>Gets the selected color of a picker.</summary>
    internal static PickerColorChannel<IColorPickerHost> SelectedChannel { get; } = new(
        EnsureColor,
        static picker => picker.Color,
        static picker => picker.PickerState.IgnoreColorPropertyChange,
        static (picker, on) => picker.PickerState = picker.PickerState with { IgnoreColorPropertyChange = on },
        static picker => picker.PickerState.IgnoreColorChange,
        static (picker, on) => picker.PickerState = picker.PickerState with { IgnoreColorChange = on });

    /// <summary>Gets the secondary color of a picker.</summary>
    internal static PickerColorChannel<IDualColorPickerHost> SecondaryChannel { get; } = new(
        EnsureSecondaryColors,
        static picker => picker.SecondColor,
        static picker => picker.DualState.IgnoreSecondaryColorPropertyChange,
        static (picker, on) => picker.DualState = picker.DualState with { IgnoreSecondaryColorPropertyChange = on },
        static picker => picker.DualState.IgnoreSecondaryColorChange,
        static (picker, on) => picker.DualState = picker.DualState with { IgnoreSecondaryColorChange = on });

    /// <summary>Gets the hint color of a picker.</summary>
    internal static PickerColorChannel<IDualColorPickerHost> HintChannel { get; } = new(
        EnsureSecondaryColors,
        static picker => picker.HintNotifyableColor,
        static picker => picker.DualState.IgnoreHintColorPropertyChange,
        static (picker, on) => picker.DualState = picker.DualState with { IgnoreHintColorPropertyChange = on },
        static picker => picker.DualState.IgnoreHintNotifyableColorChange,
        static (picker, on) => picker.DualState = picker.DualState with { IgnoreHintNotifyableColorChange = on });

    /// <summary>The state of a new picker.</summary>
    /// <returns>A state whose reported color matches no real selection.</returns>
    internal static PickerControlBaseState NewState() => new()
    {
        PreviousColor = Color.FromArgb(
            PreviousColorSentinelChannel,
            PreviousColorSentinelChannel,
            PreviousColorSentinelChannel,
            PreviousColorSentinelChannel),
    };

    /// <summary>The state of a new picker with a secondary and a hint color.</summary>
    /// <returns>A state whose decorators are made with the colors.</returns>
    internal static DualPickerControlBaseState NewDualState() => new() { SecondColorDecorator = null!, HintColorDecorator = null! };

    /// <summary>The metadata of the color state property. The default is opaque black.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata ColorStateMetadata() =>
        new(new ColorState(new(0, 0, 0), 1, new(0, 0, 0), new(0, 0, 0)), OnColorStateChanged);

    /// <summary>The metadata of the selected color property. The default is black.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata SelectedColorMetadata() =>
        new(Colors.Black, static (d, args) => Take(SelectedChannel, d, args));

    /// <summary>The metadata of the second color state property. The default is opaque white.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata SecondColorStateMetadata() =>
        new(new ColorState(new(1, 1, 1), 1, new(0, 0, 1), new(0, 0, 1)), OnSecondColorStateChanged);

    /// <summary>The metadata of the secondary color property. The default is white.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata SecondaryColorMetadata() =>
        new(Colors.White, static (d, args) => Take(SecondaryChannel, d, args));

    /// <summary>The metadata of the hint color state property. The default has zero opacity.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata HintColorStateMetadata() =>
        new(new ColorState(new(0, 0, 0), 0, new(0, 0, 0), new(0, 0, 0)), OnHintColorStateChanged);

    /// <summary>The metadata of the hint color property. The default is transparent.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata HintColorMetadata() =>
        new(Colors.Transparent, static (d, args) => Take(HintChannel, d, args));

    /// <summary>Creates the color channels once.</summary>
    /// <param name="picker">The picker.</param>
    /// <remarks>Markup sets the color properties before initialization ends, so their callbacks call this too.</remarks>
    internal static void EnsureColor(IColorPickerHost picker)
    {
        if (picker.Color is not null)
        {
            return;
        }

        picker.Color = new(picker);
        picker.Color.PropertyChanged += (_, _) => UpdateSelectedColor(picker);
        picker.ColorChanged += (_, args) =>
            Publish(SelectedChannel, picker, PickerControlBase.SelectedColorProperty, ((ColorRoutedEventArgs)args).Color);
    }

    /// <summary>Creates the second and hint color channels once.</summary>
    /// <param name="picker">The picker.</param>
    internal static void EnsureSecondaryColors(IDualColorPickerHost picker)
    {
        if (picker.SecondColor is not null)
        {
            return;
        }

        picker.DualState = picker.DualState with { SecondColorDecorator = new(picker), HintColorDecorator = new(picker) };
        picker.SecondColor = new(picker.DualState.SecondColorDecorator);
        picker.SecondColor.PropertyChanged += (_, _) =>
            Publish(SecondaryChannel, picker, DualPickerControlBase.SecondaryColorProperty, PickerColorCopy.ToColor(picker.SecondColor));
        picker.HintNotifyableColor = new(picker.DualState.HintColorDecorator);
        picker.HintNotifyableColor.PropertyChanged += (_, _) =>
            Publish(HintChannel, picker, DualPickerControlBase.HintColorProperty, PickerColorCopy.ToColor(picker.HintNotifyableColor));
    }

    /// <summary>Copies a new value of a color property into its notifiable color, without it being written back.</summary>
    /// <typeparam name="THost">The picker that holds the color.</typeparam>
    /// <param name="channel">The color.</param>
    /// <param name="d">The picker whose property changed.</param>
    /// <param name="args">The property change that holds the new color.</param>
    internal static void Take<THost>(PickerColorChannel<THost> channel, DependencyObject d, DependencyPropertyChangedEventArgs args)
        where THost : class, IColorPickerHost
    {
        var picker = (THost)(object)d;
        if (channel.IgnoresProperty(picker))
        {
            return;
        }

        channel.Ensure(picker);
        channel.GuardNotifiable(picker, true);
        PickerColorCopy.Copy((Color)args.NewValue, channel.Notifiable(picker));
        channel.GuardNotifiable(picker, false);
    }

    /// <summary>Writes a color the notifiable color changed to into its property, without it being copied back.</summary>
    /// <typeparam name="THost">The picker that holds the color.</typeparam>
    /// <param name="channel">The color.</param>
    /// <param name="picker">The picker.</param>
    /// <param name="property">The dependency property of the color.</param>
    /// <param name="color">The new color.</param>
    internal static void Publish<THost>(PickerColorChannel<THost> channel, THost picker, DependencyProperty property, Color color)
        where THost : class, IColorPickerHost
    {
        if (channel.IgnoresNotifiable(picker))
        {
            return;
        }

        channel.GuardProperty(picker, true);
        picker.SetCurrentValue(property, color);
        channel.GuardProperty(picker, false);
    }

    /// <summary>Exchanges the full states of the main and secondary colors.</summary>
    /// <param name="picker">The picker.</param>
    internal static void SwapColors(IDualColorPickerHost picker)
    {
        var main = picker.ColorState;
        var second = picker.SecondColorState;
        picker.SecondColorState = main;
        picker.ColorState = second;
    }

    /// <summary>Updates the selected color from the notifyable color.</summary>
    /// <param name="picker">The picker.</param>
    private static void UpdateSelectedColor(IColorPickerHost picker)
    {
        var newColor = PickerColorCopy.ToColor(picker.Color);
        if (newColor == picker.PickerState.PreviousColor)
        {
            return;
        }

        picker.RaiseEvent(new ColorRoutedEventArgs(PickerControlBase.ColorChangedEvent, newColor));
        picker.PickerState = picker.PickerState with { PreviousColor = newColor };
    }

    /// <summary>Reports component changes when the picker receives a new color state.</summary>
    /// <param name="d">The picker whose stored state changed.</param>
    /// <param name="args">The property change data that includes the prior color state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnColorStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var picker = (IColorPickerHost)d;
        EnsureColor(picker);
        picker.Color.UpdateEverything((ColorState)args.OldValue);
    }

    /// <summary>Notifies bindings that the secondary color state has changed.</summary>
    /// <param name="d">The picker whose secondary state changed.</param>
    /// <param name="args">The property change containing the old state for comparison.</param>
    private static void OnSecondColorStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var picker = (IDualColorPickerHost)d;
        EnsureSecondaryColors(picker);
        picker.SecondColor.UpdateEverything((ColorState)args.OldValue);
    }

    /// <summary>Notifies bindings that the hint color state has changed.</summary>
    /// <param name="d">The picker whose hint state changed.</param>
    /// <param name="args">The property change containing the old state for comparison.</param>
    private static void OnHintColorStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var picker = (IDualColorPickerHost)d;
        EnsureSecondaryColors(picker);
        picker.HintNotifyableColor.UpdateEverything((ColorState)args.OldValue);
    }
}
