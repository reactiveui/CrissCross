// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlTreeBuilder"/>.</summary>
public sealed class HtmlTreeBuilderTests
{
    /// <summary>More formatting elements than the limit lets there be.</summary>
    private const int MostCopies = 10;

    /// <summary>A limit of four open elements.</summary>
    private const int FourOpen = 4;

    /// <summary>A limit of three open elements.</summary>
    private const int ThreeOpen = 3;

    /// <summary>Checks the elements that are left out are made.</summary>
    /// <param name="html">The source.</param>
    /// <param name="expected">The markup of the document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "<html><head></head><body></body></html>")]
    [Arguments("a", "<html><head></head><body>a</body></html>")]
    [Arguments("  <!--c-->  a", "<!--c--><html><head></head><body>a</body></html>")]
    [Arguments(
        "<!DOCTYPE html><!--c--><html a=1><!--d--><head><!--e--></head><!--f--><body></body><!--g--></html><!--h-->",
        "<!DOCTYPE html><!--c--><html a=\"1\"><!--d--><head><!--e--></head><!--f--><body></body><!--g--></html><!--h-->")]
    [Arguments("</x></head></body></html></br>", "<html><head></head><body><br></body></html>")]
    [Arguments("<head></x></head> </x> <body>a</body> b", "<html><head></head>  <body>a b</body></html>")]
    [Arguments("<html><html b=2><body c=3><body c=4 d=5>", "<html b=\"2\"><head></head><body c=\"3\" d=\"5\"></body></html>")]
    [Arguments(
        "<title>a<b></title><meta><link><base><basefont><bgsound><style>x</style><script>y</script><noframes><p></noframes>",
        "<html><head><title>a&lt;b&gt;</title><meta><link><base><basefont><bgsound><style>x</style><script>y</script><noframes><p></noframes></head><body></body></html>")]
    [Arguments("<head><noscript><link><!--c--> <meta><head><noscript></x></noscript></head>", "<html><head><noscript><link><!--c--> <meta></noscript></head><body></body></html>")]
    [Arguments("<head><noscript></br>", "<html><head><noscript></noscript></head><body><br></body></html>")]
    [Arguments("<head><noscript><!DOCTYPE x><html a=1>b", "<html a=\"1\"><head><noscript></noscript></head><body>b</body></html>")]
    [Arguments("<head></head><meta><!DOCTYPE x><head></template><p>a", "<html><head><meta></head><body><p>a</p></body></html>")]
    [Arguments(
        "<frameset><frame><frameset><frame></frameset><noframes>a</noframes> x<p></frameset> y</html> z<!--c--><noframes>b</noframes>",
        "<html><head></head><frameset><frame><frameset><frame></frameset><noframes>a</noframes> </frameset>  <noframes>b</noframes></html><!--c-->")]
    [Arguments("<p> </p><frameset>", "<html><head></head><frameset></frameset></html>")]
    [Arguments("<div></div><frameset><frame>", "<html><head></head><frameset><frame></frameset></html>")]
    [Arguments("<body></body></html><!DOCTYPE x><html a=1><p>b</body></html>c", "<html a=\"1\"><head></head><body><p>bc</p></body></html>")]
    [Arguments("<template><!DOCTYPE x>a</template>", "<html><head><template>a</template></head><body></body></html>")]
    [Arguments("<p>a</body><!DOCTYPE x>", "<html><head></head><body><p>a</p></body></html>")]
    [Arguments("a</body><html lang=x>", "<html lang=\"x\"><head></head><body>a</body></html>")]
    [Arguments("<frameset></frameset><noframes>x</noframes>", "<html><head></head><frameset></frameset><noframes>x</noframes></html>")]
    [Arguments("<frameset></frameset></html><html a=b><p>", "<html a=\"b\"><head></head><frameset></frameset></html>")]
    [Arguments("<frameset></frameset></html><noframes>x</noframes>", "<html><head></head><frameset></frameset><noframes>x</noframes></html>")]
    [Arguments("<!DOCTYPE html", "<!DOCTYPE html><html><head></head><body></body></html>")]
    [Arguments("<head></head><template>a</template>b", "<html><head><template>a</template></head><body>b</body></html>")]
    [Arguments("<head><!DOCTYPE x><html a=1><head><title>t</title>", "<html a=\"1\"><head><title>t</title></head><body></body></html>")]
    [Arguments("<head></head><html b=2><body>", "<html b=\"2\"><head></head><body></body></html>")]
    [Arguments("<head><noscript><!DOCTYPE x></noscript>", "<html><head><noscript></noscript></head><body></body></html>")]
    [Arguments("<head><noscript><p>a", "<html><head><noscript></noscript></head><body><p>a</p></body></html>")]
    [Arguments("<head><noscript>", "<html><head><noscript></noscript></head><body></body></html>")]
    [Arguments("<head><noscript><noscript><head></noscript>a", "<html><head><noscript></noscript></head><body>a</body></html>")]
    [Arguments("<frameset><html a=1></frameset>", "<html a=\"1\"><head></head><frameset></frameset></html>")]
    [Arguments(
        "<table><colgroup><!DOCTYPE x><html a=1></colgroup></table>",
        "<html a=\"1\"><head></head><body><table><colgroup></colgroup></table></body></html>")]
    public async Task Process_MakesTheElementsThatAreLeftOut(string html, string expected) =>
        await Assert.That(HtmlDocumentParser.Parse(html).ToHtml()).IsEqualTo(expected);

