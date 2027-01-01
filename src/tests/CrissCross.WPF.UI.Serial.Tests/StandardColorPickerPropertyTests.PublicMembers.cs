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

/// <summary>Public member properties of <c>StandardColorPicker</c>.</summary>
public sealed partial class StandardColorPickerPropertyTests
{
    /// <summary>The second and hint states reach their edited colours, swap, and the hint can be taken over.</summary>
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
                    StandardColorPicker picker = new();
                    Initialise(picker, EventArgs.Empty);
                    var followed = PickerContract.FollowsState(picker, StandardColorPicker.ColorStateProperty, StandardColorPicker.ColorProperty, StandardColorPicker.ColorChangedEvent, main);
                    var stored = DualPickerContract.SwapsAndTakesHint(picker, StandardColorPicker.SecondColorStateProperty, StandardColorPicker.HintColorStateProperty, second, hint);
                    return followed
                        && stored
                        && picker.ColorState.Equals(picker.HintColorState)
                        && PickerColorCopy.ToColor(picker.HintNotifyableColor) == hint
                        && PickerColorCopy.ToColor(picker.SecondColor) == main
                        && picker.SecondColorState.Equals(PickerContract.StateOf(main));
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>The edited colours are made by the first initialisation and kept by every later one, and the main one still follows a new state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_MakesTheEditedColoursOnceHoweverOftenItIsRaised()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int MostRaises = 4;
            const int Runs = 20;
            Gen.Select(Gen.Int[1, MostRaises], PickerContract.Colours, Drawn.Of).Sample(
                static (raises, colour) =>
                {
                    StandardColorPicker picker = new();
                    Initialise(picker, EventArgs.Empty);
                    var made = ((IColorPickerHost)picker).Color;
                    var second = picker.SecondColor;
                    var hint = picker.HintNotifyableColor;
                    for (var i = 1; i < raises; i++)
                    {
                        Initialise(picker, EventArgs.Empty);
                    }

                    return made is not null
                        && second is not null
                        && hint is not null
                        && ReferenceEquals(((IColorPickerHost)picker).Color, made)
                        && ReferenceEquals(picker.SecondColor, second)
                        && ReferenceEquals(picker.HintNotifyableColor, hint)
                        && PickerContract.FollowsState(picker, StandardColorPicker.ColorStateProperty, StandardColorPicker.ColorProperty, StandardColorPicker.ColorChangedEvent, colour);
                },
                threads: 1,
                iter: Runs);
            return true;
        }
    }

    /// <summary>Raises the initialisation; a subclass in this assembly cannot load the XAML.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnInitialized")]
    private static extern void Initialise(StandardColorPicker picker, EventArgs e);
}
