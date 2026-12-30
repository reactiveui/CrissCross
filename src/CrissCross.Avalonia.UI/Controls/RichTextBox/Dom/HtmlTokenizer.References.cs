// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reading character references.</summary>
internal ref partial struct HtmlTokenizer
{
    /// <summary>The number a numeric reference stops growing at, which is above every code point.</summary>
    private const long NumberLimit = 0x200000;

    /// <summary>The base of decimal numbers.</summary>
    private const int DecimalBase = 10;

    /// <summary>The base of hexadecimal numbers.</summary>
    private const int HexadecimalBase = 16;

    /// <summary>The most UTF-16 units one code point takes.</summary>
    private const int LongestSequence = 2;

    /// <summary>Reads a character reference and appends what it stands for, or the ampersand when there is none.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position of the ampersand.</param>
    /// <param name="inAttribute">Whether it is in the value of an attribute.</param>
    /// <param name="output">Where to append.</param>
    /// <returns>The position after what was read.</returns>
    private static int ReadReference(ReadOnlySpan<char> source, int start, bool inAttribute, HtmlBuffer output)
    {
        var at = start + 1;
        if (at < source.Length && source[at] == '#')
        {
            return ReadNumericReference(source, start, output);
        }

        while (at < source.Length && at - start <= HtmlEntities.LongestName && char.IsAsciiLetterOrDigit(source[at]))
        {
            at++;
        }

        if (at < source.Length && source[at] == ';' && HtmlEntities.TryGet(source[(start + 1)..(at + 1)], out var value))
        {
            output.Append(value);
            return at + 1;
        }

        return ReadOldReference(source, start, at, inAttribute, output);
    }

    /// <summary>Reads one of the old names that stand without a semicolon, even when letters follow them.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position of the ampersand.</param>
    /// <param name="end">The position after the letters and digits that follow it.</param>
    /// <param name="inAttribute">Whether it is in the value of an attribute.</param>
    /// <param name="output">Where to append.</param>
    /// <returns>The position after what was read.</returns>
    private static int ReadOldReference(ReadOnlySpan<char> source, int start, int end, bool inAttribute, HtmlBuffer output)
    {
        for (var length = end; length > start + 1; length--)
        {
            if (!HtmlEntities.TryGet(source[(start + 1)..length], out var value))
            {
                continue;
            }

            // In an attribute, that would change addresses that hold an ampersand.
            if (inAttribute && length < source.Length && ContinuesAddress(source[length]))
            {
                break;
            }

            output.Append(value);
            return length;
        }

        output.Append('&');
        return start + 1;
    }

    /// <summary>Determines whether a character after a name means that the ampersand is part of an address.</summary>
    /// <param name="value">The character.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool ContinuesAddress(char value) => value == '=' || char.IsAsciiLetterOrDigit(value);

    /// <summary>Reads a numeric character reference.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position of the ampersand.</param>
    /// <param name="output">Where to append.</param>
    /// <returns>The position after what was read.</returns>
    private static int ReadNumericReference(ReadOnlySpan<char> source, int start, HtmlBuffer output)
    {
        var at = start + "&#".Length;
        var isHex = at < source.Length && source[at] is 'x' or 'X';
        at += isHex ? 1 : 0;
        var first = at;
        var number = isHex ? ReadHexadecimal(source, ref at) : ReadDecimal(source, ref at);
        if (at == first)
        {
            output.Append('&');
            return start + 1;
        }

        AppendCodePoint(HtmlEntities.ResolveNumber(number), output);
        return at < source.Length && source[at] == ';' ? at + 1 : at;
    }

    /// <summary>Reads decimal digits.</summary>
    /// <param name="source">The source.</param>
    /// <param name="at">The position, which is moved past the digits.</param>
    /// <returns>The number, which stops growing above every code point.</returns>
    private static long ReadDecimal(ReadOnlySpan<char> source, ref int at)
    {
        long number = 0;
        while (at < source.Length && char.IsAsciiDigit(source[at]))
        {
            number = Math.Min(NumberLimit, (number * DecimalBase) + (source[at] - '0'));
            at++;
        }

        return number;
    }

    /// <summary>Reads hexadecimal digits.</summary>
    /// <param name="source">The source.</param>
    /// <param name="at">The position, which is moved past the digits.</param>
    /// <returns>The number, which stops growing above every code point.</returns>
    private static long ReadHexadecimal(ReadOnlySpan<char> source, ref int at)
    {
        long number = 0;
        while (at < source.Length && char.IsAsciiHexDigit(source[at]))
        {
            number = Math.Min(NumberLimit, (number * HexadecimalBase) + HexadecimalValue(source[at]));
            at++;
        }

        return number;
    }

    /// <summary>Gets the value of a hexadecimal digit.</summary>
    /// <param name="digit">The digit.</param>
    /// <returns>The value.</returns>
    private static int HexadecimalValue(char digit) => char.IsAsciiDigit(digit) ? digit - '0' : (digit | ' ') - 'a' + DecimalBase;

    /// <summary>Appends a code point.</summary>
    /// <param name="codePoint">The code point.</param>
    /// <param name="output">Where to append.</param>
    private static void AppendCodePoint(int codePoint, HtmlBuffer output)
    {
        Span<char> units = stackalloc char[LongestSequence];
        var length = new Rune(codePoint).EncodeToUtf16(units);
        output.Append(units[..length]);
    }
}
