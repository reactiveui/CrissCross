// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>RatingControl</c> answers the pointer.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>A press commits the rating under the pointer, and a move with the button up never does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pointer_CommitsOnlyOnAPress()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const double Percentage = 100D;
            const double Tolerance = 0.001D;
            Gen.Select(Gen.Double[0, Percentage], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (offset, pressed, half) =>
                {
                    var button = pressed ? MouseButtonState.Pressed : MouseButtonState.Released;
                    var control = new RatingControl { HalfStarEnabled = half };
                    RatingControl.Hover(control, button, offset);
                    var untouched = control.Value == 0;
                    RatingControl.Press(control, button, offset);
                    const double UnitsPerStar = 2;
                    var picked = pressed ? RatingControl.RatingUnits(offset, control.MaxRating, half) / UnitsPerStar : 0;
                    return untouched && Math.Abs(control.Value - picked) < Tolerance;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>A derived control may pass the input handlers no event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InputHandlers_AcceptNoEvent()
    {
        var control = new QuietRatingControl();
        control.SendNothing();
        await Assert.That(control.Value == 0).IsTrue();
    }

    /// <summary>A control that calls its handlers with nothing.</summary>
    private sealed class QuietRatingControl : RatingControl
    {
        /// <summary>Calls each input handler with no event.</summary>
        internal void SendNothing()
        {
            OnMouseMove(null!);
            OnMouseDown(null!);
            OnKeyUp(null!);
        }
    }
}
