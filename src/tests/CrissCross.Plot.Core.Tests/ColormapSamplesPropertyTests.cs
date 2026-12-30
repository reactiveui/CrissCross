// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CrissCross.Plot.Colormaps;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ColormapSamples</c>.</summary>
public sealed class ColormapSamplesPropertyTests
{
    /// <summary>The most channel values in one drawn table.</summary>
    private const int MaximumChannels = 60;

    /// <summary>The widest drawn row of digits.</summary>
    private const int MaximumRow = 20;

    /// <summary>The channels of one color.</summary>
    private const int ChannelsPerColor = 3;

    /// <summary>Checks any table of colors, written as digits in rows of any width, reads back as the same colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WrittenColors_ReadBackTheSame()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Byte.Array[0, MaximumChannels], Gen.Int[1, MaximumRow], Drawn.Of), static input =>
        {
            var (channels, row) = input;
            var digits = Convert.ToHexString(channels);
            StringBuilder text = new();
            for (var index = 0; index < digits.Length; index++)
            {
                _ = text.Append(index > 0 && index % row == 0 ? "\n" : string.Empty).Append(digits[index]);
            }

            var colors = ColormapSamples.Decode(Encoding.ASCII.GetBytes(text.ToString()));
            var ok = colors.Length == channels.Length / ChannelsPerColor;
            for (var index = 0; ok && index < colors.Length; index++)
            {
                var start = index * ChannelsPerColor;
                Color written = new(channels[start], channels[start + 1], channels[start + 1 + 1]);
                ok = colors[index].Equals(written);
            }

            return ok;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
