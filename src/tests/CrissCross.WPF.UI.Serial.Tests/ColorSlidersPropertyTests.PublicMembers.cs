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

/// <summary>Public member properties of <c>ColorSliders</c>.</summary>
public sealed partial class ColorSlidersPropertyTests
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
                    ColorSliders picker = new();
                    Initialise(picker, EventArgs.Empty);
                    return PickerContract.FollowsState(picker, ColorSliders.ColorStateProperty, ColorSliders.ColorProperty, ColorSliders.ColorChangedEvent, colour)
                        && picker.ColorState.Equals(PickerContract.StateOf(colour));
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
    private static extern void Initialise(ColorSliders picker, EventArgs e);
}
