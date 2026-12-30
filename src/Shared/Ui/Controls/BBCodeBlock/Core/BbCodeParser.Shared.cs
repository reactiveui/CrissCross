// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CrissCross.ControlRules;

#if CRISSCROSS_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#elif CRISSCROSS_AVALONIA
namespace CrissCross.Avalonia.UI.Controls.BBCode;
#elif CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.BBCode;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>
/// Turns BBCode, a markup that uses tags in square brackets, into a tree of nodes. Text that is not a valid tag is kept as
/// text. A tag with no closing tag stays open to the end of the text.
/// </summary>
internal sealed class BbCodeParser
{
    /// <summary>The name of the container that holds all top-level nodes.</summary>
    private const string RootTagName = "root";

    /// <summary>Tags whose contents are treated as literal text.</summary>
    private static readonly HashSet<string> RawTags = [with(StringComparer.OrdinalIgnoreCase), "c", "code", "nfo", "noparse", "pre"];

    /// <summary>Tags that do not wait for a closing tag.</summary>
    private static readonly HashSet<string> SelfClosingTags = [with(StringComparer.OrdinalIgnoreCase), "*", "br", "hr", "line"];

    /// <summary>The BBCode source.</summary>
    private readonly string _value;

    /// <summary>The limits on the tree.</summary>
    private readonly ControlResourceLimits _limits;

    /// <summary>Whether a recursive reader walks the tree.</summary>
    private readonly bool _isReadByRecursion;

