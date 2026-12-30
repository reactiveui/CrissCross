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

/// <summary>Checks <c>User32</c>.</summary>
public sealed partial class User32PropertyTests
{
    /// <summary>Verifies the window messages and hit test results of <c>WinUser.h</c>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Messages_MatchTheWindowsHeaders()
    {
        await Declares<User32.WindowMessage>(
            "WININICHANGE=0x1A WINDOWPOSCHANGED=0x47 NCHITTEST=0x84 NCACTIVATE=0x86 NCLBUTTONDOWN=0xA1 "
            + "NCLBUTTONUP=0xA2 NCMOUSELEAVE=0x2A2");
        await Declares<User32.HitTest>(
            "HTNOWHERE=0x0 HTCAPTION=0x2 HTSYSMENU=0x3 HTMINBUTTON=0x8 HTMAXBUTTON=0x9 HTCLOSE=0x14 HTHELP=0x15");
    }

    /// <summary>Verifies the window long index, window style and system metric of <c>WinUser.h</c>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowSettings_MatchTheWindowsHeaders()
    {
        await Declares<User32.WindowLongIndex>("GWL_STYLE=-16");
        await Declares<User32.WindowStyle>("SYSMENU=0x80000");
        await Declares<User32.SystemMetric>("CXPADDEDBORDER=0x5C");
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
