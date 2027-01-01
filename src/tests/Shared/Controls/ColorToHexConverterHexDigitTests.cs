// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !CRISSCROSS_AVALONIA
#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Converters;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Converters;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Tests for the digit filter of <see cref="ColorToHexConverter"/>.</summary>
public sealed class ColorToHexConverterHexDigitTests
{
    /// <summary>Only the digits are kept, in upper case.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The digits.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "")]
    [Arguments("#12ab", "12AB")]
    [Arguments("12zz9F", "129F")]
    [Arguments("ff", "FF")]
    public async Task KeepHexDigits_DropsTheRest(string text, string expected) =>
        await Assert.That(ColorToHexConverter.KeepHexDigits(text)).IsEqualTo(expected);

    /// <summary>Text that already holds only upper case digits is not copied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeepHexDigits_ReturnsTheSameText()
    {
        const string text = "0A9F";

        await Assert.That(ReferenceEquals(ColorToHexConverter.KeepHexDigits(text), text)).IsTrue();
    }
}
#endif
