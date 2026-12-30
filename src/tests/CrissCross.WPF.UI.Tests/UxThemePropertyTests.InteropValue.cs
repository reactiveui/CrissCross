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

/// <summary>Checks <c>UxTheme</c>.</summary>
public sealed partial class UxThemePropertyTests
{
    /// <summary>Verifies the enumerations of <c>ShObjIdl_core.h</c> (taskbar) and <c>Uxtheme.h</c> (window themes).</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShellEnumerations_MatchTheWindowsHeaders()
    {
        await Declares<ShObjIdl.ProgressFlag>("TBPF_NOPROGRESS=0x0 TBPF_INDETERMINATE=0x1 TBPF_NORMAL=0x2 TBPF_ERROR=0x4 TBPF_PAUSED=0x8");
        await Declares<UxTheme.ThemeAttributeType>("WTA_NONCLIENT=0x1");
        await Declares<UxTheme.NonClientAttributes>("VALIDBITS=0xF");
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
