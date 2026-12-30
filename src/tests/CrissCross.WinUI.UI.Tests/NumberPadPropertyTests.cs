// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Windows.System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what the keys and buttons of a <see cref="NumberPad"/> enter.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>The digits of a keyboard row.</summary>
    private const int Digits = 10;

    /// <summary>The digits of one number, at most.</summary>
    private const int LongestNumber = 9;

    /// <summary>Both rows of digit keys enter their digit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetKeyText_GivesTheDigitOfEitherRow() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.Int[0, Digits - 1], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (digit, keypad) = input;
                var first = keypad ? VirtualKey.NumberPad0 : VirtualKey.Number0;
                return NumberPad.GetKeyText(first + digit) == digit.ToString(CultureInfo.InvariantCulture);
            })).IsGreaterThan(0);

    /// <summary>The keys for the sign and the decimal point enter them, and letters enter nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetKeyText_ReadsTheOtherKeys()
    {
        await Assert.That(NumberPad.GetKeyText(VirtualKey.Subtract)).IsEqualTo("-");
        await Assert.That(NumberPad.GetKeyText(VirtualKey.Decimal)).IsEqualTo(".");
        await Assert.That(NumberPad.GetKeyText(VirtualKey.A)).IsNull();
    }

    /// <summary>Typing the digits of a number enters that number, whatever was shown before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditEntry_TypingDigitsEntersTheNumber() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.Int[0, 999_999_999], Gen.Char['0', '9'].Array[0, LongestNumber], Drawn.Of),
            static input =>
            {
                var (number, shown) = input;
                var entry = new string(shown);
                var isNew = true;
                foreach (var digit in number.ToString(CultureInfo.InvariantCulture))
                {
                    entry = NumberPad.EditEntry(entry, isNew, digit.ToString(), ".");
                    isNew = false;
                }

                return entry == number.ToString(CultureInfo.InvariantCulture);
            })).IsGreaterThan(0);

    /// <summary>The sign button twice gives the entry back, the point is added once, and clear empties the entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditEntry_ButtonsChangeTheEntry() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Int[1, 999_999_999],
            static number =>
            {
                var entry = number.ToString(CultureInfo.InvariantCulture);
                var negative = NumberPad.EditEntry(entry, false, "-", ",");
                var point = NumberPad.EditEntry(entry, false, ".", ",");
                return negative == $"-{entry}"
                    && NumberPad.EditEntry(negative, false, "-", ",") == entry
                    && point == $"{entry},"
                    && NumberPad.EditEntry(point, false, ".", ",") == point
                    && NumberPad.EditEntry(entry, false, "clear", ",").Length == 0;
            })).IsGreaterThan(0);
}
