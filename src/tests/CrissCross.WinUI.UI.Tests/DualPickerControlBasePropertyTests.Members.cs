// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ColorState = CrissCross.Reactive.WinUI.UI.ColorState;
using DualPickerControlBase = CrissCross.Reactive.WinUI.UI.DualPickerControlBase;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ColorState = CrissCross.WinUI.UI.ColorState;
using DualPickerControlBase = CrissCross.WinUI.UI.DualPickerControlBase;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>Swapping exchanges the colors, and the hint color can be made the main color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapColorsAndSetMainColorFromHintColor_MoveTheStates() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DualPickerControlBase(),
            Gen.Select(Gen.Double.Unit, Gen.Double.Unit, Gen.Double.Unit, Drawn.Of),
            static (picker, input) =>
            {
                var (red, green, blue) = input;
                var first = Opaque(red, 0D, 0D);
                var second = Opaque(0D, green, 0D);
                var hint = Opaque(0D, 0D, blue);
                picker.ColorState = first;
                picker.SecondColorState = second;
                picker.HintColorState = hint;
                picker.SwapColors();
                var swapped = picker.ColorState == second && picker.SecondColorState == first;
                picker.SetMainColorFromHintColor();
                return swapped && picker.ColorState == hint && picker.SecondColorState == first;
            })).IsTrue();

    /// <summary>Each change of the hint setting is reported once, and writing the same value again is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnUseHintColorChanged_IsCalledOncePerChange() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbePicker(),
            Gen.Bool.Array[1, 8],
            static (picker, settings) =>
            {
                var expected = picker.Changes;
                var current = picker.UseHintColor;
                foreach (var use in settings)
                {
                    expected += use == current ? 0 : 1;
                    current = use;
                    picker.UseHintColor = use;
                }

                return picker.Changes == expected;
            })).IsTrue();

    /// <summary>Creates an opaque color.</summary>
    /// <param name="red">The red part.</param>
    /// <param name="green">The green part.</param>
    /// <param name="blue">The blue part.</param>
    /// <returns>The color.</returns>
    private static ColorState Opaque(double red, double green, double blue)
    {
        var state = default(ColorState);
        state.SetARGB(1D, red, green, blue);
        return state;
    }

    /// <summary>Counts the changes of the hint setting.</summary>
    private sealed class ProbePicker : DualPickerControlBase
    {
        /// <summary>Gets the number of changes.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnUseHintColorChanged() => Changes++;
    }
}
