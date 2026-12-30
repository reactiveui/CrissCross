// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>The main colour follows its state, and the hint colour can be swapped in or taken over.</summary>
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
                    Initialised picker = new();
                    picker.Initialise();
                    var followed = PickerContract.FollowsState(picker, DualPickerControlBase.ColorStateProperty, DualPickerControlBase.ColorProperty, DualPickerControlBase.ColorChangedEvent, main);
                    ColorPickers.EnsureSecondaryColors(picker);
                    picker.SecondColorState = PickerContract.StateOf(second);
                    picker.HintColorState = PickerContract.StateOf(hint);
                    picker.SwapColors();
                    var swapped = picker.SelectedColor == second && picker.SecondaryColor == main;
                    picker.SetMainColorFromHintColor();
                    return followed && swapped && picker.SelectedColor == hint;
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>A picker whose initialisation the test can raise.</summary>
    private sealed class Initialised : DualPickerControlBase
    {
        /// <summary>Raises the initialisation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialise() => OnInitialized(EventArgs.Empty);
    }
}
