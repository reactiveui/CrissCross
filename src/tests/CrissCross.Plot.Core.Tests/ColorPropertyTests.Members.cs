// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Color</c>.</summary>
public sealed partial class ColorPropertyTests
{
    /// <summary>Checks the named channels are those the color was made from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AlphaRedGreenBlue_AreTheChannels()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b, a) => new ChannelCase(r, g, b, a)), static input =>
        {
            var color = new Color(input.Red, input.Green, input.Blue, input.Alpha);
            return color.Red == input.Red && color.Green == input.Green && color.Blue == input.Blue && color.Alpha == input.Alpha
                && color.R == color.Red && color.A == color.Alpha && color.WithRed((byte)(input.Red ^ 1)).Red != color.Red;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>The channels of a color.</summary>
    /// <param name="Red">Red.</param>
    /// <param name="Green">Green.</param>
    /// <param name="Blue">Blue.</param>
    /// <param name="Alpha">Alpha.</param>
    private readonly record struct ChannelCase(byte Red, byte Green, byte Blue, byte Alpha);
}
