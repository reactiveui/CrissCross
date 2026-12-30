// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using Color = System.Windows.Media.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>What every colour picker does with its public members. Each picker's own tests pass their members in.</summary>
internal static class PickerContract
{
    /// <summary>Gets opaque colours other than black, which is what a new picker already shows.</summary>
    internal static Gen<Color> Colours { get; } = Gen.Select(Gen.Int[1, byte.MaxValue], Gen.Byte, Gen.Byte, static (red, green, blue) => Color.FromRgb((byte)red, green, blue));

    /// <summary>Gets the state a picker holds once a colour is selected on it.</summary>
    /// <param name="colour">The colour.</param>
    /// <returns>The state.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ColorState StateOf(Color colour) => new ColorSliders { SelectedColor = colour }.ColorState;

    /// <summary>Gives a picker a new state and checks the members that must follow it.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="stateProperty">The picker's state property.</param>
    /// <param name="colorProperty">The picker's notifiable colour property.</param>
    /// <param name="changed">The picker's colour changed event.</param>
    /// <param name="colour">The colour of the new state.</param>
    /// <returns>Whether the property, the colour, the selection and the event all followed.</returns>
    internal static bool FollowsState(IColorPickerHost picker, DependencyProperty stateProperty, DependencyProperty colorProperty, RoutedEvent changed, Color colour)
    {
        var element = (FrameworkElement)picker;
        var heard = 0;
        element.AddHandler(changed, new EventHandler<RoutedEventArgs>((_, _) => heard++));
        ColorPickers.EnsureColor(picker);
        var state = StateOf(colour);
        element.SetValue(stateProperty, state);
        return element.GetValue(stateProperty).Equals(state)
            && ReferenceEquals(element.GetValue(colorProperty), picker.Color)
            && PickerColorCopy.ToColor(picker.Color) == colour
            && picker.SelectedColor == colour
            && heard > 0;
    }
}
