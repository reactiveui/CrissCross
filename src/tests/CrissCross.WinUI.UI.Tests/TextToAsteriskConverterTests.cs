// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="TextToAsteriskConverter"/>.</summary>
public sealed class TextToAsteriskConverterTests
{
    /// <summary>The mask is as long as the text and does not show any of it.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected mask.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("secret", "******")]
    [Arguments(1234, "****")]
    [Arguments("", "")]
    [Arguments(null, "")]
    public async Task Convert_HidesTheText(object? value, string expected) =>
        await Assert.That(new TextToAsteriskConverter().Convert(value!, typeof(string), string.Empty, string.Empty)).IsEqualTo(expected);

    /// <summary>The converter only reads, so the way back leaves the source alone.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_OfOneWayConverters_SetsNothing()
    {
        var seen = (new TextToAsteriskConverter().ConvertBack("Sample", typeof(object), null!, string.Empty) == DependencyProperty.UnsetValue);

        await Assert.That(seen).IsTrue();
    }
}