    /// <summary>Checks elements that are left open, closed twice or closed out of order.</summary>
    /// <param name="html">The content of the body.</param>
    /// <param name="expected">The markup of the body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p>a<p>b<div>c</p>d", "<p>a</p><p>b</p><div>c<p></p>d</div>")]
    [Arguments("<b><i>a</b>b</i>c", "<b><i>a</i></b><i>b</i>c")]
    [Arguments("<b><p>a</b>b</p>", "<b></b><p><b>a</b>b</p>")]
    [Arguments("<a href=1><div>x<a href=2>y", "<a href=\"1\"></a><div><a href=\"1\">x</a><a href=\"2\">y</a></div>")]
    [Arguments("<b><b><b><b>x<p>y", "<b><b><b><b>x<p>y</p></b></b></b></b>")]
    [Arguments("<p><b><b><b><b></p>x", "<p><b><b><b><b></b></b></b></b></p><b><b><b>x</b></b></b>")]
    [Arguments("<b><em><span><u><s><i><div></b>x", "<b><em><span><u><s><i></i></s></u></span></em></b><u><s><i><div><b></b>x</div></i></s></u>")]
    [Arguments("<nobr>a<nobr>b", "<nobr>a</nobr><nobr>b</nobr>")]
    [Arguments("<ul><li>a<li>b<ol><li>c</ol></ul>", "<ul><li>a</li><li>b<ol><li>c</li></ol></li></ul>")]
    [Arguments("<dl><dt>a<dd>b<div><dt>c</dl>", "<dl><dt>a</dt><dd>b<div></div></dd><dt>c</dt></dl>")]
    [Arguments("<h1>a<h2>b</h3>c", "<h1>a</h1><h2>b</h2>c")]
    [Arguments("</h1></li></dd></p></br>", "<p></p><br>")]
    [Arguments("<li>a</li><dd>b</dd><h4>c</h4>", "<li>a</li><dd>b</dd><h4>c</h4>")]
    [Arguments("<pre>\n\na</pre><listing>\nb</listing><textarea>\nc</textarea>d", "<pre>\n\na</pre><listing>b</listing><textarea>c</textarea>d")]
    [Arguments("<form><div><form>a</form>b</form>c", "<form><div>abc</div></form>")]
    [Arguments("<object><b></object>a<applet></applet><marquee></marquee></object>", "<object><b></b></object>a<applet></applet><marquee></marquee>")]
    [Arguments("<button>a<button>b</button></button><address></address></center>", "<button>a</button><button>b</button><address></address>")]
    [Arguments("<span><div></span>a", "<span><div>a</div></span>")]
    [Arguments("<x><p></x>a", "<x><p>a</p></x>")]
    [Arguments("<x><y></x>a", "<x><y></y></x>a")]
    [Arguments("<plaintext></plaintext><p>", "<plaintext></plaintext><p></plaintext>")]
    [Arguments(
        "<image src=a><br></br><input><input type=HIDDEN><keygen><area><wbr><embed><param><source><track>",
        "<img src=\"a\"><br><br><input><input type=\"HIDDEN\"><keygen><area><wbr><embed><param><source><track>")]
    [Arguments("<p><hr><select><option>a<hr><optgroup><option>b<select>c", "<p></p><hr><select><option>a</option><hr><optgroup><option>b</option></optgroup></select>c")]
    [Arguments("<select><input><option><option></select>", "<select></select><input><option></option><option></option>")]
    [Arguments("<ruby>a<rb>b<rp>c<rt>d<rtc>e<rt>f</ruby>", "<ruby>a<rb>b</rb><rp>c</rp><rt>d</rt><rtc>e<rt>f</rt></rtc></ruby>")]
    [Arguments("<xmp><b></xmp><iframe><b></iframe><noembed><b></noembed><noscript><b></b></noscript>", "<xmp><b></xmp><iframe><b></iframe><noembed><b></noembed><noscript><b></b></noscript>")]
    [Arguments("a<frame><head><td>b</td><col></frameset>", "ab")]
    [Arguments("x\0y", "xy")]
    [Arguments("<svg><![CDATA[a\r\nb\rc]]></svg>", "<svg>a\nb\nc</svg>")]
    [Arguments("<p>a<button><p>b</button>c", "<p>a<button><p>b</p></button>c</p>")]
    [Arguments("<ol><li><p>a<li>b</ol><ul><li>c<ul><li>d</ul><li>e", "<ol><li><p>a</p></li><li>b</li></ol><ul><li>c<ul><li>d</li></ul></li><li>e</li></ul>")]
    [Arguments("<b>a\0b", "<b>ab</b>")]
    [Arguments("<svg><g></p>", "<svg><g></g></svg><p></p>")]
    [Arguments("<svg><g></li>", "<svg><g></g></svg>")]
    [Arguments("<ol><li>a<ol><li>b</ol>c</ol>", "<ol><li>a<ol><li>b</li></ol>c</li></ol>")]
    [Arguments("<b><b><b><b>x</b></b></b></b>y", "<b><b><b><b>x</b></b></b></b>y")]
    [Arguments("<p><!DOCTYPE x>a", "<p>a</p>")]
    [Arguments("<template><div>a", "<template><div>a</div></template>")]
    [Arguments(
        "<b><div><div><div><div><div><div><div><div><div><div>x</b>y",
        "<b></b><div><b></b><div><b></b><div><b></b><div><b></b><div><b></b><div><b></b><div><b></b><div><b><div><div>xy</div></div></b>"
        + "</div></div></div></div></div></div></div></div>")]
    [Arguments("<h1>a</h2>b<div><h3>c</div></h3>", "<h1>a</h1>b<div><h3>c</h3></div>")]
    [Arguments("<a/>b<br/ >", "<a>b<br></a>")]
    [Arguments("<svg><desc><b>x</b></desc><title><mglyph></mglyph></title></svg>", "<svg><desc><b>x</b></desc><title><mglyph></mglyph></title></svg>")]
    [Arguments(
        "<math><mi><mglyph></mglyph><malignmark></malignmark><b>y</b></mi><annotation-xml><svg></svg></annotation-xml></math>",
        "<math><mi><mglyph></mglyph><malignmark></malignmark><b>y</b></mi><annotation-xml><svg></svg></annotation-xml></math>")]
    [Arguments(
        "<applet><b>a</applet>b<marquee><i>c</marquee>d<object><u>e</object>f",
        "<applet><b>a</b></applet>b<marquee><i>c</i></marquee>d<object><u>e</u></object>f")]
    [Arguments("<b><p>a</b>b</p>c<i><div><p>d</i>e", "<b></b><p><b>a</b>b</p>c<i></i><div><i></i><p><i>d</i>e</p></div>")]
    public async Task Process_RecoversInTheBody(string html, string expected) =>
        await Assert.That(HtmlDocumentParser.Parse($"<body>{html}").Body!.InnerHtml).IsEqualTo(expected);

