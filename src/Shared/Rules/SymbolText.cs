// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Turns the number of a symbol into the text that shows it.</summary>
internal static class SymbolText
{
    /// <summary>The first code point of the range UTF-16 keeps for surrogate pairs.</summary>
    private const int FirstSurrogate = 0xD800;

    /// <summary>The last code point of that range.</summary>
    private const int LastSurrogate = 0xDFFF;

    /// <summary>The last Unicode code point.</summary>
    private const int LastCodePoint = 0x10FFFF;

    /// <summary>Gets the text of a code point, which is a surrogate pair above U+FFFF.</summary>
    /// <param name="codePoint">The code point.</param>
    /// <returns>The text, or an empty string for zero and for numbers that are not characters.</returns>
    internal static string FromCodePoint(int codePoint) =>
        codePoint is <= 0 or > LastCodePoint or (>= FirstSurrogate and <= LastSurrogate)
            ? string.Empty
            : char.ConvertFromUtf32(codePoint);
}
