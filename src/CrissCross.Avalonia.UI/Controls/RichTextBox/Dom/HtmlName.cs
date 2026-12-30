// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The name of an element or attribute. Common names are made once and shared.</summary>
internal sealed class HtmlName
{
    /// <summary>The longest name that is put in small letters on the stack.</summary>
    private const int MostOnStack = 64;

    /// <summary>The names that are shared. The tags are first, in the order of <see cref="HtmlTag"/>.</summary>
    private const string TagNames = "a address annotation-xml applet area article aside b base basefont bgsound big blockquote body br button caption center code col "
        + "colgroup dd desc details dialog dir div dl dt em embed fieldset figcaption figure font footer foreignObject form frame frameset h1 h2 h3 h4 h5 h6 head header "
        + "hgroup hr html i iframe image img input keygen li link listing main malignmark marquee math menu meta mglyph mi mn mo ms mtext nav nobr noembed noframes "
        + "noscript object ol optgroup option p param plaintext pre rb rp rt rtc ruby s script search section select small source span strike strong style sub summary "
        + "sup svg table tbody td template textarea tfoot th thead title tr track tt u ul var wbr xmp";

    /// <summary>The attribute names that are shared.</summary>
    private const string AttributeNames = "align alt bgcolor border class color colspan content data-author data-bookmark data-comment-id data-date data-docx-date "
        + "data-docx-level data-docx-numbering data-docx-package data-docx-properties data-docx-run data-docx-style data-docx-xml data-field data-note-kind "
        + "data-page-field data-page-region data-page-variant data-revision-id data-section-id dir face height href id lang name rel rowspan size src start target "
        + "type valign value width";

    /// <summary>The shared names, found by a piece of the source without making a string of it.</summary>
    private static readonly Dictionary<string, HtmlName>.AlternateLookup<ReadOnlySpan<char>> Shared = CreateShared();

    /// <summary>The upper case form, made when first needed.</summary>
    private string? _upper;

    /// <summary>Initializes a new instance of the <see cref="HtmlName"/> class.</summary>
    /// <param name="text">The name.</param>
    /// <param name="tag">The tag.</param>
    private HtmlName(string text, HtmlTag tag)
    {
        Text = text;
        Tag = tag;
    }

    /// <summary>Gets the name.</summary>
    internal string Text { get; }

    /// <summary>Gets the name with its ASCII letters in capitals.</summary>
    internal string Upper => _upper ??= ToUpperAscii(Text);

    /// <summary>Gets which element the name is, when the parser reads it in its own way.</summary>
    internal HtmlTag Tag { get; }

    /// <summary>Gets a name.</summary>
    /// <param name="text">The name.</param>
    /// <returns>The shared name, or a new one.</returns>
    internal static HtmlName Get(ReadOnlySpan<char> text) => Shared.TryGetValue(text, out var name) ? name : new(text.ToString(), HtmlTag.Unknown);

    /// <summary>Gets a name with its ASCII capitals as small letters, as HTML reads the name of a tag or attribute.</summary>
    /// <param name="text">The name as written.</param>
    /// <returns>The shared name, or a new one.</returns>
    internal static HtmlName GetLower(ReadOnlySpan<char> text)
    {
        if (text.IndexOfAnyInRange('A', 'Z') < 0)
        {
            return Get(text);
        }

        // A name in capitals, such as DIV, is put in small letters on the stack unless it is very long.
        var lower = text.Length <= MostOnStack ? stackalloc char[MostOnStack] : new char[text.Length];
        lower = lower[..text.Length];
        text.CopyTo(lower);
        HtmlAscii.ToLower(lower);
        return Get(lower);
    }

    /// <summary>Changes ASCII small letters to capitals, and no others, as the DOM does.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The changed text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ToUpperAscii(string text) =>
        string.Create(text.Length, text, static (span, source) =>
        {
            for (var index = 0; index < span.Length; index++)
            {
                span[index] = char.IsAsciiLetterLower(source[index]) ? (char)(source[index] - ('a' - 'A')) : source[index];
            }
        });

    /// <summary>Makes the shared names.</summary>
    /// <returns>The lookup.</returns>
    private static Dictionary<string, HtmlName>.AlternateLookup<ReadOnlySpan<char>> CreateShared()
    {
        var names = new Dictionary<string, HtmlName>(StringComparer.Ordinal);
        var tag = HtmlTag.Unknown;
        foreach (var text in TagNames.Split(' '))
        {
            tag++;
            names.Add(text, new(text, tag));
        }

        foreach (var text in AttributeNames.Split(' '))
        {
            _ = names.TryAdd(text, new(text, HtmlTag.Unknown));
        }

        return names.GetAlternateLookup<ReadOnlySpan<char>>();
    }
}
