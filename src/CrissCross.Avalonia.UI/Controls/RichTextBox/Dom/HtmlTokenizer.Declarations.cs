// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reading comments, document types and CDATA sections.</summary>
internal ref partial struct HtmlTokenizer
{
    /// <summary>Gets the word that starts a document type declaration.</summary>
    private static ReadOnlySpan<char> DocType => "doctype";

    /// <summary>Appends the text of a CDATA section.</summary>
    /// <param name="value">The text.</param>
    /// <param name="output">Where to append.</param>
    private static void AppendSection(ReadOnlySpan<char> value, HtmlBuffer output)
    {
        var at = value.IndexOf('\r');
        while (at >= 0)
        {
            output.Append(value[..at]);
            output.Append('\n');
            var next = at + 1;
            if (next < value.Length && value[next] == '\n')
            {
                next++;
            }

            value = value[next..];
            at = value.IndexOf('\r');
        }

        output.Append(value);
    }

    /// <summary>Reads what starts with <c>&lt;!</c>.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when a token was read.</returns>
    private bool ReadDeclaration(HtmlToken token)
    {
        var rest = _source[(_position + "<!".Length)..];
        if (rest.StartsWith("--"))
        {
            return ReadComment(token);
        }

        if (rest.Length >= DocType.Length && Ascii.EqualsIgnoreCase(rest[..DocType.Length], DocType))
        {
            return ReadDocumentType(token);
        }

        if (!AllowCharacterData || !rest.StartsWith("[CDATA["))
        {
            return ReadBogusComment(token, _position + "<!".Length);
        }

        _position += "<![CDATA[".Length;
        var length = _source[_position..].IndexOf("]]>");
        var end = length < 0 ? _source.Length : _position + length;

        // A null character in a section is left for the tree builder, which draws it.
        var raw = _source[_position..end];
        _position = length < 0 ? end : end + "]]>".Length;
        if (raw.IsEmpty)
        {
            return false;
        }

        _text.Clear();
        AppendSection(raw, _text);
        return Emit(token, _text.Span);
    }

    /// <summary>Reads a comment.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool ReadComment(HtmlToken token)
    {
        var start = _position + "<!--".Length;
        var rest = _source[start..];
        token.Kind = HtmlTokenKind.Comment;
        token.Data.Clear();

        // The dashes that open a comment can also close it.
        if (rest.StartsWith(">") || rest.StartsWith("->"))
        {
            _position = start + rest.IndexOf('>') + 1;
            return true;
        }

        var dashes = rest.IndexOf("--");
        while (dashes >= 0)
        {
            var after = rest[(dashes + "--".Length)..];
            if (after.StartsWith(">") || after.StartsWith("!>"))
            {
                AppendText(rest[..dashes], token.Data);
                _position = start + dashes + "--".Length + after.IndexOf('>') + 1;
                return true;
            }

            var next = rest[(dashes + 1)..].IndexOf("--");
            dashes = next < 0 ? -1 : dashes + 1 + next;
        }

        // A comment the source ends inside keeps everything but the start of an end.
        var length = rest.Length;
        if (rest.EndsWith("--!"))
        {
            length -= "--!".Length;
        }
        else if (rest.EndsWith("--"))
        {
            length -= "--".Length;
        }
        else if (rest.EndsWith("-"))
        {
            length--;
        }

        AppendText(rest[..length], token.Data);
        _position = _source.Length;
        return true;
    }

    /// <summary>Reads something that is not a comment but is read as one.</summary>
    /// <param name="token">The token.</param>
    /// <param name="start">The position of the text of the comment.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool ReadBogusComment(HtmlToken token, int start)
    {
        var length = _source[start..].IndexOf('>');
        var end = length < 0 ? _source.Length : start + length;
        token.Kind = HtmlTokenKind.Comment;
        token.Data.Clear();
        AppendText(_source[start..end], token.Data);
        _position = length < 0 ? end : end + 1;
        return true;
    }

    /// <summary>Reads a document type declaration.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool ReadDocumentType(HtmlToken token)
    {
        var start = _position + "<!".Length + DocType.Length;
        var length = _source[start..].IndexOf('>');
        var end = length < 0 ? _source.Length : start + length;
        _position = length < 0 ? end : end + 1;

        var rest = HtmlAscii.TrimStart(_source[start..end]);
        var nameLength = rest.IndexOfAny(HtmlAscii.Spaces);
        nameLength = nameLength < 0 ? rest.Length : nameLength;
        token.Kind = HtmlTokenKind.DocumentType;
        token.Name = ReadName(rest[..nameLength]);
        token.IsQuirks = length < 0 || !Ascii.EqualsIgnoreCase(rest[..nameLength], "html") || HtmlQuirks.IsQuirks(HtmlAscii.TrimStart(rest[nameLength..]));
        return true;
    }
}
