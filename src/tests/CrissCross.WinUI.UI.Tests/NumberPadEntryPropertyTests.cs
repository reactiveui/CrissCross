// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
using Windows.Foundation;
using Windows.Graphics;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Hardware;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Hardware;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>NumberPadEntry</c>.</summary>
public sealed class NumberPadEntryPropertyTests
{
    /// <summary>Changing the sign twice gives the number back, and one separator is all a number takes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Typing_KeepsTheTextANumber() =>
        await Assert.That(static () => Gen.Int[-1, 9].Array[0, 10].Sample(static keys =>
        {
            var text = string.Empty;
            foreach (var key in keys)
            {
                text = key < 0 ? NumberPadEntry.AppendSeparator(text, ".") : NumberPadEntry.AppendDigit(text, key.ToString(CultureInfo.InvariantCulture));
            }

            var negated = NumberPadEntry.ToggleSign(text);
            var value = NumberPadEntry.Parse(text, CultureInfo.InvariantCulture);
            return text.AsSpan().Count('.') <= 1
                && (text.Length == 0 || (value is { } number
                    && NumberPadEntry.Parse(negated, CultureInfo.InvariantCulture) is { } other && DoubleComparison.AreClose(other, -number)
                    && NumberPadEntry.ToggleSign(negated).AsSpan().SequenceEqual(text)));
        })).ThrowsNothing();

    /// <summary>The initial value is the number of the range nearest to zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetInitialValue_IsNearestToZero() =>
        await Assert.That(static () => Gen.Select(Gen.Int[-50, 50], Gen.Int[0, 50], Drawn.Of).Sample(static (minimum, width) =>
        {
            var expected = (double)Math.Clamp(0, minimum, minimum + width);
            var initial = NumberPadEntry.GetInitialValue(minimum, minimum + width);
            return DoubleComparison.AreClose(initial, expected) && NumberPadEntry.IsInRange(initial, minimum, minimum + width);
        })).ThrowsNothing();
}
