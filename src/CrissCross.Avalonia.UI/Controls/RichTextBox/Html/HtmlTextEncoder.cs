// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Net;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Writes text and bytes into HTML that is being built, without making a string of the encoded form.</summary>
internal static class HtmlTextEncoder
{
    /// <summary>The number of bytes encoded at a time, which is a whole number of groups so that only the last piece is padded.</summary>
    private const int BytesInPiece = 768;

    /// <summary>The number of base64 characters that a piece makes.</summary>
    private const int CharactersInPiece = 1024;

    /// <summary>The last character below the ones that are written as a number.</summary>
    private const char LastPlain = '\u009F';

    /// <summary>The ASCII characters that are written as an entity.</summary>
    private const string EntityCharacters = "<>\"'&";

    /// <summary>The characters, for finding the next one.</summary>
    private static readonly SearchValues<char> Entities = SearchValues.Create(EntityCharacters);

    /// <summary>The entity of each of the characters.</summary>
    private static readonly string[] EntityNames = ["&lt;", "&gt;", "&quot;", "&#39;", "&amp;"];

    /// <summary>Appends text as <see cref="WebUtility.HtmlEncode(string)"/> writes it.</summary>
    /// <param name="output">The HTML.</param>
    /// <param name="text">The text.</param>
    internal static void Append(StringBuilder output, string text)
    {
        if (text.AsSpan().ContainsAnyExceptInRange('\0', LastPlain))
        {
            _ = output.Append(WebUtility.HtmlEncode(text));
            return;
        }

        AppendPlain(output, text);
    }

    /// <summary>Appends the text of a buffer as <see cref="WebUtility.HtmlEncode(string)"/> writes it.</summary>
    /// <param name="output">The HTML.</param>
    /// <param name="text">The buffer, which is not changed.</param>
    internal static void Append(StringBuilder output, StringBuilder text)
    {
        if (HasNumbered(text))
        {
            // A character written as a number can be a pair of units that two pieces share, so all of the text is encoded together.
            _ = output.Append(WebUtility.HtmlEncode(text.ToString()));
            return;
        }

        foreach (var piece in text.GetChunks())
        {
            AppendPlain(output, piece.Span);
        }
    }

    /// <summary>Appends bytes as base64.</summary>
    /// <param name="output">The HTML.</param>
    /// <param name="data">The bytes.</param>
    internal static void AppendBase64(StringBuilder output, ReadOnlySpan<byte> data)
    {
        Span<char> characters = stackalloc char[CharactersInPiece];
        while (!data.IsEmpty)
        {
            var piece = data[..Math.Min(BytesInPiece, data.Length)];
            _ = Convert.TryToBase64Chars(piece, characters, out var written);
            _ = output.Append(characters[..written]);
            data = data[piece.Length..];
        }
    }

    /// <summary>Determines whether a buffer has a character that is written as a number.</summary>
    /// <param name="text">The buffer.</param>
    /// <returns><see langword="true"/> when it has one.</returns>
    private static bool HasNumbered(StringBuilder text)
    {
        foreach (var piece in text.GetChunks())
        {
            if (piece.Span.ContainsAnyExceptInRange('\0', LastPlain))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Appends text that has no character to write as a number.</summary>
    /// <param name="output">The HTML.</param>
    /// <param name="text">The text.</param>
    private static void AppendPlain(StringBuilder output, ReadOnlySpan<char> text)
    {
        var index = text.IndexOfAny(Entities);
        while (index >= 0)
        {
            _ = output.Append(text[..index]).Append(EntityNames[EntityCharacters.IndexOf(text[index])]);
            text = text[(index + 1)..];
            index = text.IndexOfAny(Entities);
        }

        _ = output.Append(text);
    }
}
