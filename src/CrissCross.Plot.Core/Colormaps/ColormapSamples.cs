// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Colormaps;

/// <summary>Reads the colors of a lookup-table colormap from their text form.</summary>
internal static class ColormapSamples
{
    /// <summary>The hexadecimal digits of one color: two each for red, green and blue.</summary>
    private const int DigitsPerColor = 6;

    /// <summary>The bits one hexadecimal digit holds.</summary>
    private const int BitsPerDigit = 4;

    /// <summary>The bits one color channel holds.</summary>
    private const int BitsPerChannel = 8;

    /// <summary>The bits red sits above blue in a read color.</summary>
    private const int RedShift = BitsPerChannel + BitsPerChannel;

    /// <summary>The value of the digit <c>A</c>.</summary>
    private const int FirstLetterValue = 10;

    /// <summary>The bit that differs between an upper-case ASCII letter and its lower-case form.</summary>
    private const int LowerCaseBit = 0x20;

    /// <summary>Reads colors written as hexadecimal digits, six for each color.</summary>
    /// <param name="samples">The digits in UTF-8. Spaces and line breaks between them are skipped.</param>
    /// <returns>The colors in the order they are written.</returns>
    internal static Color[] Decode(ReadOnlySpan<byte> samples)
    {
        var digits = 0;
        foreach (var sample in samples)
        {
            if (sample > ' ')
            {
                digits++;
            }
        }

        var colors = new Color[digits / DigitsPerColor];
        var next = 0;
        var read = 0;
        var value = 0;
        foreach (var sample in samples)
        {
            if (sample <= ' ')
            {
                continue;
            }

            value = (value << BitsPerDigit) | DigitValue(sample);
            read++;
            if (read < DigitsPerColor)
            {
                continue;
            }

            colors[next] = new((byte)(value >> RedShift), (byte)(value >> BitsPerChannel), (byte)value);
            next++;
            read = 0;
            value = 0;
        }

        return colors;
    }

    /// <summary>Gives the value of one hexadecimal digit, in either letter case.</summary>
    /// <param name="digit">The digit in ASCII.</param>
    /// <returns>The value, from 0 to 15.</returns>
    private static int DigitValue(byte digit) => digit <= '9' ? digit - '0' : (digit | LowerCaseBit) - 'a' + FirstLetterValue;
}
