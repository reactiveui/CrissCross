// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how the color of a chart line is read from text.</summary>
public sealed partial class ColorNamesTests
{
    /// <summary>Checks names and hex codes give their color, and other text gives gray.</summary>
    /// <param name="text">The text.</param>
    /// <param name="isColor">Whether the text is a color.</param>
    /// <param name="expected">The color.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Red", true, "#FF0000")]
    [Arguments("red", true, "#FF0000")]
    [Arguments("#102030", true, "#102030")]
    [Arguments("#10203040", true, "#10203040")]
    [Arguments("#aAbBcC", true, "#AABBCC")]
    [Arguments("Transparent", true, "#FFFFFF00")]
    [Arguments("", false, Gray)]
    [Arguments(" ", false, Gray)]
    [Arguments("#", false, Gray)]
    [Arguments("#FFF", false, Gray)]
    [Arguments("#ZZZZZZ", false, Gray)]
    [Arguments("#1020304", false, Gray)]
    [Arguments("No color", false, Gray)]
    public async Task Text_GivesItsColorOrGray(string text, bool isColor, string expected)
    {
        await Assert.That(ColorNames.IsColor(text)).IsEqualTo(isColor);
        await Assert.That(ColorNames.Resolve(text)).IsEqualTo(Color.FromHex(expected));
    }

    /// <summary>Checks a missing color gives gray.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingText_GivesGray() =>
        await Assert.That(ColorNames.Resolve(null)).IsEqualTo(Color.FromHex(Gray));
}