    /// <summary>Checks the parts of tables.</summary>
    /// <param name="html">The content of the body.</param>
    /// <param name="expected">The markup of the body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<table><tr><td>a</table>b", "<table><tbody><tr><td>a</td></tr></tbody></table>b")]
    [Arguments("<table>a<b>c<tr>d</table>", "a<b>c</b><b>d</b><table><tbody><tr></tr></tbody></table>")]
    [Arguments("<table> <tr> <td> </td> </tr> </table>", "<table> <tbody><tr> <td> </td> </tr> </tbody></table>")]
    [Arguments(
        "<table><caption>a<p>b</caption><colgroup><col><!--c--> </colgroup><col><thead><th>d<tfoot><td>e</table>",
        "<table><caption>a<p>b</p></caption><colgroup><col><!--c--> </colgroup><colgroup><col></colgroup><thead><tr><th>d</th></tr></thead><tfoot><tr><td>e</td></tr></tfoot></table>")]
    [Arguments("<table><caption></table>a", "<table><caption></caption></table>a")]
    [Arguments("<table><caption><td></body></caption></x>a", "<table><caption></caption><tbody><tr><td>a</td></tr></tbody></table>")]
    [Arguments("<table><colgroup></col></colgroup></colgroup><colgroup>x</table>", "x<table><colgroup></colgroup><colgroup></colgroup></table>")]
    [Arguments("<table><colgroup><template></template><html></table>", "<table><colgroup><template></template></colgroup></table>")]
    [Arguments("<table><table></table></table>a", "<table></table><table></table>a")]
    [Arguments(
        "<table><input type=hidden><input><form></form><style></style><script></script></body></tr></table>",
        "<input><table><input type=\"hidden\"><form></form><style></style><script></script></table>")]
    [Arguments("<table><tbody></tbody></tbody><tbody><caption></caption></table>", "<table><tbody></tbody><tbody></tbody><caption></caption></table>")]
    [Arguments("<table><tbody></table><table><tr></tbody><tr></table>", "<table><tbody></tbody></table><table><tbody><tr></tr></tbody><tbody><tr></tr></tbody></table>")]
    [Arguments("<table><tr><tr></tr></tr></td><col></table>", "<table><tbody><tr></tr><tr></tr></tbody><colgroup><col></colgroup></table>")]
    [Arguments("<table><tr><td><p>a<td>b</th></tr>c</table>", "c<table><tbody><tr><td><p>a</p></td><td>b</td></tr></tbody></table>")]
    [Arguments("<table><tr><td></tbody></table>", "<table><tbody><tr><td></td></tr></tbody></table>")]
    [Arguments("<table><tr><td></body></colgroup><th></table>a", "<table><tbody><tr><td></td><th></th></tr></tbody></table>a")]
    [Arguments("<table><td><table></td></tr></table></table>", "<table><tbody><tr><td><table></table></td></tr></tbody></table>")]
    [Arguments("<table></p><b></table>", "<p></p><b></b><table></table>")]
    [Arguments("<table><form><form></table>", "<table><form></form></table>")]
    [Arguments("<template><table><form></table></template>", "<template><table></table></template>")]
    [Arguments("<table><caption>a</table>b", "<table><caption>a</caption></table>b")]
    [Arguments("<table><caption>a</body></caption></table>", "<table><caption>a</caption></table>")]
    [Arguments("<table><colgroup>", "<table><colgroup></colgroup></table>")]
    [Arguments("<table>\0a</table>", "a<table></table>")]
    [Arguments("<table>a\0b</table>", "ab<table></table>")]
    [Arguments("<table>\0</table>", "<table></table>")]
    [Arguments("<table><!DOCTYPE x><tr><td>a", "<table><tbody><tr><td>a</td></tr></tbody></table>")]
    [Arguments("<table><tbody><tr></thead><td>a</thead>b</table>", "<table><tbody><tr><td>ab</td></tr></tbody></table>")]
    [Arguments("<template><table><tr><td>a</template>b", "<template><table><tbody><tr><td>a</td></tr></tbody></table></template>b")]
    [Arguments("<table> \0 </table>", "<table>  </table>")]
    public async Task Process_PutsContentWhereTablesKeepIt(string html, string expected) =>
        await Assert.That(HtmlDocumentParser.Parse($"<!DOCTYPE html><body>{html}").Body!.InnerHtml).IsEqualTo(expected);

