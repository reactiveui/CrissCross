// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Reads tokens from the source by the tokenization rules of the HTML standard. A line break written as a carriage return is read as
/// a line feed, as the standard has it.
/// </summary>
internal ref partial struct HtmlTokenizer
{
    /// <summary>The characters that end a run of text in which references are read.</summary>
    private static readonly SearchValues<char> DataStops = SearchValues.Create("<&\r\0");

    /// <summary>The source.</summary>
    private readonly ReadOnlySpan<char> _source;

    /// <summary>Text that could not be given as a slice of the source.</summary>
    private readonly HtmlBuffer _text;

    /// <summary>The position of the next character.</summary>
    private int _position;

    /// <summary>The name of the last start tag, whose end tag alone ends raw text.</summary>
    private HtmlName? _lastStartTag;

    /// <summary>Initializes a new instance of the <see cref="HtmlTokenizer"/> struct.</summary>
    /// <param name="source">The source.</param>
    /// <param name="skipsByteOrderMark">Whether a byte order mark at the start of the source is not part of its text.</param>
    internal HtmlTokenizer(ReadOnlySpan<char> source, bool skipsByteOrderMark = true)
    {
        _source = source;
        _text = new();
        _position = skipsByteOrderMark && source is ['\uFEFF', ..] ? 1 : 0;
    }

    /// <summary>Gets the text of the last <see cref="HtmlTokenKind.Characters"/> token. It is valid until the next token is read.</summary>
    internal ReadOnlySpan<char> Characters { get; private set; }

    /// <summary>Gets or sets how what follows is read.</summary>
    internal HtmlContentModel ContentModel { get; set; }

    /// <summary>Gets or sets a value indicating whether a CDATA section is read as text, as it is inside a drawing or formula.</summary>
    internal bool AllowCharacterData { get; set; }

    /// <summary>Reads the next token.</summary>
    /// <param name="token">Receives everything but the text of a run of characters.</param>
    internal void Read(HtmlToken token)
    {
        while (_position < _source.Length)
        {
            var isToken = ContentModel switch
            {
                HtmlContentModel.Data => ReadData(token),
                HtmlContentModel.RcData => ReadRcData(token),
                HtmlContentModel.RawText => ReadRawText(token),
                HtmlContentModel.Script => ReadScript(token),
                _ => ReadRest(token),
            };
            if (isToken)
            {
                return;
            }
        }

        token.Kind = HtmlTokenKind.EndOfFile;
    }

    /// <summary>Gives a run of text.</summary>
    /// <param name="token">The token.</param>
    /// <param name="characters">The text.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool Emit(HtmlToken token, ReadOnlySpan<char> characters)
    {
        token.Kind = HtmlTokenKind.Characters;
        Characters = characters;
        return true;
    }

    /// <summary>Reads in the data state.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when a token was read, and <see langword="false"/> when what was read makes none.</returns>
    private bool ReadData(HtmlToken token)
    {
        var rest = _source[_position..];
        switch (rest[0])
        {
            case '<':
                return ReadMarkup(token);
            case '\0':
            {
                _position++;
                return Emit(token, "\0");
            }

            case '&' or '\r':
                return ReadChangedData(token);
            default:
            {
                var length = rest.IndexOfAny(DataStops);
                if (length >= 0 && rest[length] is '&' or '\r')
                {
                    return ReadChangedData(token);
                }

                // Text that runs to a tag, a null character or the end is given as it is in the source, with no copy.
                length = length < 0 ? rest.Length : length;
                _position += length;
                return Emit(token, rest[..length]);
            }
        }
    }

    /// <summary>
    /// Reads a run of text that holds a reference or a carriage return, up to the next tag or null character. The whole run is given
    /// at once, so that the text between two tags is made in one piece.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool ReadChangedData(HtmlToken token)
    {
        _text.Clear();
        while (_position < _source.Length)
        {
            var rest = _source[_position..];
            var first = rest[0];
            if (first is '<' or '\0')
            {
                break;
            }

            if (first == '&')
            {
                _position = ReadReference(_source, _position, inAttribute: false, _text);
                continue;
            }

            if (first == '\r')
            {
                _position += rest.Length > 1 && rest[1] == '\n' ? "\r\n".Length : 1;
                _text.Append('\n');
                continue;
            }

            var length = rest.IndexOfAny(DataStops);
            length = length < 0 ? rest.Length : length;
            _text.Append(rest[..length]);
            _position += length;
        }

        return Emit(token, _text.Span);
    }

    /// <summary>Reads text in which only references and the end tag of the element are read.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when a token was read.</returns>
    private bool ReadRcData(HtmlToken token)
    {
        if (IsAppropriateEndTag(_position))
        {
            return ReadEndTagOfRawText(token);
        }

        _text.Clear();
        while (_position < _source.Length && !IsAppropriateEndTag(_position))
        {
            var rest = _source[_position..];
            if (rest[0] == '&')
            {
                _position = ReadReference(_source, _position, inAttribute: false, _text);
                continue;
            }

            var length = rest[1..].IndexOfAny('<', '&');
            length = length < 0 ? rest.Length : length + 1;
            AppendText(rest[..length], _text);
            _position += length;
        }

        return Emit(token, _text.Span);
    }

    /// <summary>Reads raw text.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when a token was read.</returns>
    private bool ReadRawText(HtmlToken token)
    {
        if (IsAppropriateEndTag(_position))
        {
            return ReadEndTagOfRawText(token);
        }

        var end = _position;
        while (end < _source.Length && !IsAppropriateEndTag(end))
        {
            var next = _source[(end + 1)..].IndexOf('<');
            end = next < 0 ? _source.Length : end + 1 + next;
        }

        return EmitRaw(token, end);
    }

    /// <summary>Reads the content of a script.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when a token was read.</returns>
    private bool ReadScript(HtmlToken token)
    {
        var end = FindScriptEnd(_source, _position, _lastStartTag is not null);
        return end == _position ? ReadEndTagOfRawText(token) : EmitRaw(token, end);
    }

    /// <summary>Reads everything that is left.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ReadRest(HtmlToken token) => EmitRaw(token, _source.Length);

    /// <summary>Gives the text up to a position, in which nothing but line breaks and null characters is changed.</summary>
    /// <param name="token">The token.</param>
    /// <param name="end">The position after the text.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool EmitRaw(HtmlToken token, int end)
    {
        var raw = _source[_position..end];
        _position = end;
        if (raw.IndexOfAny('\r', '\0') < 0)
        {
            return Emit(token, raw);
        }

        _text.Clear();
        AppendText(raw, _text);
        return Emit(token, _text.Span);
    }
}
