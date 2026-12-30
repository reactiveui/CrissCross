// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using Color = System.Windows.Media.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>What the pickers with a second and a hint colour do with them.</summary>
internal static class DualPickerContract
{
    /// <summary>Gives a picker new second and hint states, swaps, then takes the hint colour as the main one.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="secondProperty">The picker's second state property.</param>
    /// <param name="hintProperty">The picker's hint state property.</param>
    /// <param name="second">The second colour.</param>
    /// <param name="hint">The hint colour.</param>
    /// <returns>Whether each colour ended up where the calls put it.</returns>
    internal static bool SwapsAndTakesHint(IDualColorPickerHost picker, DependencyProperty secondProperty, DependencyProperty hintProperty, Color second, Color hint)
    {
        var element = (FrameworkElement)picker;
        ColorPickers.EnsureColor(picker);
        ColorPickers.EnsureSecondaryColors(picker);
        var secondState = PickerContract.StateOf(second);
        var hintState = PickerContract.StateOf(hint);
        element.SetValue(secondProperty, secondState);
        element.SetValue(hintProperty, hintState);
        var stored = element.GetValue(secondProperty).Equals(secondState)
            && element.GetValue(hintProperty).Equals(hintState)
            && PickerColorCopy.ToColor(picker.SecondColor) == second
            && PickerColorCopy.ToColor(picker.HintNotifyableColor) == hint;
        var main = picker.ColorState;
        ColorPickers.SwapColors(picker);
        var swapped = picker.ColorState.Equals(secondState) && picker.SecondColorState.Equals(main);
        picker.ColorState = hintState;
        return stored && swapped && picker.SelectedColor == hint;
    }
}
