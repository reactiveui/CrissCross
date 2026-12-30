// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes markup that exercises every part of the parser.</summary>
internal static class HtmlMarkupGenerators
{
    /// <summary>The most pieces of one document.</summary>
    private const int MostPieces = 24;

    /// <summary>How much more often printable characters are drawn.</summary>
    private const int PrintableWeight = 4;

    /// <summary>How often a start tag is drawn.</summary>
    private const int StartTagWeight = 5;

    /// <summary>How often an end tag, and how often text, is drawn.</summary>
    private const int EndTagWeight = 3;

    /// <summary>The element names.</summary>
    private const string Tags = "p div li ol ul table tr td th thead tbody tfoot caption colgroup col b strong i em u s del strike sup sub span a font br img image h1 h2 h6 nobr "
        + "blockquote pre listing section template script style head body html title iframe object marquee applet embed video svg math mi mo mtext annotation-xml foreignObject "
        + "desc clippath dd dt dl address footer ins v:imagedata select option optgroup input textarea button form ruby rt rp rb rtc hr xmp noscript noembed noframes "
        + "frameset frame plaintext meta link base mglyph";

    /// <summary>The element names.</summary>
    private static readonly string[] Names = Tags.Split(' ');

    /// <summary>Attributes, as they are written in a tag.</summary>
    private static readonly string[] Attributes =
    [
        string.Empty, " a=1", " href='x&amp;y'", " style=\"color:red\"", " type=hidden", " color=red", " encoding=text/html", " viewbox=1 xlink:href=z", " a=1 A=2",
        " =x y", " b='<>\"'", " c=&notin&amp=1", " definitionurl=u",
    ];

    /// <summary>Runs of text.</summary>
    private static readonly string[] Texts =
    [
        string.Empty, " ", "a", "text ", "\n", "\r\n", "&amp;", "a\nb", "&notit;", "&#x80;", "&#0;", "\0", "<", "&", "]]>", "-->", "\uD800", "\u00E9\u00A0\U0001F600",
        "&nbsp", "x<y",
    ];

    /// <summary>Comments, document types and broken markup.</summary>
    private static readonly string[] Others =
    [
        "<!--c-->", "<!-->", "<!--a--!>", "<!--", "<!DOCTYPE html>", "<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.01//EN\">", "<?pi?>", "</ x>", "</>", "<![CDATA[z]]>",
        "<!x>", "<a b", "<p/>", "</br>", "</p>", "<script><!--<script></script>--></script>", "\r",
    ];

    /// <summary>One piece of markup.</summary>
    private static readonly Gen<string> Piece = Weighted<string>(
        new(
            StartTagWeight,
            Gen.Select(Gen.OneOf(Names), Gen.OneOf(Attributes), Gen.Int[0, 9], Drawn.Of)
                .Select(static (name, attribute, slash) => $"<{name}{attribute}{(slash == 0 ? "/" : string.Empty)}>")),
        new(EndTagWeight, Gen.OneOf(Names).Select(static name => $"</{name}>")),
        new(EndTagWeight, Gen.OneOf(Texts)),
        new(1, Gen.OneOf(Others)));

    /// <summary>Gets markup of every kind, mostly broken.</summary>
    internal static Gen<string> Markup { get; } = Piece.Array[0, MostPieces].Select(string.Concat);

    /// <summary>Gets text of any UTF-16 units.</summary>
    internal static Gen<string> AnyText { get; } = Gen.String[
        Weighted<char>(
            new(PrintableWeight, Gen.Char[' ', '~']),
            new(1, Gen.Char[char.MinValue, char.MaxValue]),
            new(1, Gen.OneOf('&', '<', '>', '"', '\r', '\n', '\0', '\u00A0', '\uD800', '\uDC00', '\uFEFF'))),
        0,
        MostPieces];

    /// <summary>Draws from several generators, each as often as its weight says.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="choices">The generators and their weights.</param>
    /// <returns>The generator.</returns>
    private static Gen<T> Weighted<T>(params WeightedChoice<T>[] choices)
    {
        var drawn = new List<Gen<T>>();
        foreach (var choice in choices)
        {
            for (var copy = 0; copy < choice.Weight; copy++)
            {
                drawn.Add(choice.Values);
            }
        }

        return Gen.OneOf([.. drawn]);
    }

    /// <summary>A generator and how often it is drawn from.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="Weight">How many times in the sum of the weights it is drawn from.</param>
    /// <param name="Values">The generator.</param>
    private readonly record struct WeightedChoice<T>(int Weight, Gen<T> Values);
}