    /// <summary>Initializes a new instance of the <see cref="BbCodeParser"/> class with the default limits.</summary>
    /// <param name="value">The input text, which can mix bracketed tags with plain text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    internal BbCodeParser(string? value)
        : this(value, ControlResourceLimits.Default)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BbCodeParser"/> class.</summary>
    /// <param name="value">The input text, which can mix bracketed tags with plain text.</param>
    /// <param name="limits">The longest tag and the deepest nesting to read as tags.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    internal BbCodeParser(string? value, ControlResourceLimits limits)
        : this(value, limits, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BbCodeParser"/> class.</summary>
    /// <param name="value">The input text, which can mix bracketed tags with plain text.</param>
    /// <param name="limits">The longest tag and the deepest nesting to read as tags.</param>
    /// <param name="isReadByRecursion">
    /// Whether a recursive reader walks the tree, so that tags deeper than the stack of this thread can follow stay as text.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    internal BbCodeParser(string? value, ControlResourceLimits limits, bool isReadByRecursion)
    {
        _value = value ?? throw new ArgumentNullException(nameof(value));
        _limits = limits;
        _isReadByRecursion = isReadByRecursion;
    }

    /// <summary>Parses tags and plain text into nested nodes in source order.</summary>
    /// <returns>A root node that contains the full document, with no children for empty input.</returns>
    /// <remarks>Closing tags without a matching open tag stay visible as text. Code and other raw-text tags keep their contents verbatim.</remarks>
    internal BbCodeNode Parse()
    {
        Dictionary<string, string> noAttributes = [];
        BbCodeNode root = new(RootTagName, null, noAttributes, string.Empty);
        Stack<BbCodeNode> stack = new();
        stack.Push(root);
        StringBuilder text = new();
        Dictionary<string, int> tooDeep = [with(StringComparer.Ordinal)];

        for (var index = 0; index < _value.Length;)
        {
            if (_value[index] != '[' || !TryReadTag(_value, index, _limits.MaximumTagLength, out var tag, out var nextIndex))
            {
                _ = text.Append(_value[index]);
                index++;
                continue;
            }

            FlushText(stack.Peek(), text);
            if (tag.IsClosing)
            {
                CloseTag(stack, tooDeep, in tag);
                index = nextIndex;
                continue;
            }

            index = OpenTag(stack, tooDeep, in tag, nextIndex);
        }

        FlushText(stack.Peek(), text);
        return root;
    }

    /// <summary>Adds buffered text as a child node and clears the buffer.</summary>
    /// <param name="parent">The node that receives the plain-text child.</param>
    /// <param name="text">The pending text. An empty buffer adds no child.</param>
    private static void FlushText(BbCodeNode parent, StringBuilder text)
    {
        if (text.Length == 0)
        {
            return;
        }

        parent.Children.Add(new(text.ToString()));
        _ = text.Clear();
    }

    /// <summary>Reads the name at the beginning of a tag body.</summary>
    /// <param name="body">The text inside the brackets, starting at the first name character.</param>
    /// <returns>The number of consecutive name characters, or zero if the first character is invalid.</returns>
    private static int GetNameLength(string body)
    {
        var length = 0;
        while (length < body.Length && IsNameCharacter(body[length]))
        {
            length++;
        }

        return length;
    }

    /// <summary>Checks whether a character can occur in a tag name.</summary>
    /// <param name="value">The character to check.</param>
    /// <returns><c>true</c> for a letter, digit, asterisk or underscore; otherwise, <c>false</c>.</returns>
    private static bool IsNameCharacter(char value) => char.IsLetterOrDigit(value) || value is '*' or '_';

    /// <summary>Reads named attributes from a tag.</summary>
    /// <param name="source">The text after the tag name that contains name and value pairs.</param>
    /// <returns>The attributes keyed by name without regard to case. The last value for a repeated name wins.</returns>
    private static Dictionary<string, string> ParseAttributes(string source)
    {
        var attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var index = 0;
        while (TryReadAttribute(source, ref index, out var name, out var value))
        {
            attributes[name] = value;
        }

        return attributes;
    }

    /// <summary>Copies the contents of a raw-text tag without parsing them.</summary>
    /// <param name="source">The complete BBCode source.</param>
    /// <param name="node">The open raw-text node that receives the literal content.</param>
    /// <param name="index">The offset just after the opening tag.</param>
    /// <returns>The offset after the closing tag, or the source length if the tag does not close.</returns>
    private static int ReadRawNode(string source, BbCodeNode node, int index)
    {
        var closingTag = $"[/{node.Name}]";
        var closingIndex = source.IndexOf(closingTag, index, StringComparison.OrdinalIgnoreCase);
        var text = closingIndex < 0 ? source[index..] : source[index..closingIndex];
        node.Children.Add(new(text));
        return closingIndex < 0 ? source.Length : closingIndex + closingTag.Length;
    }

    /// <summary>Reads an attribute name and advances the index.</summary>
    /// <param name="source">The attribute source.</param>
    /// <param name="index">The offset to read, advanced to the first character not in the name.</param>
    /// <returns>The name, or an empty string if no name begins at the offset.</returns>
    private static string ReadAttributeName(string source, ref int index)
    {
        var start = index;
        while (index < source.Length && (char.IsLetterOrDigit(source[index]) || source[index] is '_' or '-'))
        {
            index++;
        }

        return source[start..index];
    }

    /// <summary>Reads one named attribute.</summary>
    /// <param name="source">The remaining attribute source.</param>
    /// <param name="index">The offset to scan. On success it advances past the value.</param>
    /// <param name="name">Receives the attribute name if present.</param>
    /// <param name="value">Receives the value without quotes, or an empty string when none was read.</param>
    /// <returns><c>true</c> if a name and equals sign were found; otherwise, <c>false</c>.</returns>
    private static bool TryReadAttribute(string source, ref int index, out string name, out string value)
    {
        SkipWhitespace(source, ref index);
        name = ReadAttributeName(source, ref index);
        value = string.Empty;
        if (name.Length == 0)
        {
            return false;
        }

        SkipWhitespace(source, ref index);
        if (index >= source.Length || source[index] != '=')
        {
            return false;
        }

        index++;
        SkipWhitespace(source, ref index);
        value = ReadAttributeValue(source, ref index);
        return true;
    }

    /// <summary>Reads a quoted or unquoted attribute value.</summary>
    /// <param name="source">The attribute source.</param>
    /// <param name="index">The offset to scan, advanced past the closing quote or to the next unquoted space.</param>
    /// <returns>The value text without quotes, or an empty string when the offset is at the end.</returns>
    private static string ReadAttributeValue(string source, ref int index)
    {
        if (index >= source.Length)
        {
            return string.Empty;
        }

        var quote = source[index] is '\'' or '"' ? source[index] : '\0';
        if (quote != '\0')
        {
            index++;
        }

        var start = index;
        index = FindAttributeValueEnd(source, index, quote);

        var value = source[start..index];
        if (index < source.Length && quote != '\0')
        {
            index++;
        }

        return value;
    }

    /// <summary>Finds the end of an attribute value.</summary>
    /// <param name="source">The attribute source.</param>
    /// <param name="index">The first value character.</param>
    /// <param name="quote">The closing quote character, or a null character to stop at whitespace instead.</param>
    /// <returns>The offset of the closing quote or first unquoted space. If neither appears, returns the source length.</returns>
    private static int FindAttributeValueEnd(string source, int index, char quote)
    {
        while (index < source.Length && (quote == '\0' ? !char.IsWhiteSpace(source[index]) : source[index] != quote))
        {
            index++;
        }

        return index;
    }

    /// <summary>Advances past whitespace.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="index">The offset to scan, advanced to the next non-whitespace character or to the end.</param>
    private static void SkipWhitespace(string source, ref int index)
    {
        while (index < source.Length && char.IsWhiteSpace(source[index]))
        {
            index++;
        }
    }

    /// <summary>Removes matching quote characters around a shorthand value.</summary>
    /// <param name="value">The text after the equals sign in a shorthand tag.</param>
    /// <returns>The inner text if both ends use the same quote character; otherwise, the input unchanged.</returns>
    private static string Unquote(string value) =>
        value.Length >= 2 && ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\''))
            ? value[1..^1]
            : value;

    /// <summary>Checks whether a tag cannot hold other tags.</summary>
    /// <param name="tag">The opening tag.</param>
    /// <returns><c>true</c> when nothing can be nested in the tag; otherwise, <c>false</c>.</returns>
    private static bool IsLeaf(in ParsedTag tag) =>
        tag.IsSelfClosing || SelfClosingTags.Contains(tag.Name) || RawTags.Contains(tag.Name);

    /// <summary>Keeps an opening tag as text because it is nested too deep.</summary>
    /// <param name="parent">The node that receives the text.</param>
    /// <param name="tooDeep">The number of such tags by name that still wait for their closing tag.</param>
    /// <param name="tag">The opening tag.</param>
    private static void KeepAsText(BbCodeNode parent, Dictionary<string, int> tooDeep, in ParsedTag tag)
    {
        parent.Children.Add(new(tag.Raw));
        _ = tooDeep.TryGetValue(tag.Name, out var count);
        tooDeep[tag.Name] = count + 1;
    }

    /// <summary>Closes nodes through the matching open tag. Keeps the closing tag as text if no node matches.</summary>
    /// <param name="stack">The open nodes, with the document root at the bottom.</param>
    /// <param name="tooDeep">The number of opening tags by name that were kept as text and wait for their closing tag.</param>
    /// <param name="tag">The closing tag whose name is compared without regard to case.</param>
    private static void CloseTag(Stack<BbCodeNode> stack, Dictionary<string, int> tooDeep, in ParsedTag tag)
    {
        // A list item marker holds nothing, so the closing tag some dialects write after an item says nothing.
        if (string.Equals(tag.Name, "*", StringComparison.Ordinal))
        {
            return;
        }

        if (tooDeep.TryGetValue(tag.Name, out var count) && count > 0)
        {
            tooDeep[tag.Name] = count - 1;
            stack.Peek().Children.Add(new(tag.Raw));
            return;
        }

        var matchingNode = FindOpen(stack, tag.Name);
        if (matchingNode is null)
        {
            stack.Peek().Children.Add(new(tag.Raw));
            return;
        }

        tooDeep.Clear();

        // The matching node is open, so popping always reaches it.
        var closed = stack.Pop();
        while (!ReferenceEquals(closed, matchingNode))
        {
            closed = stack.Pop();
        }
    }

    /// <summary>Finds the nearest open tag of a name. The bottom of the stack is the document, which no tag closes.</summary>
    /// <param name="stack">The open nodes, with the document root at the bottom.</param>
    /// <param name="name">The tag name, compared without regard to case.</param>
    /// <returns>The open node, or <see langword="null"/>.</returns>
    private static BbCodeNode? FindOpen(Stack<BbCodeNode> stack, string name)
    {
        var openTags = stack.Count - 1;
        foreach (var node in stack)
        {
            var isOpenTag = openTags > 0;
            openTags--;
            if (isOpenTag && string.Equals(node.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>Reads a tag at a source position.</summary>
    /// <param name="source">The complete source.</param>
    /// <param name="index">The opening-bracket position.</param>
    /// <param name="maximumLength">The most characters in a tag, brackets included.</param>
    /// <param name="tag">Receives the parsed tag on success.</param>
    /// <param name="nextIndex">Receives the offset after the closing bracket, or the input offset on failure.</param>
    /// <returns><c>true</c> if both brackets surround a valid tag name; otherwise, <c>false</c>.</returns>
    private static bool TryReadTag(string source, int index, int maximumLength, out ParsedTag tag, out int nextIndex)
    {
        tag = default;
        nextIndex = index;

        // Searching only as far as a tag can reach keeps text full of '[' from being scanned over and over.
        var closingBracket = source.IndexOf(']', index + 1, Math.Min(source.Length - index - 1, maximumLength - 1));
        if (closingBracket < 0)
        {
            return false;
        }

        var raw = source[index..(closingBracket + 1)];
        var body = raw[1..^1].Trim();
        if (body.Length == 0)
        {
            return false;
        }

        var isClosing = body[0] == '/';
        body = isClosing ? body[1..].Trim() : body;
        var isSelfClosing = body.EndsWith('/') && !EndsInValue(body);
        body = isSelfClosing ? body[..^1].TrimEnd() : body;
        var nameLength = GetNameLength(body);
        if (nameLength == 0)
        {
            return false;
        }

        var name = body[..nameLength].ToLowerInvariant();
        var remainder = body[nameLength..].Trim();
        var value = remainder.StartsWith('=') ? Unquote(remainder[1..].Trim()) : null;
        var attributes = value is null && remainder.Length > 0 ? ParseAttributes(remainder) : [];
        tag = new(name, value, attributes, raw, isClosing, isSelfClosing);
        nextIndex = closingBracket + 1;
        return true;
    }

    /// <summary>Checks whether the last character of a tag belongs to a value without quotes, such as the slash of a web address.</summary>
    /// <param name="body">The text inside the brackets.</param>
    /// <returns><c>true</c> when the tag has a value and no space or quote comes before the last character; otherwise, <c>false</c>.</returns>
    private static bool EndsInValue(string body)
    {
        var start = body.AsSpan()[..^1];
        return start.IndexOf('=') >= 0 && !char.IsWhiteSpace(start[^1]) && start[^1] is not ('"' or '\'');
    }

    /// <summary>Adds the node for an opening tag, and opens its scope when it has one.</summary>
    /// <param name="stack">The open nodes, with the document root at the bottom.</param>
    /// <param name="tooDeep">The number of opening tags by name that were kept as text.</param>
    /// <param name="tag">The opening or self-closing tag.</param>
    /// <param name="nextIndex">The offset just after the tag.</param>
    /// <returns>The offset to read next.</returns>
    private int OpenTag(Stack<BbCodeNode> stack, Dictionary<string, int> tooDeep, in ParsedTag tag, int nextIndex)
    {
        // The stack also holds the root. A deeper tag stays as text, which bounds the tree for the renderers that recurse.
        var isTooDeep = stack.Count > _limits.MaximumNestingDepth
            || (_isReadByRecursion && DepthGuard.IsStep(stack.Count) && !DepthGuard.CanReach(stack.Count));
        if (isTooDeep && !IsLeaf(in tag))
        {
            KeepAsText(stack.Peek(), tooDeep, in tag);
            return nextIndex;
        }

        BbCodeNode node = new(tag.Name, tag.Value, tag.Attributes, tag.Raw);
        stack.Peek().Children.Add(node);
        if (tag.IsSelfClosing || SelfClosingTags.Contains(tag.Name))
        {
            return nextIndex;
        }

        if (RawTags.Contains(tag.Name))
        {
            return ReadRawNode(_value, node, nextIndex);
        }

        stack.Push(node);
        return nextIndex;
    }

    /// <summary>Represents a tag header read from the source.</summary>
    /// <param name="Name">The normalized name used to match opening and closing tags.</param>
    /// <param name="Value">The text after an equals sign directly following the tag name, or null if absent.</param>
    /// <param name="Attributes">The attribute values keyed by their names.</param>
    /// <param name="Raw">The exact source text, including the outer brackets.</param>
    /// <param name="IsClosing">Whether the tag closes a scope.</param>
    /// <param name="IsSelfClosing">Whether the tag is self-closing.</param>
    private readonly record struct ParsedTag(
        string Name,
        string? Value,
        IDictionary<string, string> Attributes,
        string Raw,
        bool IsClosing,
        bool IsSelfClosing);
}