    /// <summary>Checks the content of templates.</summary>
    /// <param name="html">The content of the body.</param>
    /// <param name="expected">The markup of the body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<template><tr><td>a</td></tr></template>", "<template><tr><td>a</td></tr></template>")]
    [Arguments("<template><col></template><template><caption></caption></template>", "<template><col></template><template><caption></caption></template>")]
    [Arguments("<template><td></td></template><template><div></div><!--c--> x</template>", "<template><td></td></template><template><div></div><!--c--> x</template>")]
    [Arguments("<template><template><p>a</template></template></template>b", "<template><template><p>a</p></template></template>b")]
    [Arguments("<template><form><form></form></form></template>", "<template><form><form></form></form></template>")]
    [Arguments("<template></div><html a=1><body b=2><frameset><!DOCTYPE x>", "<template></template>")]
    [Arguments("<table><template><tr></tr></template></table>", "<table><template><tr></tr></template></table>")]
    public async Task Process_KeepsTemplateContentApart(string html, string expected)
    {
        var body = HtmlDocumentParser.Parse($"<body>{html}").Body!;
        var templates = body.FindAll(new HtmlMatch("template"));

        using (Assert.Multiple())
        {
            await Assert.That(body.InnerHtml).IsEqualTo(expected);
            await Assert.That(templates.Count).IsGreaterThan(0);
            await Assert.That(templates.TrueForAll(static template => template is { FirstChild: null, TemplateContent: not null })).IsTrue();
        }
    }

