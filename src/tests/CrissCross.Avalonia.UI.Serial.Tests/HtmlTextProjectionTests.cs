// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks positions in the visible text are matched to positions in the source.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class HtmlTextProjectionTests
{
    /// <summary>Documents whose characters draw more or less than one unit, or are read in unusual ways.</summary>
    private static readonly string[] Unusual =
    [
        "a&NotEqualTilde;z",
        "a&#x1F600;z",
        "a&ampz",
        "a&#65z",
        "a&#0;z",
        "a\0z",
        "a\uFEFFz",
        "<b><p><div class='a>b'>\uFEFF</div></p></b>",
        "<b><b><table><tbody>><tr><td>x</tbody>></table></b></b>",
        "<b><b><h2><svg><![CDATA[&#32;]]></svg></h3></b></b>",
        "</br>a<image src=a>a<button><object>a <3</object>",
        "<textarea>&amp;<b></textarea>",
        "<b><span><i><table><tr>\uFEFF<td>x</td>\uFEFF</tr>\uFEFF</table></span></b>",
        "<b><b><b><svg><text><style>p{color:red}</style></text></svg></b></b></b>",
        "<b><div><svg><text><math><mi><style>.a{font-weight:bold}</style></mi></math></text></svg></b>",
        "<math><svg><desc><style>a</style></desc></svg></math>z",
        "<math><annotation-xml><svg><title><style>a</style></title></svg></annotation-xml></math>z",
        "<math><annotation-xml encoding=text/html><style>a</style></annotation-xml></math>z",
        "<svg></p><style>a</style>z",
        "<svg><font color=red><style>a</style>z",
        "<i><div><table><tr><td></div><plaintext>p</tr></td></tr></table> ",
        "<table><tr><td><textarea></tr></td></textarea>x</td></tr></table>",
        "<b><b><b><svg><![CDATA[\0]]></svg></b></b></b>",
        "<svg>\0</svg><math><mi><![CDATA[\0]]></mi></math>\0z",
        "<xmp>\0</xmp><textarea>\0</textarea>z",
        "<b><div><math>\0</math></b>",
        "<b><div><math>\0a</math></b>",
        "<a href=x><a href=x><table><tr><svg><![CDATA[>]]></svg><td>x</td><svg><![CDATA[>]]></svg></tr><svg><![CDATA[>]]></svg></table></a></a>",
        "<svg><table></table><![CDATA[a>]]>z",
        "<table><tr><math><annotation-xml encoding=text/html></th></<</table><title>t</title><plaintext>p</annotation-xml></math><td>x</td>"
        + "<math><annotation-xml encoding=text/html></th></<</table><title>t</title><plaintext>p</annotation-xml></math></tr>"
        + "<math><annotation-xml encoding=text/html></th></<</table><title>t</title><plaintext>p</annotation-xml></math></table>",
        " \u00A0 <html><body><select><option>o</select></body></html>",
        "<table><tr><td><svg>&nosuch;</td><plaintext>p&#;<math><mi>&amp;</mi></math><input value=v></td></tr></table> ",
        "<span><svg><text>><v:imagedata src=a></v:imagedata><xmp>&amp;<b></xmp><![CDATA[a>b&amp;]]></text></svg></span>",
        "<p><table><tr><p><!-- <p>a</p> --><svg><![CDATA[<style>.a{font-weight:bold}</style>]]></svg><td>x</td>"
        + "<p><!-- <p>a</p> --><svg><![CDATA[<style>.a{font-weight:bold}</style>]]></svg></tr>"
        + "<p><!-- <p>a</p> --><svg><![CDATA[<style>.a{font-weight:bold}</style>]]></svg></table></p>",
        "<span><p><svg><plaintext>p<v:imagedata src=a></v:imagedata><textarea>&amp;<b></textarea></svg></p></span>",
        "<b><svg><text><math><v:imagedata src=a></v:imagedata><!x y=\"a><xmp>&amp;<b></xmp></math></text></svg></b>",
        "<a href=x><table><tr><td></tr><</td>a <3</td></tr></table> </a>",
        "<i><table><caption><table><tr><td>x</td></tr><caption>&#;</table><tr>\r\n<<title>t</title><img src='&#32;'></caption><tr><td>x</td></tr></table>",
        "<b><h1><html><body><iframe>i</iframe></body></html><![CDATA[a>b&amp;]]>&#0;</h1></b>",
        "<i><a href=x><math><mi><head><![CDATA[a>b&amp;]]></head></mi></math></a>",
        "<table><tr><td><svg><![CDATA[a</th>b]]></svg></td></tr></table>z",
        "<svg><![CDATA[&amp;]]></svg>z",
        "<svg></svg><![CDATA[a>b&amp;]]>z",
        "<xmp>&amp;</xmp>z",
        "<b><b><p>\u00E9</<img src=\"a>b\"></p></b></b>", // e acute
        "a<//p>b",
        "<!--a--!>b<!--c-->d",
        "<plaintext>&amp;z",
        "<template><img src=\"a\"></template><img src=\"b\">z",
        "<img src=\"&#32;\">z<img src=\"b\">",
        "<svg><image src=\"a\"></svg><img src=\"b\">z",
        "<table><tr><td><img src=\"a\"></td></tr><caption><img src=\"b\"></caption></table>z",
        "<table><tr><td><table><tr><td><img src=\"a\">b</td></tr></table></td></tr></table>z",
        "<svg><foreignObject><table><caption><h1>></caption><tr><td>x</td></tr></table><![CDATA[a>b&amp;]]></td><template><img src=a>t</template></3></foreignObject></svg>",
        "<noscript>n</noscript><p><br><style>.a{font-weight:bold}</style><plaintext>pa <3<image src=a><html><body>&#65</body></html></3>",
    ];

    /// <summary>Gets the unusual documents.</summary>
    /// <returns>The documents.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> UnusualDocuments() => Unusual;

    /// <summary>Checks the text is the same as the text that the editor draws.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">The visible text, with a bar for each line break.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<a title=\"a>b\">c</a>", "c")]
    [Arguments("<a title='a>b'>c</a>", "c")]
    [Arguments("a < b <b>c</b>", "a < b c")]
    [Arguments("a <3 <b>c</b>", "a <3 c")]
    [Arguments("a <", "a <")]
    [Arguments("a<!-- > -->b", "ab")]
    [Arguments("a<!--b", "a")]
    [Arguments("a&lt;b&amp;c&#65;", "a<b&cA")]
    [Arguments("a & b; &nosuch; &", "a & b; &nosuch; &")]
    [Arguments("<header>a</header><b>b</b>", "ab")]
    [Arguments("<script>a</script>b<style>c</style>", "b")]
    [Arguments("a<script>b", "a")]
    [Arguments("a<script>b</script", "a")]
    [Arguments("a<br/>b", "a|b")]
    [Arguments("<p>a</p><P>b</P>", "a|b|")]
    [Arguments("<title>a</title>b", "b")]
    [Arguments("a<img>b<img src=' '>c", "abc")]
    [Arguments("a&check;b", "a\u2713b")] // check mark
    [Arguments("a<b", "a")]
    [Arguments("a</", "a</")]
    [Arguments("a<!-->b", "ab")]
    [Arguments("<p it's>a</p>", "a|")]
    [Arguments("a\r\nb\rc\nd", "a|b|c|d")]
    [Arguments(" a", " a")]
    [Arguments(" ", " ")]
    [Arguments("a<br style='break-before: page'>b", "a\fb")]
    [Arguments("a<br style='color:red'>b</br>", "a|b|")]
    [Arguments("\n<!DOCTYPE html>\n<html>\n<head>\n<title>t</title></head>\n<body>a</body></html>", "a")]
    [Arguments("<a b= >c</a><a b=\"c", "c")]
    [Arguments("<a b", "")]
    [Arguments("<img src=a><img/src=\"a\"/><img alt=src src = 'a'>", "\uFFFC\uFFFC\uFFFC")]
    [Arguments("<bodyguard>a</bodyguard>", "a")]
    [Arguments("<p> a</p>", " a|")]
    [Arguments("<table> <tr> <td>a</td> <td>b</td> </tr> <tr><td>c</td></tr> </table>", "a\tb|c|")]
    [Arguments("<h1><h1>a</h1></h1>", "|a|")]
    [Arguments("a</table> </td> x", "a  x")]
    [Arguments("<table><tr><td>cell</td></tr></table> <p>para</p>", "cell| para|")]
    [Arguments("<b><h1 title=\"it's\"><b><h1 title=\"it's\">a</h1></b></h1></b>", "a||")]
    [Arguments("<h1><p><b></p>x<h1>y</h1>", "|xy||")]
    [Arguments("<a>1<a>2</a><span><h1><h1>a</span></h1>", "12|a|")]
    [Arguments("<b><b><h1 title=\"it's\"><h1 title=\"it's\">a</h1></h1></b></b>", "|a|")]
    [Arguments("<h1>a<h2>b</h1>c</h2>", "a|b|c")]
    [Arguments("<p>a<p>b", "a|b|")]
    [Arguments("<p>a<div>b</div></p>", "a|b||")]
    [Arguments("a</div></li></h1>b", "ab")]
    [Arguments("<ul><li>a<li>b</ul>c", "a|b|c")]
    [Arguments("<ul><li><p>a<li>b</ul>", "a||b|")]
    [Arguments("<li>a<ul><li>b</ul></li>", "ab||")]
    [Arguments("<p>a<h3>b</h3>", "a|b|")]
    [Arguments("<table><tr><td>a<td>b<tr><td>c</table>", "a\tb|c|")]
    [Arguments("<table><tr><td><p>a</td><td>b</table>", "a|\tb|")]
    [Arguments("<table><td>a</td> <!--x--> <td>b</td></table>", "a\tb|")]
    public async Task Text_IsWhatTheEditorDraws(string html, string expected)
    {
        var text = HtmlTextProjection.Create(html).Text;
        var shown = text.Replace(Environment.NewLine, "|", StringComparison.Ordinal).Replace("\n", "|", StringComparison.Ordinal);
        await Assert.That(shown).IsEqualTo(expected);
        await Assert.That(text).IsEqualTo(Draw(html));
    }

    /// <summary>Checks inline elements, scopes and table parts that close other elements the same way the editor does.</summary>
    /// <param name="html">The document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<a>x<a>y</a>z")]
    [Arguments("<b><p>a</b>b</p>c")]
    [Arguments("<span><div>a</span>b</div>c")]
    [Arguments("<b><div><table><tr><td>a</b>b</td></tr></table></div>")]
    [Arguments("<p><i>a<p>b</i>c")]
    [Arguments("<i><p>a</p></i>b")]
    [Arguments("<p><u>a</p>b</u>c")]
    [Arguments("x</em>y")]
    [Arguments("<button>a<button>b")]
    [Arguments("<p><button></p>a</button>")]
    [Arguments("<ul><li><div>a<li>b</ul>")]
    [Arguments("<ul><li><section>a<li>b</ul>")]
    [Arguments("<dl><dt>a<dd>b</dl>")]
    [Arguments("<p>a<hr>b")]
    [Arguments("<table><thead><tr><th>a</thead><tbody><tr><td>b</table>c")]
    [Arguments("<table><tr><td>a</tr></table></tr>")]
    [Arguments("<div><table><tr><td>a</div>b</td></tr></table>")]
    [Arguments("<!doctype html><p>a<table><tr><td>b</table>")]
    [Arguments("<p>a<table><tr><td>b</table>")]
    [Arguments("<li>a</li></li>b")]
    [Arguments("<object><p>a</object>b</p>")]
    [Arguments("<table><caption><p>a</caption><tr><td>b</table>")]
    [Arguments("<table><caption>Title</caption><tr><td>b</td></tr></table>")]
    [Arguments("<table><tr><td>b</td></tr><caption>late</caption></table>")]
    [Arguments("<table><caption>a</caption>x<tr>y<td>b</td>z</tr>w</table>v")]
    [Arguments("a<table><tr><td>b</td></tr>c<caption>d</caption><tr><td>e</td></tr>f</table>g")]
    [Arguments("<table>x<p>y<tr><td>z</table>")]
    [Arguments("<table><b>x</b> <tr> <td>y</td> </tr> </table>")]
    [Arguments("<table><div>x</div><br><img src=\"a\">&amp;<tr><td>y</table>")]
    [Arguments("<table><tr><td><table><tr><td></table> </td> bc</td></tr></table> </td></tr></table>")]
    [Arguments("<table>1<tr><td><table>2<caption>3</caption><tr><td>4</td></tr></table>5</td></tr>6</table>")]
    [Arguments("<table><caption><table>1<tr><td>2</table>3</caption>4<tr><td>5</table>")]
    [Arguments("<table><div><table>1<tr><td>2</table></div>3<tr><td>4</table>")]
    [Arguments("<table></p><tr><td>a</table>")]
    [Arguments("<table><caption></caption></table>")]
    [Arguments("<caption>a</caption>b")]
    [Arguments("<table><tr><td>a</th> b</td></tr></table>")]
    [Arguments("<table><tr><th>a</td> <b></b></th></tr></table>")]
    [Arguments("<table><tr><td>a</tbody> <b></b></td></tr></table>")]
    [Arguments("<table><tr><td>a</html> <b></b></td></tr></table>")]
    [Arguments("<b><b><table><tr><td>x</td></tr><caption><table><caption>a</caption><tr><td>x</td></tr></table></table></b></b>")]
    public async Task ImpliedEnds_MatchTheEditor(string html) => await Assert.That(HtmlTextProjection.Create(html).Text).IsEqualTo(Draw(html));

    /// <summary>Checks the same for documents of all shapes, including drawings and content misplaced in tables.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomDocument_HasTheTextThatTheEditorDraws()
    {
        Documents().Sample(static source => HtmlTextProjection.Create(source).Text == Draw(source));

        await Assert.That(HtmlTextProjection.Create(null).Length).IsEqualTo(0);
    }

    /// <summary>Checks each drawn character is matched to the source that writes it, in documents of all shapes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomDocument_MatchesEachCharacterToTheSourceThatWritesIt()
    {
        Documents().Sample(static source => FindMisplaced(source).Length == 0);

        await Assert.That(FindMisplaced("<b>ab</b>")).IsEmpty();
    }

    /// <summary>Checks characters that draw more or less than one unit do not move the positions after them.</summary>
    /// <param name="html">The document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(UnusualDocuments))]
    public async Task UnusualCharacters_KeepLaterPositions(string html)
    {
        var projection = HtmlTextProjection.Create(html);

        await Assert.That(FindMisplaced(html)).IsEmpty();
        await Assert.That(projection.Text).IsEqualTo(Draw(html));
    }

    /// <summary>Checks a line ending and a tab have the range of the tag that draws them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddedCharacters_HaveTheRangeOfTheirTag()
    {
        const string html = "<p>a</p><table><tr><td>b</td><td>c</td></tr></table>d<br>e";
        var projection = HtmlTextProjection.Create(html);
        var text = projection.Text;

        await Assert.That(Slice(projection, text.IndexOf(Environment.NewLine, StringComparison.Ordinal), Environment.NewLine.Length)).IsEqualTo("</p>");
        await Assert.That(Slice(projection, text.IndexOf('\t', StringComparison.Ordinal), 1)).IsEqualTo("</td>");
        await Assert.That(Slice(projection, text.LastIndexOf(Environment.NewLine, StringComparison.Ordinal), Environment.NewLine.Length)).IsEqualTo("<br>");
    }

    /// <summary>Checks sources with more characters than there are markers keep their positions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MoreCharactersThanMarkers_KeepTheirPositions()
    {
        var html = $"{new string('a', HtmlDrawnTextMap.MarkerCount)}<b>bc</b>";
        var projection = HtmlTextProjection.Create(html);

        await Assert.That(projection.Length).IsEqualTo(HtmlDrawnTextMap.MarkerCount + "bc".Length);
        await Assert.That(projection.GetSourceRange(projection.Length - 1, 1)).IsEqualTo(new(html.IndexOf('c', StringComparison.Ordinal), 1));
    }

    /// <summary>Checks skipping a head passes over what belongs in it, and stops at what is drawn.</summary>
    /// <param name="source">The document.</param>
    /// <param name="drawn">The first of the source that follows the head.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<head><meta> <!--c--> <?x?> <p>b</p>", "<p>")]
    [Arguments("<head><link rel=a><!DOCTYPE x></head>after", "after")]
    public async Task SkippingAHead_StopsAtWhatIsDrawn(string source, string drawn) =>
        await Assert.That(HtmlMarkup.GetEnd(source, 0)).IsEqualTo(source.IndexOf(drawn, StringComparison.Ordinal));

    /// <summary>Checks ranges and positions outside the text are moved inside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PositionsOutsideTheText_AreMovedInside()
    {
        const int far = 99;
        const string html = "<b>ab</b>";
        var projection = HtmlTextProjection.Create(html);
        var start = html.IndexOf('a', StringComparison.Ordinal);
        var end = start + projection.Length;

        await Assert.That(projection.GetRangeText(0, 0)).IsEmpty();
        await Assert.That(projection.GetRangeText(far, 1)).IsEmpty();
        await Assert.That(projection.GetRangeText(1, far)).IsEqualTo("b");
        await Assert.That(projection.GetSourceRange(-1, far)).IsEqualTo(new(start, projection.Length));
        await Assert.That(projection.GetSourceRange(far, 1)).IsEqualTo(new(end, 0));
        await Assert.That(projection.GetSourceRange(0, 0)).IsEqualTo(new(start, 0));
        await Assert.That(projection.GetSourceInsertionOffset(1)).IsEqualTo(start + 1);
        await Assert.That(HtmlTextProjection.Create("<b></b>").GetSourceRange(1, 1)).IsEqualTo(new(1, 0));
        await Assert.That(HtmlTextProjection.Create("<b></b>").GetRangeText(0, 1)).IsEmpty();
    }

    /// <summary>Makes documents of all shapes.</summary>
    /// <returns>The generator.</returns>
    internal static Gen<string> Documents()
    {
        const int most = 3;
        const int deepest = 4;
        var leaf = Gen.OneOf(
            Gen.OneOf("a", "bc", " ", "\n", "\r\n", "x < y", "\u00E9", "\U0001F600", "a <3", "</", "<", ">", "]]>", "\0", "\uFEFF", "\u00A0", "\uFFFC"), // grinning face emoji
            Gen.OneOf("&amp;", "&#65;", "&#65", "&ampx", "&lt;b&gt;", "&NotEqualTilde;", "&#x1F600;", "&#0;", "&#32;", "&#13;", "&nosuch;", "&", "&#;", "&#x110000;", "&#128;"),
            Gen.OneOf("<br>", "<br/>", "</br>", "<hr>", "</p>", "</div>", "</table>", "</td>", "</th>", "</tr>", "</li>", "</b>", "<p>", "<td>", "<tr>", "<li>"),
            Gen.OneOf("<img src=\"a>b\">", "<img src=a alt=b>", "<img/src=a>", "<img>", "<img src='&#32;'>", "<image src=a>", "<v:imagedata src=a></v:imagedata>"),
            Gen.OneOf("<!-- <p>a</p> -->", "<!--a", "<!x>", "<?x>", "</3>", "<![CDATA[x]]>", "<![CDATA[a>b&amp;]]>", "<!DOCTYPE html>"),
            Gen.OneOf("</<", "<//p>", "</ x=\"a>", "<!x y=\"a>", "<!--a--!>", "<!-->", "--!>"),
            Gen.OneOf("<script>a<b</script>", "<style>p{color:red}</style>", "<style>.a{font-weight:bold}</style>", "<template><img src=a>t</template>", "<textarea>&amp;<b></textarea>"),
            Gen.OneOf("<title>t</title>", "<xmp>&amp;<b></xmp>", "<noscript>n</noscript>", "<iframe>i</iframe>", "<select><option>o</select>", "<input value=v>", "<b a='", "<plaintext>p"));
        var wrapper = Gen.OneOf(
            Gen.OneOf("<b>|</b>", "<i>|", "<a href=x>|</a>", "<span>|</span>", "<p>|</p>", "<div class='a>b'>|</div>", "<header>|</header>", "<h1 title=\"it's\">|</h1>"),
            Gen.OneOf("<h2>|</h3>", "<p>|", "<div>|"),
            Gen.OneOf("<h1>|", "<li>|", "</p>|</div></h2></li>", "<ul><li>|</li></ul>", "<ol><li>|<li>x</ol>", "<section\n>|</section >", "<pre>\n|</pre>", "<button>|", "<object>|</object>"),
            Gen.OneOf("<table><tr><td>|</td></tr></table> ", "<table> <tbody> <tr> <th>|</th> <td>x</td> </tr> </tbody> </table> y", "<table><caption>|</caption><tr><td>x</td></tr></table>"),
            Gen.OneOf("<table><tr><td>x</td></tr><caption>|</table>", "<table>|<tr><td>x</td></tr></table>", "<table><tr>|<td>x</td>|</tr>|</table>", "<table><tbody>|<tr><td>x</tbody>|</table>"),
            Gen.OneOf("<svg>|</svg>", "<svg><![CDATA[|]]></svg>", "<svg><text>|</text></svg>", "<svg><foreignObject>|</foreignObject></svg>", "<svg>|", "<math><mi>|</mi></math>"),
            Gen.OneOf("<math>|</math>", "<math><annotation-xml>|</annotation-xml></math>", "<math><annotation-xml encoding=text/html>|</annotation-xml></math>", "<font color=red>|</font>"),
            Gen.OneOf("<head>|</head>", "<html><body>|</body></html>", "<body>|", "<!DOCTYPE html><p>|", " |"));
        return Gen.Recursive<string>((depth, self) => depth >= deepest
            ? leaf
            : Gen.OneOf(
                leaf,
                Gen.Select(wrapper, self, static (outer, inner) => outer.Replace("|", inner, StringComparison.Ordinal)),
                self.Array[1, most].Select(string.Concat)));
    }

    /// <summary>Gets the source of part of the visible text.</summary>
    /// <param name="projection">The projection.</param>
    /// <param name="start">The start in the visible text.</param>
    /// <param name="length">The number of characters.</param>
    /// <returns>The source.</returns>
    private static string Slice(HtmlTextProjection projection, int start, int length)
    {
        var (from, count) = projection.GetSourceRange(start, length);
        return projection.Source[from..(from + count)];
    }

    /// <summary>Lists the drawn characters that are matched to source that does not write them.</summary>
    /// <param name="html">The document.</param>
    /// <returns>A line for each one.</returns>
    private static string FindMisplaced(string html)
    {
        var projection = HtmlTextProjection.Create(html);
        var found = new StringBuilder();
        for (var index = 0; index < projection.Length; index++)
        {
            var character = projection.Text[index];
            var (start, length) = projection.GetSourceRange(index, 1);
            var source = html[start..(start + length)];
            if (!Writes(source, character))
            {
                _ = found.Append(index).Append(": ").Append((int)character).Append(" from ").AppendLine(source);
            }
        }

        return found.ToString();
    }

    /// <summary>Determines whether a piece of source can be what draws a character.</summary>
    /// <param name="source">The source.</param>
    /// <param name="character">The drawn character.</param>
    /// <returns><see langword="true"/> when it can.</returns>
    private static bool Writes(string source, char character) => character switch
    {
        '\r' or '\n' or '\t' or '\f' or ' ' => source.Length == 0 || "<& \r\n\t\f".Contains(source[0], StringComparison.Ordinal),
        '\uFFFC' => source.StartsWith('<') || source.StartsWith('&') || source == "\uFFFC",
        '\uFFFD' => source.Length > 0,
        _ => source.StartsWith('&') || source == character.ToString(),
    };

    /// <summary>Gets the text that the editor draws.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The text.</returns>
    private static string Draw(string html)
    {
        var text = new StringBuilder();
        foreach (var segment in HtmlContentParser.Parse(html))
        {
            _ = text.Append(segment.IsImage ? "\uFFFC" : segment.Text);
        }

        return text.ToString();
    }
}
