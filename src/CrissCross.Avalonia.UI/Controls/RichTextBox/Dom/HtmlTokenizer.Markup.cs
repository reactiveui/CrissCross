// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reading what starts with a less than sign: tags, comments, document types and CDATA sections.</summary>
internal ref partial struct HtmlTokenizer
{
    /// <summary>The characters that end a value without quotes.</summary>
    private static readonly SearchValues<char> UnquotedValueEnds = SearchValues.Create(" \t\n\f\r>");

    /// <summary>The characters that end the name of a tag: white space, a slash and the end of the tag.</summary>
    private static readonly SearchValues<char> TagNameEnds = SearchValues.Create(" \t\n\f\r/>");

    /// <summary>The characters that end the name of an attribute: those that end the name of a tag, and an equals sign.</summary>
    private static readonly SearchValues<char> AttributeNameEnds = SearchValues.Create(" \t\n\f\r/>=");

    /// <summary>Determines whether a character is white space.</summary>
    /// <param name="value">The character.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsSpace(char value) => value is ' ' or '\t' or '\n' or '\f' or '\r';

    /// <summary>Appends text, reading each line break as a line feed and each null character as the replacement character.</summary>
    /// <param name="value">The text.</param>
    /// <param name="output">Where to append.</param>
    private static void AppendText(ReadOnlySpan<char> value, HtmlBuffer output)
    {
        var at = value.IndexOfAny('\r', '\0');
        while (at >= 0)
        {
            output.Append(value[..at]);
            var isReturn = value[at] == '\r';
            output.Append(isReturn ? '\n' : '\uFFFD');
            var next = at + 1;
            if (isReturn && next < value.Length && value[next] == '\n')
            {
                next++;
            }

            value = value[next..];
            at = value.IndexOfAny('\r', '\0');
        }

        output.Append(value);
    }

    /// <summary>Reads markup, or the less than sign as text when no markup starts there.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when a token was read.</returns>
    private bool ReadMarkup(HtmlToken token)
    {
        var rest = _source[_position..];
        var second = rest.Length > 1 ? rest[1] : '\0';
        if (char.IsAsciiLetter(second))
        {
            return ReadTag(token, HtmlTokenKind.StartTag, _position + 1);
        }

        switch (second)
        {
            case '!':
                return ReadDeclaration(token);
            case '?':
                return ReadBogusComment(token, _position + 1);
            case '/' when rest.Length > 2:
            {
                if (char.IsAsciiLetter(rest[2]))
                {
                    return ReadTag(token, HtmlTokenKind.EndTag, _position + "</".Length);
                }

                if (rest[2] != '>')
                {
                    return ReadBogusComment(token, _position + "</".Length);
                }

                _position += "</>".Length;
                return false;
            }

            default:
            {
                _position++;
                return Emit(token, rest[..1]);
            }
        }
    }

    /// <summary>Reads a tag. A tag that the source ends inside is dropped.</summary>
    /// <param name="token">The token.</param>
    /// <param name="kind">Whether it is a start or an end tag.</param>
    /// <param name="nameStart">The position of the name.</param>
    /// <returns><see langword="true"/> when a token was read.</returns>
    private bool ReadTag(HtmlToken token, HtmlTokenKind kind, int nameStart)
    {
        token.Kind = kind;
        token.SourceIndex = _position;
        token.ClearAttributes();
        token.IsSelfClosing = false;
        var length = _source[nameStart..].IndexOfAny(TagNameEnds);
        var at = length < 0 ? _source.Length : nameStart + length;
        token.Name = ReadName(_source[nameStart..at]);
        _position = at;
        if (!ReadAttributes(token))
        {
            _position = _source.Length;
            return false;
        }

        if (kind == HtmlTokenKind.StartTag)
        {
            _lastStartTag = token.Name;
        }

        return true;
    }

    /// <summary>Reads the rest of a tag.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> when the source ends first.</returns>
    private bool ReadAttributes(HtmlToken token)
    {
        var names = default(HtmlAttributeNames);
        while (_position < _source.Length)
        {
            var value = _source[_position];
            if (value == '>')
            {
                _position++;
                return true;
            }

            if (value == '/')
            {
                _position++;
                token.IsSelfClosing = _position < _source.Length && _source[_position] == '>';
                continue;
            }

            if (IsSpace(value))
            {
                _position++;
                continue;
            }

            ReadAttribute(token, ref names);
        }

        return false;
    }

    /// <summary>Reads one attribute. Of two with one name, the first counts.</summary>
    /// <param name="token">The token.</param>
    /// <param name="names">The names read so far.</param>
    private void ReadAttribute(HtmlToken token, ref HtmlAttributeNames names)
    {
        // An equals sign at the start of a name is part of it.
        var length = _source[(_position + 1)..].IndexOfAny(AttributeNameEnds);
        var at = length < 0 ? _source.Length : _position + 1 + length;
        var name = ReadName(_source[_position..at]);
        var equals = at;
        while (equals < _source.Length && IsSpace(_source[equals]))
        {
            equals++;
        }

        var value = string.Empty;
        if (equals < _source.Length && _source[equals] == '=')
        {
            _position = equals + 1;
            value = ReadValue();
        }
        else
        {
            _position = at;
        }

        if (names.Add(token.Attributes, name.Text))
        {
            token.AddAttribute(new(name, value));
        }
    }

    /// <summary>Reads the value of an attribute.</summary>
    /// <returns>The value.</returns>
    private string ReadValue()
    {
        SkipSpaces();
        if (_position >= _source.Length)
        {
            return string.Empty;
        }

        var quote = _source[_position] is '"' or '\'' ? _source[_position] : '\0';
        var isQuoted = quote != '\0';
        _position += isQuoted ? 1 : 0;
        var rest = _source[_position..];
        var found = isQuoted ? rest.IndexOf(quote) : rest.IndexOfAny(UnquotedValueEnds);
        var length = found < 0 ? rest.Length : found;
        var raw = rest[..length];
        _position = Math.Min(_source.Length, _position + length + (isQuoted ? 1 : 0));
        return raw.IndexOfAny('&', '\r', '\0') < 0 ? raw.ToString() : DecodeValue(raw);
    }

    /// <summary>Moves past white space.</summary>
    private void SkipSpaces()
    {
        while (_position < _source.Length && IsSpace(_source[_position]))
        {
            _position++;
        }
    }

    /// <summary>Reads the references and line breaks of the value of an attribute.</summary>
    /// <param name="raw">The value as written.</param>
    /// <returns>The value.</returns>
    private string DecodeValue(ReadOnlySpan<char> raw)
    {
        _text.Clear();
        for (var at = raw.IndexOf('&'); at >= 0; at = raw.IndexOf('&'))
        {
            AppendText(raw[..at], _text);
            raw = raw[ReadReference(raw, at, inAttribute: true, _text)..];
        }

        AppendText(raw, _text);
        return _text.Span.ToString();
    }

    /// <summary>Gets a tag or attribute name, with its ASCII letters in lower case.</summary>
    /// <param name="written">The name as written.</param>
    /// <returns>The name.</returns>
    private readonly HtmlName ReadName(ReadOnlySpan<char> written)
    {
        if (!written.Contains('\0'))
        {
            return HtmlName.GetLower(written);
        }

        // A null character in a name is read as the replacement character.
        _text.Clear();
        AppendText(written, _text);
        _text.ToLowerAscii();
        return HtmlName.Get(_text.Span);
    }
}
