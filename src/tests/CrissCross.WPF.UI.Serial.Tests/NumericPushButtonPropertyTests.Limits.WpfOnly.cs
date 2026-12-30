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

/// <summary>Checks what the limits and places do to a button with no keypad open.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>The most decimal places tried.</summary>
    private const int MostPlaces = 3;

    /// <summary>The most places a double can be rounded to.</summary>
    private const int RoundedPlaces = 15;

    /// <summary>The parts a whole is split into to make values with places.</summary>
    private const double Parts = 1000D;

    /// <summary>Verifies a new limit moves the value inside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewLimits_MoveTheValueInside_WithNoKeypad()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Range], Gen.Int[0, Range], Gen.Bool, Drawn.Of).Sample(
                static (value, limit, upper) =>
                {
                    using var button = new NumericPushButton { Value = value };
                    if (upper)
                    {
                        button.Maximum = limit;
                    }
                    else
                    {
                        button.Minimum = limit;
                    }

                    return DoubleComparison.AreClose(button.Value, upper ? Math.Min(value, limit) : Math.Max(value, limit));
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies more places than rounding allows, or fewer than none, still draw the button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlacesOutsideWhatRoundingTakes_StillDrawTheButton()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, Range], Gen.OneOf(Gen.Int, Gen.Int[-1, RoundedPlaces + 1]), Drawn.Of).Sample(
                static (thousandths, places) =>
                {
                    var value = thousandths / Parts;
                    using var button = new NumericPushButton { Value = value, Units = "mm" };
                    button.DecimalPlaces = places;
                    return places == 0 || Equals(button.Content, $"{Math.Round(value, Math.Clamp(places, 0, RoundedPlaces))} mm");
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies new decimal places redraw the button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewPlaces_RedrawTheButton_WithNoKeypad()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, Range], Gen.Int[1, MostPlaces], Drawn.Of).Sample(
                static (thousandths, places) =>
                {
                    var value = thousandths / Parts;
                    using var button = new NumericPushButton { Value = value, Units = "mm" };
                    button.DecimalPlaces = places;
                    return Equals(button.Content, $"{Math.Round(value, places)} mm");
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>A keypad that is open follows a new lower limit that moves the value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_MoveTheValueWhileTheKeypadIsOpen()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const double Low = 10D;
            const double High = 20D;
            using var button = new NumericPushButton { Minimum = -High, Value = -High };
            button.BeginInit();
            button.EndInit();
            TaskCompletionSource opened = new(TaskCreationOptions.RunContinuationsAsynchronously);
            using var watch = button.ShowKeypad.Subscribe(_ => opened.TrySetResult());
            ((ICommand)button.ShowKeypad).Execute(null);
            if (!await UiWait.Within(opened.Task))
            {
                return false;
            }

            button.Minimum = -Low;
            var raised = button.Value;
            button.Value = High + Low;
            button.Maximum = High;
            return raised >= -Low && button.Value <= High;
        }
    }
}
