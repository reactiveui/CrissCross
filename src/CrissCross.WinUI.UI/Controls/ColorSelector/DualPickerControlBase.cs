// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Tracks a secondary color and a hint color alongside the main picker color.</summary>
/// <seealso cref="PickerControlBase" />
/// <seealso cref="ISecondColorStorage" />
/// <seealso cref="IHintColorStateStorage" />
[DebuggerDisplay("DualPickerControlBase: {SecondaryColor}")]
public partial class DualPickerControlBase : Control, IDualColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(DualPickerControlBase),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(DualPickerControlBase),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(DualPickerControlBase),
        new(null));

    /// <summary>Follows a change of the color channels.</summary>
    protected virtual void OnComponentsChanged()
    {
    }

    /// <summary>Follows a change of the hint color setting.</summary>
    protected virtual void OnUseHintColorChanged()
    {
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.OnComponentsChanged() => OnComponentsChanged();

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.RaiseColorChanged(Windows.UI.Color color) => ColorChanged?.Invoke(this, new(color));

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IDualColorPickerHost.OnUseHintColorChanged() => OnUseHintColorChanged();
}
