// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules;

/// <summary>Gives BBCode tag names in lower case, reusing one string for each name the renderers know.</summary>
internal static class BbCodeTagNames
{
    /// <summary>The longest name that is looked up.</summary>
    private const int LongestKnownName = 16;

    /// <summary>The length of the names that have two letters.</summary>
    private const int TwoLetterLength = 2;

    /// <summary>Gets a tag name in lower case.</summary>
    /// <param name="name">The name as written.</param>
    /// <returns>The lower-case name. A known name is always the same string.</returns>
    internal static string Lower(ReadOnlySpan<char> name)
    {
        if (name.Length > LongestKnownName)
        {
            return name.ToString().ToLowerInvariant();
        }

        Span<char> lower = stackalloc char[LongestKnownName];
        lower = lower[..name.ToLowerInvariant(lower)];
        return Known(lower) ?? lower.ToString();
    }

    /// <summary>Finds the shared string of a name.</summary>
    /// <param name="name">The lower-case name.</param>
    /// <returns>The shared string, or <see langword="null"/> for a name that is not known.</returns>
    private static string? Known(ReadOnlySpan<char> name) => name.Length switch
    {
        1 => SingleLetter(name),
        TwoLetterLength => TwoLetters(name),
        _ => Word(name),
    };

    /// <summary>Finds a name of one character.</summary>
    /// <param name="name">The lower-case name.</param>
    /// <returns>The shared string, or <see langword="null"/>.</returns>
    private static string? SingleLetter(ReadOnlySpan<char> name) => name[0] switch
    {
        'b' => "b",
        'i' => "i",
        'u' => "u",
        's' => "s",
        'c' => "c",
        'p' => "p",
        '*' => "*",
        _ => null,
    };

    /// <summary>Finds a name of two characters.</summary>
    /// <param name="name">The lower-case name.</param>
    /// <returns>The shared string, or <see langword="null"/>.</returns>
    private static string? TwoLetters(ReadOnlySpan<char> name) => name switch
    {
        "br" => "br",
        "hr" => "hr",
        "li" => "li",
        "ol" => "ol",
        "ul" => "ul",
        "tr" => "tr",
        "td" => "td",
        "th" => "th",
        "em" => "em",
        "h1" => "h1",
        "h2" => "h2",
        "h3" => "h3",
        _ => null,
    };

    /// <summary>Finds a longer name.</summary>
    /// <param name="name">The lower-case name.</param>
    /// <returns>The shared string, or <see langword="null"/>.</returns>
    private static string? Word(ReadOnlySpan<char> name) => name switch
    {
        "url" => "url",
        "img" => "img",
        "sub" => "sub",
        "sup" => "sup",
        "pre" => "pre",
        "del" => "del",
        "ins" => "ins",
        "row" => "row",
        "nfo" => "nfo",
        "size" => "size",
        "font" => "font",
        "code" => "code",
        "list" => "list",
        "cell" => "cell",
        "line" => "line",
        "link" => "link",
        "mail" => "mail",
        "left" => "left",
        "color" => "color",
        "quote" => "quote",
        "email" => "email",
        "image" => "image",
        "table" => "table",
        "align" => "align",
        "right" => "right",
        "video" => "video",
        "style" => "style",
        "center" => "center",
        "strong" => "strong",
        "strike" => "strike",
        "rating" => "rating",
        "gvideo" => "gvideo",
        "heading" => "heading",
        "justify" => "justify",
        "spoiler" => "spoiler",
        "youtube" => "youtube",
        "noparse" => "noparse",
        _ => null,
    };
}
