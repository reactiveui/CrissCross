// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Finding the end of raw text and of scripts.</summary>
internal ref partial struct HtmlTokenizer
{
    /// <summary>Determines whether a tag of a name starts at a position.</summary>
    /// <param name="source">The source.</param>
    /// <param name="at">The position of the less than sign.</param>
    /// <param name="open">The start of the tag: <c>&lt;</c> or <c>&lt;/</c>.</param>
    /// <param name="name">The name in lower case.</param>
    /// <returns><see langword="true"/> when the name follows and is followed by a character that ends it.</returns>
    private static bool IsTag(ReadOnlySpan<char> source, int at, ReadOnlySpan<char> open, ReadOnlySpan<char> name)
    {
        var rest = source[at..];
        var length = open.Length + name.Length;
        return rest.Length > length
            && rest.StartsWith(open)
            && Ascii.EqualsIgnoreCase(rest.Slice(open.Length, name.Length), name)
            && TagNameEnds.Contains(rest[length]);
    }

    /// <summary>Finds where the content of a script ends.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The first position of the content.</param>
    /// <param name="canEnd">Whether an end tag ends the content, which it does not when a fragment is read as the content of a script.</param>
    /// <returns>The position of the end tag, or the end of the source.</returns>
    private static int FindScriptEnd(ReadOnlySpan<char> source, int start, bool canEnd)
    {
        var state = ScriptState.Data;
        var at = start;
        while (at < source.Length)
        {
            var found = source[at..].IndexOfAny('<', '-');
            if (found < 0)
            {
                break;
            }

            at += found;
            if ((canEnd || state == ScriptState.DoubleEscaped) && IsTag(source, at, "</", "script"))
            {
                if (state != ScriptState.DoubleEscaped)
                {
                    return at;
                }

                state = ScriptState.Escaped;
            }
            else
            {
                var next = NextScriptState(source[at..], state);

                // The dashes that open a comment are looked at again, because they can also close it.
                at += state == ScriptState.Data && next == ScriptState.Escaped ? 1 : 0;
                state = next;
            }

            at++;
        }

        return source.Length;
    }

    /// <summary>Gets the state of a script after a less than sign or a hyphen.</summary>
    /// <param name="rest">The source from that character.</param>
    /// <param name="state">The state before it.</param>
    /// <returns>The state after it.</returns>
    private static ScriptState NextScriptState(ReadOnlySpan<char> rest, ScriptState state)
    {
        if (state == ScriptState.Data)
        {
            return rest.StartsWith("<!--") ? ScriptState.Escaped : ScriptState.Data;
        }

        if (rest.StartsWith("-->"))
        {
            return ScriptState.Data;
        }

        return state == ScriptState.Escaped && IsTag(rest, 0, "<", "script") ? ScriptState.DoubleEscaped : state;
    }

    /// <summary>Determines whether the end tag of the element whose raw text is being read starts at a position.</summary>
    /// <param name="at">The position.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private readonly bool IsAppropriateEndTag(int at) => _lastStartTag is { } name && IsTag(_source, at, "</", name.Text);

    /// <summary>Reads the end tag that ends raw text.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when a token was read.</returns>
    private bool ReadEndTagOfRawText(HtmlToken token)
    {
        ContentModel = HtmlContentModel.Data;
        return ReadTag(token, HtmlTokenKind.EndTag, _position + "</".Length);
    }
}
