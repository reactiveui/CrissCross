// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using static CrissCross.Reactive.WPF.UI.Tests.NumberPadPropertyTests;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using static CrissCross.WPF.UI.Tests.NumberPadPropertyTests;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>NumberPad</c> and the data of its change events.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>The largest number of digits typed.</summary>
    private const int Digits = 4;

    /// <summary>The number base of the keys.</summary>
    private const int Base = 10;

    /// <summary>Verifies digit keys build a number, the point starts decimals and minus flips the sign.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Keys_BuildTheNumber()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 9], Gen.Int[0, 9].Array[0, Digits - 1], Gen.Int[0, 9], Drawn.Of).Sample(
                static (first, rest, tenth) =>
                {
                    using var pad = new NumberPad(new KeypadOwner());
                    Press(pad, first);
                    var expected = (double)first;
                    foreach (var digit in rest)
                    {
                        Press(pad, digit);
                        expected = (expected * Base) + digit;
                    }

                    var typed = Is(pad, expected);
                    Press(pad, ".");
                    Press(pad, tenth);
                    var fraction = expected + ((double)tenth / Base);
                    var decimals = Is(pad, fraction);
                    Press(pad, "-");
                    var negative = Is(pad, -fraction);
                    Press(pad, "-");
                    return typed && decimals && negative && Is(pad, fraction);
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a number outside the owner's limits cannot be accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Keys_OutsideTheLimits_BlockAccepting()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 9], Gen.Int[1, 9], Drawn.Of).Sample(
                static (digit, limit) =>
                {
                    using var pad = new NumberPad(new KeypadOwner { Maximum = limit });
                    Press(pad, digit);
                    return pad.Accept.IsEnabled == (digit <= limit);
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the settings are kept and disposing twice is harmless.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_AreKept()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var pad = new NumberPad(new KeypadOwner());
            var brush = new SolidColorBrush(Colors.Red);
            pad.MaskColor = brush;
            pad.HideMask = true;
            pad.UseCrissCrossThemeManager = false;
            var kept = ReferenceEquals(pad.GetValue(NumberPad.MaskColorProperty), brush)
                && ReferenceEquals(pad.Mask.Background, brush)
                && (bool)pad.GetValue(NumberPad.HideMaskProperty)
                && pad.GetValue(NumberPad.UseCrissCrossThemeManagerProperty) is false;
            pad.Dispose();
            pad.Dispose();
            try
            {
                _ = new NumberPad(null!);
                return false;
            }
            catch (ArgumentNullException)
            {
                return kept;
            }
        }
    }

    /// <summary>A keypad is never scaled by something that is not a number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleOf_WithoutANumber_IsOne()
    {
        const double Scale = 2D;

        await Assert.That(NumberPad.ScaleOf(double.NaN)).IsEqualTo(1D);
        await Assert.That(NumberPad.ScaleOf(Scale)).IsEqualTo(Scale);
    }

    /// <summary>Presses a digit key.</summary>
    /// <param name="pad">The keypad.</param>
    /// <param name="digit">The digit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Press(NumberPad pad, int digit) => Press(pad, digit.ToString(CultureInfo.InvariantCulture));

    /// <summary>Clicks a key of the keypad.</summary>
    /// <param name="pad">The keypad.</param>
    /// <param name="key">The tag of the key.</param>
    /// <exception cref="ArgumentOutOfRangeException">The keypad has no such key.</exception>
    private static void Press(NumberPad pad, string key)
    {
        Queue<DependencyObject> pending = new();
        pending.Enqueue(pad);
        while (pending.Count > 0)
        {
            var element = pending.Dequeue();
            if (element is Button button && Equals(button.Tag, key))
            {
                button.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                return;
            }

            foreach (var child in LogicalTreeHelper.GetChildren(element))
            {
                if (child is DependencyObject next)
                {
                    pending.Enqueue(next);
                }
            }
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }
}
