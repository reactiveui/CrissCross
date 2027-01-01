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

/// <summary>Public member properties of <c>SquarePicker</c>.</summary>
public sealed partial class SquarePickerPropertyTests
{
    /// <summary>A new state reaches the property, the edited colour, the selection and the listeners.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorState_IsFollowedByEveryView()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            PickerContract.Colours.Sample(
                static colour =>
                {
                    SquarePicker picker = new();
                    Initialise(picker, EventArgs.Empty);
                    return PickerContract.FollowsState(picker, SquarePicker.ColorStateProperty, SquarePicker.ColorProperty, SquarePicker.ColorChangedEvent, colour)
                        && picker.ColorState.Equals(PickerContract.StateOf(colour));
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>The edited colour is made by the first initialisation and kept by every later one, and it still follows a new state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_MakesTheEditedColourOnceHoweverOftenItIsRaised()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int MostRaises = 4;
            const int Runs = 20;
            Gen.Select(Gen.Int[1, MostRaises], PickerContract.Colours, Drawn.Of).Sample(
                static (raises, colour) =>
                {
                    SquarePicker picker = new();
                    Initialise(picker, EventArgs.Empty);
                    var made = ((IColorPickerHost)picker).Color;
                    for (var i = 1; i < raises; i++)
                    {
                        Initialise(picker, EventArgs.Empty);
                    }

                    return made is not null
                        && ReferenceEquals(((IColorPickerHost)picker).Color, made)
                        && PickerContract.FollowsState(picker, SquarePicker.ColorStateProperty, SquarePicker.ColorProperty, SquarePicker.ColorChangedEvent, colour);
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
    private static extern void Initialise(SquarePicker picker, EventArgs e);
}
