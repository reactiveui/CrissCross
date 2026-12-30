// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>ColorDisplay</c>.</summary>
public sealed partial class ColorDisplayPropertyTests
{
    /// <summary>The second and hint states are kept, swapped by the call or the button, and the hint can be taken over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task States_SwapAndTakeTheHint()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(PickerContract.Colours, PickerContract.Colours, PickerContract.Colours, Drawn.Of).Sample(
                static (main, second, hint) =>
                {
                    ColorDisplay picker = new();
                    Initialise(picker, EventArgs.Empty);
                    var followed = PickerContract.FollowsState(picker, ColorDisplay.ColorStateProperty, ColorDisplay.ColorProperty, ColorDisplay.ColorChangedEvent, main);
                    var stored = DualPickerContract.SwapsAndTakesHint(picker, ColorDisplay.SecondColorStateProperty, ColorDisplay.HintColorStateProperty, second, hint);
                    var before = picker.ColorState;
                    var other = picker.SecondColorState;
                    picker.SwapColors();
                    var swapped = picker.ColorState.Equals(other) && picker.SecondColorState.Equals(before);
                    Press(picker, picker, new());
                    var back = picker.ColorState.Equals(before);
                    picker.SetMainColorFromHintColor();
                    return followed && stored && swapped && back && picker.ColorState.Equals(picker.HintColorState);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>Raises the initialisation; a subclass in this assembly cannot load the XAML.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnInitialized")]
    private static extern void Initialise(ColorDisplay picker, EventArgs e);

    /// <summary>Presses the swap button.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SwapButton_Click")]
    private static extern void Press(ColorDisplay picker, object sender, System.Windows.RoutedEventArgs e);
}
