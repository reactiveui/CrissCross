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

/// <summary>Checks the members of <c>ValidateNumberFormatter</c>.</summary>
#if CRISSCROSS_WINUI
public sealed partial class ValidateNumberFormatterPropertyTests
#else
public sealed class ValidateNumberFormatterPropertyTests
#endif
{
    /// <summary>Verifies numbers are written in the current culture and read back unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Format_RoundTripsThroughParse()
    {
        Gen.Select(Gen.Int, Gen.UInt, Gen.Double[-1e9, 1e9], Drawn.Of).Sample(static (whole, positive, number) =>
        {
            var formatter = new ValidateNumberFormatter();
            var text = formatter.FormatDouble(number);
            return text == number.ToString("G", CultureInfo.CurrentCulture)
                && formatter.ParseDouble(text) is { } parsed && DoubleComparison.AreClose(parsed, number)
                && formatter.ParseInt(formatter.FormatInt(whole)) == whole
                && formatter.ParseUInt(formatter.FormatUInt(positive)) == positive;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a missing number is written as nothing and text that is not a number is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Parse_RefusesWhatIsNotANumber()
    {
        var formatter = new ValidateNumberFormatter();
        Gen.String[Gen.Char['a', 'f'], 0, 6].Sample(text =>
            formatter.ParseDouble(text) is null && formatter.ParseInt(text) is null && formatter.ParseUInt(text) is null);
        await Assert.That(formatter.FormatDouble(null) + formatter.FormatInt(null) + formatter.FormatUInt(null)).IsEmpty();
        await Assert.That(formatter.ParseDouble(null)).IsNull();
    }
}
