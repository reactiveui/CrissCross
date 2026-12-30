// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// The rules of HTML that treat only ASCII letters as letters with two cases. Any other letter, such as an accented one, is compared
/// and kept as it is written.
/// </summary>
internal static class HtmlAscii
{
    /// <summary>The characters that HTML treats as white space.</summary>
    internal static readonly SearchValues<char> Spaces = SearchValues.Create(" \t\n\f\r");

    /// <summary>The last ASCII character.</summary>
    private const char LastAscii = '\u007F';

    /// <summary>Takes the white space off the start of some text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text from its first character that is not white space.</returns>
    internal static ReadOnlySpan<char> TrimStart(ReadOnlySpan<char> text)
    {
        var first = text.IndexOfAnyExcept(Spaces);
        return first < 0 ? [] : text[first..];
    }

    /// <summary>Determines whether two names are the same.</summary>
    /// <param name="name">The name of an element or attribute.</param>
    /// <param name="text">The name that is looked for.</param>
    /// <param name="ignoreCase">Whether ASCII letters match in either case.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    internal static bool NameEquals(ReadOnlySpan<char> name, ReadOnlySpan<char> text, bool ignoreCase) =>
        ignoreCase && Ascii.IsValid(text) ? Ascii.EqualsIgnoreCase(name, text) : name.SequenceEqual(text);

    /// <summary>Changes the ASCII capitals of some characters to small letters.</summary>
    /// <param name="characters">The characters.</param>
    internal static void ToLower(Span<char> characters)
    {
        // The framework changes many characters at once and stops at one that is not ASCII, so it goes on after each run of those.
        while (Ascii.ToLowerInPlace(characters, out var changed) != OperationStatus.Done)
        {
            characters = characters[changed..];
            var ascii = characters.IndexOfAnyInRange('\0', LastAscii);
            characters = ascii < 0 ? [] : characters[ascii..];
        }
    }
}
