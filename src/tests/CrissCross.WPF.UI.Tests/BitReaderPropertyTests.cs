// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
using CrissCross.WPF.UI.Controls.Decompression;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BitReader</c> against reading one bit at a time.</summary>
public sealed class BitReaderPropertyTests
{
    /// <summary>The longest generated data.</summary>
    private const int LongestData = 40;

    /// <summary>The narrowest code.</summary>
    private const int NarrowestCode = 1;

    /// <summary>The widest code.</summary>
    private const int WidestCode = 12;

    /// <summary>The bits in a byte.</summary>
    private const int ByteBits = 8;

    /// <summary>Verifies each code holds the next bits, and nothing is read once too few are left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadBits_GivesTheNextBits()
    {
        Gen.Select(Gen.Byte.Array[0, LongestData], Gen.Int[NarrowestCode, WidestCode].Array[0, LongestData], Drawn.Of).Sample(
            static (data, widths) =>
            {
                var reader = BitReader.Start;
                var consumed = 0;
                foreach (var width in widths)
                {
                    var code = BitReader.ReadBits(reader, data, width, out var next);
                    if (consumed + width > data.Length * ByteBits)
                    {
                        if (code != -1 || next != reader)
                        {
                            return false;
                        }

                        continue;
                    }

                    if (code != Bits(data, consumed, width))
                    {
                        return false;
                    }

                    reader = next;
                    consumed += width;
                }

                return true;
            });

        await Task.CompletedTask;
    }

    /// <summary>Reads bits one at a time, the first being the lowest.</summary>
    /// <param name="data">The data.</param>
    /// <param name="start">The first bit.</param>
    /// <param name="width">The number of bits.</param>
    /// <returns>The value of the bits.</returns>
    private static int Bits(byte[] data, int start, int width)
    {
        var value = 0;
        for (var i = 0; i < width; i++)
        {
            var bit = start + i;
            value |= ((data[bit / ByteBits] >> (bit % ByteBits)) & 1) << i;
        }

        return value;
    }
}