    /// <summary>Checks drawings and formulas.</summary>
    /// <param name="html">The content of the body.</param>
    /// <param name="expected">The tree below the body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<svg><g/><clippath></clippath></svg>a", "body(svg:svg(svg:g(),svg:clipPath()),\"a\")")]
    [Arguments("<svg viewbox=1 xlink:href=2><foreignobject><p>a</p></foreignobject></svg>", "body(svg:svg viewBox=1 xlink:href=2(svg:foreignObject(p(\"a\"))))")]
    [Arguments("<math definitionurl=1><mi><b>a</b><mglyph/></mi></math>", "body(math:math definitionURL=1(math:mi(b(\"a\"),math:mglyph())))")]
    [Arguments(
        "<math><annotation-xml encoding=TEXT/HTML><div></div></annotation-xml><annotation-xml><svg></svg></annotation-xml></math>",
        "body(math:math(math:annotation-xml encoding=TEXT/HTML(div()),math:annotation-xml(svg:svg())))")]
    [Arguments("<math><annotation-xml encoding=application/xhtml+xml><i></i></annotation-xml></math>", "body(math:math(math:annotation-xml encoding=application/xhtml+xml(i())))")]
    [Arguments("<svg><font></font><font color=1></font>", "body(svg:svg(svg:font()),font color=1())")]
    [Arguments("<svg><g><font face=1>", "body(svg:svg(svg:g()),font face=1())")]
    [Arguments("<svg><font size=1></svg>", "body(svg:svg(),font size=1())")]
    [Arguments("<svg><g></p>", "body(svg:svg(svg:g()),p())")]
    [Arguments("<svg></br>", "body(svg:svg(),br())")]
    [Arguments("<svg><g><g></svg>a", "body(svg:svg(svg:g(svg:g())),\"a\")")]
    [Arguments("<div><svg><g></div>a", "body(div(svg:svg(svg:g())),\"a\")")]
    [Arguments("<svg></x></svg>", "body(svg:svg())")]
    [Arguments("<svg>\0<![CDATA[<b>\0]]><![CDATA[]]></svg>", "body(svg:svg(\"\uFFFD<b>\uFFFD\"))")]
    [Arguments("<![CDATA[a]]>", "body(![CDATA[a]])")]
    public async Task Process_ReadsDrawingsAndFormulas(string html, string expected) =>
        await Assert.That(HtmlTreeText.Write(HtmlDocumentParser.Parse($"<body>{html}").Body!)).IsEqualTo(expected);

    /// <summary>Checks a table after a paragraph depends on the document type.</summary>
    /// <param name="html">The source.</param>
    /// <param name="expected">The tree of the body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p><table>", "body(p(table()))")]
    [Arguments("<!DOCTYPE html><p><table>", "body(p(),table())")]
    public async Task Process_FollowsTheQuirksOfTheDocumentType(string html, string expected) =>
        await Assert.That(HtmlTreeText.Write(HtmlDocumentParser.Parse(html).Body!)).IsEqualTo(expected);

