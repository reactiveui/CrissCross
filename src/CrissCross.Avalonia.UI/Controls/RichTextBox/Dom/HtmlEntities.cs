// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Finds what a character reference stands for.</summary>
internal static partial class HtmlEntities
{
    /// <summary>The number of characters in the longest name, with its semicolon.</summary>
    internal const int LongestName = 32;

    /// <summary>The first number whose character a reference does not stand for, but which the standard reads as another one.</summary>
    private const int FirstReplaced = 0x80;

    /// <summary>The largest code point.</summary>
    private const int LargestCodePoint = 0x10FFFF;

    /// <summary>
    /// The characters that the numbers from 0x80 to 0x9F stand for, as Windows wrote them. A number with no such character stands
    /// for itself.
    /// </summary>
    private const string Replacements = "\u20AC\u0081\u201A\u0192\u201E\u2026\u2020\u2021\u02C6\u2030\u0160\u2039\u0152\u008D\u017D\u008F"
        + "\u0090\u2018\u2019\u201C\u201D\u2022\u2013\u2014\u02DC\u2122\u0161\u203A\u0153\u009D\u017E\u0178";

    /// <summary>Where each reference starts in the table.</summary>
    private static readonly int[] Starts = FindStarts();

    /// <summary>Gets what a named reference stands for.</summary>
    /// <param name="name">The name without the ampersand, with its semicolon when it has one.</param>
    /// <param name="value">Receives the text it stands for.</param>
    /// <returns><see langword="true"/> for a name the standard has.</returns>
    internal static bool TryGet(ReadOnlySpan<char> name, out ReadOnlySpan<char> value)
    {
        var table = Table;
        var low = 0;
        var high = Starts.Length - 1;
        while (low <= high)
        {
            var middle = (low + high) >>> 1;
            var entry = table[Starts[middle]..];
            var nameEnd = entry.IndexOf('\0');
            var order = entry[..nameEnd].SequenceCompareTo(name);
            if (order == 0)
            {
                value = entry[(nameEnd + 1)..];
                value = value[..value.IndexOf('\0')];
                return true;
            }

            if (order < 0)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        value = default;
        return false;
    }

    /// <summary>Gets the text of a named reference.</summary>
    /// <param name="name">The name without the ampersand, with its semicolon when it has one.</param>
    /// <returns>The text, or <see langword="null"/> for a name the standard does not have.</returns>
    internal static string? GetString(ReadOnlySpan<char> name) => TryGet(name, out var value) ? value.ToString() : null;

    /// <summary>Gets the code point that a numeric reference stands for.</summary>
    /// <param name="number">The number. A number too large to hold is given as anything above the largest code point.</param>
    /// <returns>The code point, which is the replacement character for a number that is not a character.</returns>
    internal static int ResolveNumber(long number)
    {
        if (number is 0 or > LargestCodePoint || (number <= char.MaxValue && char.IsSurrogate((char)number)))
        {
            return '\uFFFD';
        }

        var replaced = number - FirstReplaced;
        return replaced >= 0 && replaced < Replacements.Length ? Replacements[(int)replaced] : (int)number;
    }

    /// <summary>Finds where each reference starts.</summary>
    /// <returns>The positions.</returns>
    private static int[] FindStarts()
    {
        var table = Table;
        var starts = new List<int>();
        var at = 0;
        while (at < table.Length)
        {
            starts.Add(at);
            at += table[at..].IndexOf('\0') + 1;
            at += table[at..].IndexOf('\0') + 1;
        }

        return [.. starts];
    }
}
