// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes documents from the words the converters know, and words one letter away from them.</summary>
internal static class Vocabulary
{
    /// <summary>The most parts in a generated list.</summary>
    private const int Most = 4;

    /// <summary>The element names.</summary>
    private const string Tags = "p div li ol ul table tr td th thead tbody tfoot caption colgroup col b strong i em u s del strike sup sub span a font br img h1 h2 h3 h4 h5 h6 "
        + "blockquote pre section template script style head title iframe object embed video audio canvas svg dd dt address footer ins v:imagedata";

    /// <summary>The attribute names.</summary>
    private const string Attributes = "href target src alt width height align face color value start rowspan colspan span data-docx-style data-docx-run data-docx-properties "
        + "data-docx-xml data-page-region data-section-id data-page-variant data-note-kind data-comment-id data-author data-date data-revision-id data-bookmark "
        + "data-field data-docx-level data-docx-numbering data-docx-date title id class";

    /// <summary>The style names.</summary>
    private const string Properties = "font-weight font-style text-decoration text-decoration-line color background-color background mso-highlight font-size font-family text-align "
        + "vertical-align border border-width border-style border-left border-top border-right border-bottom width page-break-before page-break-after break-before break-after "
        + "margin-left margin-right text-indent line-height padding border-collapse mso-list white-space display";

    /// <summary>The values.</summary>
    private const string Values = "bold italic oblique underline line-through center right left justify start end both super sub baseline top middle bottom none hidden 0 0px 0pt 1 7 400 700 -1 "
        + "solid double dashed dotted inset groove outset ridge transparent auto 12px 12pt 2em 50% #f00 #00ff00 red rgb(1,2,3) footnote endnote header footer first even odd default "
        + "PAGE NUMPAGES true false always page https://example.test/ mailto:a@example.test #note-1 data:image/png;base64,iVBORw0KGgo= upper-roman lower-roman upper-alpha lower-alpha "
        + "upper-latin lower-latin circle square disc Arial 'Times' l1 level1 lfo1";

    /// <summary>One attribute or style.</summary>
    private static readonly Gen<string> Attribute = Gen.OneOf(
        Gen.Select(Near(Attributes), Near(Values), Drawn.Of).Select(static (name, value) => $" {name}=\"{value}\""),
        Gen.Select(Near(Properties), Near(Values), Near(Properties), Near(Values), Drawn.Of).Select(static (name, value, second, other) => $" style=\"{name}:{value};{second}:{other}\""));

    /// <summary>The start of one element, its text and whether it is closed.</summary>
    private static readonly Gen<Drawn<string, string, string, int>> Element = Gen.Select(
        Near(Tags),
        Attribute.Array[0, Most].Select(string.Concat),
        Gen.OneOf(string.Empty, " ", "a", "text ", "\n", "&amp;", "a\nb"),
        Gen.Int[0, Most],
        Drawn.Of);

    /// <summary>Gets documents of nested and unclosed elements.</summary>
    internal static Gen<string> Html { get; } = Element.Array[1, Most * Most].Select(Write);

    /// <summary>Gets one of the words, or a word one letter away from one of them.</summary>
    /// <param name="words">The words, separated by spaces.</param>
    /// <returns>The words and near misses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<string> Near(string words) => Gen.Select(Gen.OneOf(words.Split(' ')), Gen.Int[0, Most * Most], Gen.Int[0, Most], Drawn.Of).Select(Change);

    /// <summary>Changes one letter of a word, or leaves it as it is.</summary>
    /// <param name="word">The word.</param>
    /// <param name="position">Picks the letter.</param>
    /// <param name="change">Picks the change.</param>
    /// <returns>The changed word.</returns>
    private static string Change(string word, int position, int change)
    {
        var at = position % word.Length;
        return change switch
        {
            0 => word.Remove(at, 1).Insert(at, "q"),
            1 => word[..Math.Max(1, at)],
            _ => word,
        };
    }

    /// <summary>Writes elements, closing each at once, later, or never.</summary>
    /// <param name="elements">The elements.</param>
    /// <returns>The markup.</returns>
    private static string Write(Drawn<string, string, string, int>[] elements)
    {
        var markup = new System.Text.StringBuilder();
        var open = new Stack<string>();
        foreach (var (tag, attributes, text, closed) in elements)
        {
            _ = markup.Append('<').Append(tag).Append(attributes).Append('>').Append(text);
            if (closed == 0)
            {
                _ = markup.Append("</").Append(tag).Append('>');
                continue;
            }

            open.Push(tag);
            if (closed == 1 && open.TryPop(out var last))
            {
                _ = markup.Append("</").Append(last).Append('>');
            }
        }

        while (open.TryPop(out var last))
        {
            _ = markup.Append("</").Append(last).Append('>');
        }

        return markup.ToString();
    }
}
