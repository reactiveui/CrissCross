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

/// <summary>Finds where tags, comments and hidden elements start and end in HTML source, by the same rules as an HTML parser.</summary>
internal static class HtmlMarkup
{
    /// <summary>The start of a comment.</summary>
    private const string CommentStart = "<!--";

    /// <summary>The dashes that start the end of a comment.</summary>
    private const string CommentDashes = "--";

    /// <summary>The characters that end a tag name or an attribute without a value.</summary>
    private static readonly SearchValues<char> NameEnds = SearchValues.Create(" \t\r\n\f/>");

    /// <summary>The characters that end an attribute name.</summary>
    private static readonly SearchValues<char> AttributeNameEnds = SearchValues.Create(" \t\r\n\f/>=");

    /// <summary>The characters that end a value without quotes.</summary>
    private static readonly SearchValues<char> ValueEnds = SearchValues.Create(" \t\r\n\f>");

    /// <summary>The elements whose content is not drawn.</summary>
    private static readonly string[] HiddenElements = ["script", "style", "head", "template", "title", "iframe"];

    /// <summary>The elements that belong in the head of a document.</summary>
    private static readonly string[] HeadElements = ["base", "link", "meta", "noscript", "script", "style", "template", "title"];

    /// <summary>The tags that start a whole document.</summary>
    private static readonly string[] DocumentStarts = ["<!doctype", "<html", "<head", "<body"];

    /// <summary>Determines whether a tag or comment starts at a position. Any other <c>&lt;</c> is text.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The position.</param>
    /// <returns><see langword="true"/> when markup starts there.</returns>
    internal static bool IsMarkup(string source, int index)
    {
        if (source[index] != '<' || index + 1 >= source.Length)
        {
            return false;
        }

        var next = source[index + 1];
        return char.IsAsciiLetter(next) || next is '!' or '?' || (next == '/' && index + "</".Length < source.Length);
    }

    /// <summary>Finds the next bracket that can start markup.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The first position to look at, which can be the end of the source.</param>
    /// <returns>The position, or the end of the source when there is none.</returns>
    internal static int FindBracket(string source, int start)
    {
        var found = source.AsSpan(start).IndexOf('<');
        return found < 0 ? source.Length : start + found;
    }

    /// <summary>Gets the name of a tag.</summary>
    /// <param name="markup">The source from the start of the tag.</param>
    /// <returns>The name, without the slash of an end tag.</returns>
    internal static ReadOnlySpan<char> GetName(ReadOnlySpan<char> markup)
    {
        var name = markup[1..];
        if (name is ['/', .. var closed])
        {
            // A slash that no letter follows starts a comment, which has no name.
            name = closed is [var first, ..] && char.IsAsciiLetter(first) ? closed : [];
        }

        var end = name.IndexOfAny(NameEnds);
        return end < 0 ? name : name[..end];
    }

    /// <summary>Finds the end of a tag. A <c>&gt;</c> inside a quoted value does not end it.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the tag.</param>
    /// <returns>The position of the closing bracket, or -1 when there is none.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int FindTagEnd(string source, int start) => ReadTag(source, start, string.Empty, out _);

    /// <summary>Finds the end of a tag, a comment, or an element whose content is not drawn.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the markup.</param>
    /// <returns>The position after the markup. Markup that never ends reaches the end of the source.</returns>
    internal static int GetEnd(string source, int start)
    {
        if (source.AsSpan(start).StartsWith(CommentStart, StringComparison.Ordinal))
        {
            return GetCommentEnd(source, start);
        }

        var tagEnd = FindTagEnd(source, start);
        if (tagEnd < 0)
        {
            return source.Length;
        }

        var hidden = GetHiddenName(source.AsSpan(start));
        if (hidden.Length == 0)
        {
            return IsBeforeIgnoredLineBreak(source.AsSpan(start)) ? SkipLineBreak(source, tagEnd + 1) : tagEnd + 1;
        }

        if (hidden == "head")
        {
            // A head tag after content has started is ignored.
            return IsBeforeContent(source, start) ? GetHeadEnd(source, tagEnd + 1) : tagEnd + 1;
        }

        var closing = source.IndexOf($"</{hidden}", tagEnd, StringComparison.OrdinalIgnoreCase);
        return GetEndAfter(source, closing < 0 ? closing : FindTagEnd(source, closing), 1);
    }

    /// <summary>Determines whether only space, comments and the start of the document come before a position.</summary>
    /// <param name="source">The source.</param>
    /// <param name="position">The position.</param>
    /// <returns><see langword="true"/> when no content has started.</returns>
    internal static bool IsBeforeContent(string source, int position)
    {
        var index = SkipSpace(source, 0);
        while (index < position && IsMarkup(source, index)
            && (source[index + 1] is '!' or '?' || GetName(source.AsSpan(index)).Equals("html", StringComparison.OrdinalIgnoreCase)))
        {
            index = SkipSpace(source, GetEnd(source, index));
        }

        return index >= position;
    }

