// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks numbers are written and read with the separators of the current culture.</summary>
public sealed class INumberFormatterPropertyTests
{
    /// <summary>The largest whole part tried.</summary>
    private const int LargestWhole = 1_000_000;

    /// <summary>The number of hundredths in one.</summary>
    private const int Hundred = 100;

    /// <summary>Verifies a number is written with a decimal point and read back from that text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US", "ja-JP", "")]
    public async Task Doubles_UseAPointWhereTheCultureDoes() => await Assert.That(RoundTripsWith(".")).IsTrue();

    /// <summary>Verifies a number is written with a decimal comma and read back from that text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("de-DE", "fr-FR", "tr-TR")]
    public async Task Doubles_UseACommaWhereTheCultureDoes() => await Assert.That(RoundTripsWith(",")).IsTrue();

    /// <summary>Verifies whole numbers are written as their digits and read back, and other text is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task WholeNumbers_AreWrittenAsDigits()
    {
        Gen.Select(Gen.Int, Gen.UInt, Drawn.Of).Sample(
            static (signed, unsigned) =>
            {
                ValidateNumberFormatter formatter = new();
                var first = signed.ToString(CultureInfo.InvariantCulture);
                var second = unsigned.ToString(CultureInfo.InvariantCulture);
                return formatter.FormatInt(signed) == first
                    && formatter.FormatUInt(unsigned) == second
                    && formatter.ParseInt(first) == signed
                    && formatter.ParseUInt(second) == unsigned
                    && formatter.FormatInt(null).Length == 0
                    && formatter.FormatUInt(null).Length == 0
                    && formatter.ParseInt($"{first}.5") is null
                    && formatter.ParseUInt($"-{second}1") is null;
            },
            threads: 1);
        await Task.CompletedTask;
    }

    /// <summary>Writes and reads numbers of up to two decimals with the culture of the test.</summary>
    /// <param name="separator">The decimal separator of that culture.</param>
    /// <returns>True, or the sample throws.</returns>
    private static bool RoundTripsWith(string separator)
    {
        Gen.Select(Gen.Int[0, LargestWhole], Gen.Int[1, Hundred - 1], Gen.Bool, Gen.Const(separator), Drawn.Of).Sample(
            static (whole, hundredths, negative, mark) =>
            {
                ValidateNumberFormatter formatter = new();
                var sign = negative ? "-" : string.Empty;
                var digits = hundredths.ToString("00", CultureInfo.InvariantCulture).TrimEnd('0');
                var text = $"{sign}{whole.ToString(CultureInfo.InvariantCulture)}{mark}{digits}";
                var value = (negative ? -1 : 1) * (double)((whole * (decimal)Hundred) + hundredths) / Hundred;
                return formatter.FormatDouble(value) == text
                    && formatter.ParseDouble(text) is { } read && DoubleComparison.AreClose(read, value)
                    && formatter.FormatDouble(null).Length == 0
                    && formatter.ParseDouble($"{text}x") is null
                    && formatter.ParseDouble(null) is null;
            },
            threads: 1);
        return true;
    }
}
