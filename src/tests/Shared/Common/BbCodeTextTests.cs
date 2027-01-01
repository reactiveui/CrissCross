// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="BbCodeText"/>.</summary>
public sealed class BbCodeTextTests
{
    /// <summary>Checks each list style.</summary>
    /// <param name="style">The style.</param>
    /// <param name="number">The item number.</param>
    /// <param name="expected">The marker.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1", 3, "3.")]
    [Arguments("a", 2, "b.")]
    [Arguments("A", 27, "A.")]
    [Arguments("i", 4, "iv.")]
    [Arguments("I", 1999, "MCMXCIX.")]
    [Arguments("I", 4000, "4000.")]
    [Arguments("i", 4000, "4000.")]
    [Arguments("1", 4000, "4000.")]
    [Arguments("circle", 1, "\u25CB")]
    [Arguments("square", 1, "\u25AA")]
    [Arguments("disc", 1, "\u2022")]
    [Arguments("", 1, "\u2022")]
    [Arguments("x", 1, "\u2022")]
    [Arguments("x", 4000, "\u2022")]
    [Arguments("circlx", 1, "\u2022")]
    [Arguments("squarx", 1, "\u2022")]
    [Arguments("xxxxxx", 1, "\u2022")]
    [Arguments("0", 1, "\u2022")]
    [Arguments("2", 1, "\u2022")]
    [Arguments("B", 1, "\u2022")]
    [Arguments("J", 1, "\u2022")]
    [Arguments("b", 1, "\u2022")]
    [Arguments("j", 1, "\u2022")]
    [Arguments("~", 1, "\u2022")]
    [Arguments("0", 4000, "\u2022")]
    [Arguments("xx", 1, "\u2022")]
    [Arguments("xxxxxxx", 1, "\u2022")]
    public async Task ListMarker_FollowsTheStyle(string style, int number, string expected) =>
        await Assert.That(BbCodeText.ListMarker(style, number)).IsEqualTo(expected);

    /// <summary>Checks no style gives a bullet.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListMarker_WithoutAStyleIsABullet() =>
        await Assert.That(BbCodeText.ListMarker(null!, 1)).IsEqualTo("\u2022");

    /// <summary>Checks the sizes a tag can ask for.</summary>
    /// <param name="value">The tag value.</param>
    /// <param name="expected">The size, or zero when the value is refused.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("18", 18D)]
    [Arguments(" SMALL ", 11D)]
    [Arguments("large", 22D)]
    [Arguments("x-large", 28D)]
    [Arguments("Small", 11D)]
    [Arguments("LARGE", 22D)]
    [Arguments("X-Large", 28D)]
    [Arguments("200%", 28D)]
    [Arguments("201", 0D)]
    [Arguments("0", 0D)]
    [Arguments("-1", 0D)]
    [Arguments("big", 0D)]
    [Arguments("x%", 0D)]
    [Arguments(" ", 0D)]
    [Arguments(null, 0D)]
    public async Task TryParseFontSize_ReadsTheSize(string? value, double expected)
    {
        var isSize = BbCodeText.TryParseFontSize(value, out var size);

        await Assert.That(isSize).IsEqualTo(expected > 0D);
        await Assert.That(isSize ? size : 0D).IsEqualTo(expected);
    }
}