    /// <summary>Determines whether a tag draws a picture.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the tag.</param>
    /// <returns><see langword="true"/> for an image element with an address.</returns>
    internal static bool IsPicture(string source, int start)
    {
        var name = GetName(source.AsSpan(start));

        // A parser reads an image tag outside a drawing as an img tag.
        if (source[start + 1] == '/'
            || (!name.Equals("img", StringComparison.OrdinalIgnoreCase)
                && !name.Equals("image", StringComparison.OrdinalIgnoreCase)
                && !name.Equals("v:imagedata", StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        return !GetAttribute(source, start, "src").IsWhiteSpace();
    }

    /// <summary>Gets an attribute of a tag as it is written, with its entities.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the tag.</param>
    /// <param name="name">The name of the attribute.</param>
    /// <returns>The value, or nothing when the tag does not have the attribute.</returns>
    internal static ReadOnlySpan<char> GetAttribute(string source, int start, string name)
    {
        _ = ReadTag(source, start, name, out var value);
        return value;
    }

    /// <summary>Determines whether source is a whole document. White space before its body is not drawn.</summary>
    /// <param name="source">The source.</param>
    /// <returns><see langword="true"/> for a document, and <see langword="false"/> for a piece of one.</returns>
    internal static bool IsDocument(string source)
    {
        // A no-break space is text, so a tag after one does not start a document.
        var content = source.AsSpan(SkipSpace(source, 0));
        foreach (var start in DocumentStarts)
        {
            if (content.StartsWith(start, StringComparison.OrdinalIgnoreCase) && content[1..].IndexOfAny(NameEnds) == start.Length - 1)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Skips white space.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The first position to look at.</param>
    /// <returns>The position of the next other character, or the end of the source.</returns>
    internal static int SkipSpace(string source, int index)
    {
        while (index < source.Length && IsSpace(source[index]))
        {
            index++;
        }

        return index;
    }

    /// <summary>Determines whether HTML treats a character as white space.</summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> for white space. A no-break space is not white space.</returns>
    private static bool IsSpace(char character) => character is ' ' or '\t' or '\r' or '\n' or '\f';

    /// <summary>Determines whether an HTML parser drops a line break that directly follows a tag.</summary>
    /// <param name="markup">The source from the start of the tag.</param>
    /// <returns><see langword="true"/> for the start of preformatted text.</returns>
    private static bool IsBeforeIgnoredLineBreak(ReadOnlySpan<char> markup)
    {
        var name = GetName(markup);
        return markup[1] != '/'
            && (name.Equals("pre", StringComparison.OrdinalIgnoreCase) || name.Equals("listing", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Skips one line break.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The position to look at.</param>
    /// <returns>The position after the line break, or <paramref name="index"/> when there is none.</returns>
    private static int SkipLineBreak(string source, int index)
    {
        if (index < source.Length && source[index] == '\r')
        {
            index++;
        }

        return index < source.Length && source[index] == '\n' ? index + 1 : index;
    }

    /// <summary>
    /// Finds where the head of a document ends. Any text or element that does not belong in a head ends it, as in an HTML parser,
    /// and is drawn.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position after the head tag.</param>
    /// <returns>The position after the end tag of the head, or of the first thing drawn.</returns>
    private static int GetHeadEnd(string source, int start)
    {
        var index = SkipSpace(source, start);
        while (index < source.Length && IsMarkup(source, index))
        {
            var name = GetName(source.AsSpan(index));
            var isEndTag = source[index + 1] == '/';
            if (isEndTag && name.Equals("head", StringComparison.OrdinalIgnoreCase))
            {
                return GetEnd(source, index);
            }

            if (source[index + 1] is not ('!' or '?') && !IsHeadElement(name))
            {
                break;
            }

            index = SkipSpace(source, GetEnd(source, index));
        }

        return index;
    }

    /// <summary>Determines whether an element may be part of a document head.</summary>
    /// <param name="name">The tag name.</param>
    /// <returns><see langword="true"/> when it does not end the head.</returns>
    private static bool IsHeadElement(ReadOnlySpan<char> name)
    {
        foreach (var element in HeadElements)
        {
            if (name.Equals(element, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets the end of markup whose last part was looked for.</summary>
    /// <param name="source">The source.</param>
    /// <param name="found">The position of the last part, or -1.</param>
    /// <param name="length">The length of the last part.</param>
    /// <returns>The position after the last part, or the end of the source.</returns>
    private static int GetEndAfter(string source, int found, int length) => found < 0 ? source.Length : found + length;

    /// <summary>Finds the end of a comment, which <c>--&gt;</c> or <c>--!&gt;</c> closes.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the comment.</param>
    /// <returns>The position after the comment, or the end of the source.</returns>
    private static int GetCommentEnd(string source, int start)
    {
        // The dashes that open a comment can also close it.
        var dashes = source.IndexOf(CommentDashes, start + "<!".Length, StringComparison.Ordinal);
        while (dashes >= 0)
        {
            var rest = source.AsSpan(dashes + CommentDashes.Length);
            if (rest.StartsWith('>'))
            {
                return dashes + "-->".Length;
            }

            if (rest.StartsWith("!>", StringComparison.Ordinal))
            {
                return dashes + "--!>".Length;
            }

            dashes = source.IndexOf(CommentDashes, dashes + 1, StringComparison.Ordinal);
        }

        return source.Length;
    }

    /// <summary>Gets the name of an element whose content is not drawn.</summary>
    /// <param name="markup">The source from the start of the tag.</param>
    /// <returns>The name, or an empty string for an end tag or any other element.</returns>
    private static string GetHiddenName(ReadOnlySpan<char> markup)
    {
        if (markup[1] == '/')
        {
            return string.Empty;
        }

        var name = GetName(markup);
        foreach (var hidden in HiddenElements)
        {
            if (name.Equals(hidden, StringComparison.OrdinalIgnoreCase))
            {
                return hidden;
            }
        }

        return string.Empty;
    }

    /// <summary>Reads a tag to its end.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the tag.</param>
    /// <param name="wanted">The attribute to look for.</param>
    /// <param name="value">Receives the value of that attribute, or nothing.</param>
    /// <returns>The position of the closing bracket, or -1 when there is none.</returns>
    private static int ReadTag(string source, int start, string wanted, out ReadOnlySpan<char> value)
    {
        value = default;
        var index = start + 1;
        if (IsBogusComment(source, index))
        {
            return source.IndexOf('>', index);
        }

        var seen = false;
        index = FindAny(source, index + 1, NameEnds);
        while (index < source.Length && source[index] != '>')
        {
            index = source[index] == '/' || IsSpace(source[index]) ? index + 1 : ReadAttribute(source, index, wanted, ref seen, ref value);
        }

        return index < source.Length ? index : -1;
    }

    /// <summary>
    /// Determines whether what follows a <c>&lt;</c> is a declaration, or a slash that no letter follows. Both are comments that the
    /// first closing bracket ends, whatever quotes they hold.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The position after the <c>&lt;</c>.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsBogusComment(string source, int index) =>
        source[index] is '!' or '?' || (source[index] == '/' && (index + 1 >= source.Length || !char.IsAsciiLetter(source[index + 1])));

    /// <summary>Reads one attribute. When a tag repeats an attribute, only the first one counts.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the attribute name.</param>
    /// <param name="wanted">The attribute to look for.</param>
    /// <param name="seen">Whether that attribute has been read.</param>
    /// <param name="value">Receives the value of that attribute.</param>
    /// <returns>The position after the attribute.</returns>
    private static int ReadAttribute(string source, int start, string wanted, ref bool seen, ref ReadOnlySpan<char> value)
    {
        var nameEnd = FindAny(source, start + 1, AttributeNameEnds);
        var isWanted = !seen && source.AsSpan(start, nameEnd - start).Equals(wanted, StringComparison.OrdinalIgnoreCase);
        seen |= isWanted;
        var equals = SkipSpace(source, nameEnd);
        if (equals >= source.Length || source[equals] != '=')
        {
            return nameEnd;
        }

        var end = ReadValue(source, SkipSpace(source, equals + 1), out var found);
        value = isWanted ? found : value;
        return end;
    }

    /// <summary>Reads the value of an attribute.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the value.</param>
    /// <param name="value">Receives the value without its quotes.</param>
    /// <returns>The position after the value.</returns>
    private static int ReadValue(string source, int start, out ReadOnlySpan<char> value)
    {
        var isQuoted = start < source.Length && source[start] is '"' or '\'';
        var first = isQuoted ? start + 1 : start;
        var length = isQuoted ? source.AsSpan(first).IndexOf(source[start]) : source.AsSpan(first).IndexOfAny(ValueEnds);
        if (length < 0)
        {
            value = default;
            return source.Length;
        }

        value = source.AsSpan(first, length);
        return isQuoted ? first + length + 1 : first + length;
    }

    /// <summary>Finds the first of some characters.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The first position to look at. It may be the end of the source.</param>
    /// <param name="characters">The characters.</param>
    /// <returns>The position, or the end of the source.</returns>
    private static int FindAny(string source, int start, SearchValues<char> characters)
    {
        var found = source.AsSpan(start).IndexOfAny(characters);
        return found < 0 ? source.Length : start + found;
    }
}
