// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Interop;
#else
using CrissCross.WPF.UI.Interop;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Dwmapi</c>.</summary>
public sealed partial class DwmapiPropertyTests
{
    /// <summary>Verifies the enumerations of <c>dwmapi.h</c>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CompositionEnumerations_MatchTheWindowsHeaders()
    {
        await Declares<Dwmapi.CornerPreference>("DEFAULT=0x0 DONOTROUND=0x1 ROUND=0x2 ROUNDSMALL=0x3");
        await Declares<Dwmapi.SystemBackdrop>(
            "DWMSBT_AUTO=0x0 DWMSBT_NONE=0x1 DWMSBT_MAINWINDOW=0x2 DWMSBT_TRANSIENTWINDOW=0x3 DWMSBT_TABBEDWINDOW=0x4");
        await Declares<Dwmapi.WindowAttribute>(
            "DWMWA_USE_IMMERSIVE_DARK_MODE=0x14 DWMWA_WINDOW_CORNER_PREFERENCE=0x21 DWMWA_CAPTION_COLOR=0x23 "
            + "DWMWA_SYSTEMBACKDROP_TYPE=0x26");
    }

    /// <summary>Compares named values with the ones written in the Windows headers.</summary>
    /// <typeparam name="TEnum">The declared enumeration.</typeparam>
    /// <param name="header">Space separated <c>NAME=value</c> pairs, with values in decimal or <c>0x</c> hexadecimal.</param>
    /// <returns>A task representing the asynchronous assertions.</returns>
    private static async Task Declares<TEnum>(string header)
        where TEnum : struct, Enum
    {
        foreach (var pair in header.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=');
            var text = pair[(separator + 1)..];
            var declared = text.StartsWith("0x", StringComparison.Ordinal)
                ? long.Parse(text.AsSpan("0x".Length), NumberStyles.HexNumber, CultureInfo.InvariantCulture)
                : long.Parse(text, CultureInfo.InvariantCulture);
            var actual = Convert.ToInt64(Enum.Parse<TEnum>(pair[..separator]), CultureInfo.InvariantCulture);

            await Assert.That(actual).IsEqualTo(declared);
        }
    }
}