    /// <summary>Checks markup read inside an element is read as part of it.</summary>
    /// <param name="context">The element.</param>
    /// <param name="html">The markup.</param>
    /// <param name="expected">The markup of the element afterwards.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("div", "<td>a</td><p>b", "<div>a<p>b</p></div>")]
    [Arguments("table", "<td>a</td>", "<table><tbody><tr><td>a</td></tr></tbody></table>")]
    [Arguments("tr", "<td>a</td></tr></table>", "<tr><td>a</td></tr>")]
    [Arguments("tbody", "<tr></tr></tbody>", "<tbody><tr></tr></tbody>")]
    [Arguments("thead", "<td></td>", "<thead><tr><td></td></tr></thead>")]
    [Arguments("td", "<td>a</td></td>b", "<td>ab</td>")]
    [Arguments("th", "a", "<th>a</th>")]
    [Arguments("caption", "a</caption><tr>b", "<caption>ab</caption>")]
    [Arguments("colgroup", "<col>a<div></colgroup>", "<colgroup><col></colgroup>")]
    [Arguments("colgroup", "a b<col>", "<colgroup> <col></colgroup>")]
    [Arguments("xmp", "<b>", "<xmp><b></xmp>")]
    [Arguments("iframe", "<b>", "<iframe><b></iframe>")]
    [Arguments("noembed", "<b>", "<noembed><b></noembed>")]
    [Arguments("noframes", "<b>", "<noframes><b></noframes>")]
    [Arguments("div", "<p>a<p>b", "<div><p>a</p><p>b</p></div>")]
    [Arguments("select", "<option>a<input><select><textarea></textarea>", "<select><option>a<textarea></textarea></option></select>")]
    [Arguments("textarea", "<b>&amp;</textarea>", "<textarea>&lt;b&gt;&amp;&lt;/textarea&gt;</textarea>")]
    [Arguments("title", "<b>", "<title>&lt;b&gt;</title>")]
    [Arguments("style", "<b>&amp;", "<style><b>&amp;</style>")]
    [Arguments("script", "a</script>", "<script>a</script></script>")]
    [Arguments("plaintext", "</plaintext>", "<plaintext></plaintext></plaintext>")]
    [Arguments("template", "<td>a</td>", "<template><td>a</td></template>")]
    [Arguments("head", "<meta><p>", "<head><meta><p></p></head>")]
    [Arguments("html", "<p>a</body></html><!--c-->b", "<html><head></head><body><p>ab</p></body><!--c--></html>")]
    [Arguments("frameset", "<frame></frameset></frameset>", "<frameset><frame></frameset>")]
    [Arguments("form", "<form></form>a", "<form>a</form>")]
    [Arguments("body", "<body a=1>b", "<body>b</body>")]
    public async Task StartFragment_ReadsContentAsPartOfTheElement(string context, string html, string expected)
    {
        var element = HtmlDocumentParser.Parse(string.Empty).CreateElement(context);

        element.InnerHtml = html;

        await Assert.That(element.OuterHtml).IsEqualTo(expected);
    }

    /// <summary>Checks a fragment inside a drawing is read as part of the drawing, and leaves it at a tag of HTML.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartFragment_ReadsInsideADrawing()
    {
        var element = HtmlDocumentParser.Parse("<svg><g></g></svg>").Body!.FirstElementChild!.FirstElementChild!;

        element.InnerHtml = "<circle/><p>a</p></g>";

        await Assert.That(HtmlTreeText.Write(element)).IsEqualTo("svg:g(svg:circle(),p(\"a\"))");
    }

    /// <summary>Checks a fragment in a form ignores another form, and one in a standards document closes a paragraph at a table.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartFragment_FollowsTheElementsAroundTheContext()
    {
        var document = HtmlDocumentParser.Parse("<!--c--><!DOCTYPE html><form><div></div></form>");
        var div = document.Body!.FirstElementChild!.FirstElementChild!;

        div.InnerHtml = "<form></form><p><table></table>";

        await Assert.That(div.InnerHtml).IsEqualTo("<p></p><table></table>");
    }

    /// <summary>Checks elements past the limit are put beside the innermost one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Process_KeepsToTheDepthLimit()
    {
        await Assert.That(HtmlDocumentParser.Parse("<div><div><div>x", ThreeOpen).Body!.InnerHtml).IsEqualTo("<div></div><div></div><div>x</div>");
        await Assert.That(HtmlDocumentParser.Parse("<template><template><template>x", 1).Head!.InnerHtml)
            .IsEqualTo("<template></template><template></template><template>x</template>");
        await Assert.That(HtmlDocumentParser.Parse("<svg><g><g><g>", ThreeOpen).Body!.InnerHtml).IsEqualTo("<svg></svg><g></g><g></g><g></g>");
    }

    /// <summary>Checks many formatting elements in effect are limited with the depth.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Process_LimitsTheFormattingElementsThatAreReopened()
    {
        var body = HtmlDocumentParser.Parse("<p><b a=1><b a=2><b a=3><b a=4></p>x", FourOpen).Body!;

        await Assert.That(body.FindAll(new HtmlMatch("b")).Count).IsLessThan(MostCopies);
    }
}
