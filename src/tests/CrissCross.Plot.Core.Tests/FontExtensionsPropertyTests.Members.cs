// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FontExtensions</c>.</summary>
public sealed class FontExtensionsPropertyTests
{
    /// <summary>Checks each weight, width and slant becomes the font value of the same number, and an unknown one is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToSKFontStyle_KeepsTheNumber()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-1, 12], static input =>
        {
            var width = (FontSpacing)input;
            var slant = (FontSlant)input;
            var widthRight = width != FontSpacing.None && Enum.IsDefined(width)
                ? (int)width.ToSKFontStyleWidth() == (int)width
                : Refuses<ArgumentOutOfRangeException>(() => _ = width.ToSKFontStyleWidth());
            var slantRight = Enum.IsDefined(slant)
                ? (int)slant.ToSKFontStyleSlant() == (int)slant
                : Refuses<ArgumentOutOfRangeException>(() => _ = slant.ToSKFontStyleSlant());
            var weightsRight = true;
            foreach (var weight in Enum.GetValues<FontWeight>())
            {
                weightsRight &= (int)weight.ToSKFontStyleWeight() == (int)weight;
            }

            return widthRight && slantRight && weightsRight;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
