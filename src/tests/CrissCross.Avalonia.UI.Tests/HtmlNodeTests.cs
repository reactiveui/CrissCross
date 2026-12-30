// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlNode"/>.</summary>
public sealed class HtmlNodeTests
{
    /// <summary>An attribute without a value.</summary>
    private const string Empty = "data-b";

    /// <summary>An attribute with a value.</summary>
    private const string Second = "data-a";

    /// <summary>The number of nodes below the document of the search test.</summary>
    private const int Nodes = 9;

    /// <summary>Two of something.</summary>
    private const int Pair = 2;

    /// <summary>Checks the parts of a document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Body_IsFoundWithTheHeadAndRoot()
    {
        var document = HtmlDocumentParser.Parse("<!--c--><p>a</p>");

        await Assert.That(document.Kind).IsEqualTo(HtmlNodeKind.Document);
        await Assert.That(document.Owner).IsNull();
        await Assert.That(document.Document).IsSameReferenceAs(document);
        await Assert.That(document.DocumentElement!.LocalName).IsEqualTo("html");
        await Assert.That(document.Head!.TagName).IsEqualTo("HEAD");
        await Assert.That(document.Body!.DocumentElement).IsSameReferenceAs(document.DocumentElement);
        await Assert.That(document.Body!.Owner).IsSameReferenceAs(document);
        await Assert.That(HtmlDocumentParser.Parse("<frameset>").Body!.LocalName).IsEqualTo("frameset");
        await Assert.That(HtmlNode.CreateDocument().Body).IsNull();
        await Assert.That(HtmlNode.CreateDocument().Head).IsNull();
    }

    /// <summary>Checks the names of elements of HTML and of drawings, and of nodes that have none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TagName_IsInCapitalsForHtmlOnly()
    {
        var document = HtmlDocumentParser.Parse("<v:imagedata></v:imagedata><svg><clippath/></svg>a");
        var word = document.Body!.FirstElementChild!;
        var clip = word.NextElementSibling!.FirstElementChild!;

        await Assert.That(word.TagName).IsEqualTo("V:IMAGEDATA");
        await Assert.That(word.IsHtmlElement).IsTrue();
        await Assert.That(clip.TagName).IsEqualTo("clipPath");
        await Assert.That(clip.Namespace).IsEqualTo(HtmlNamespaceKind.Svg);
        await Assert.That(clip.IsHtmlElement).IsFalse();
        await Assert.That(document.TagName).IsEmpty();
        await Assert.That(document.LocalName).IsEmpty();
        await Assert.That(document.Tag).IsEqualTo(HtmlTag.Unknown);
        await Assert.That(document.Namespace).IsEqualTo(HtmlNamespaceKind.Html);
    }

    /// <summary>Checks elements, text and comments are made and moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertBefore_MovesNodes()
    {
        var document = HtmlDocumentParser.Parse("<div><b>1</b><i>2</i></div><p></p>");
        var div = document.Body!.FirstElementChild!;
        var paragraph = div.NextElementSibling!;
        var bold = div.FirstElementChild!;
        var italic = bold.NextElementSibling!;

        _ = div.InsertBefore(italic, bold);
        _ = div.InsertBefore(italic, italic);
        _ = paragraph.AppendChild(document.CreateText("x"));
        _ = paragraph.InsertBefore(document.CreateElement("BR"), paragraph.FirstChild);

        await Assert.That(document.Body.InnerHtml).IsEqualTo("<div><i>2</i><b>1</b></div><p><br>x</p>");
        await Assert.That(italic.ParentElement).IsSameReferenceAs(div);
        await Assert.That(italic.NextSibling).IsSameReferenceAs(bold);
        await Assert.That(bold.PreviousSibling).IsSameReferenceAs(italic);
        await Assert.That(div.LastChild).IsSameReferenceAs(bold);
        await Assert.That(document.DocumentElement!.ParentElement).IsNull();
        await Assert.That(document.DocumentElement.Parent).IsSameReferenceAs(document);
    }

    /// <summary>Checks a node cannot be put inside itself or before a node that is elsewhere.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertBefore_RefusesALoopAndAStranger()
    {
        var document = HtmlDocumentParser.Parse("<div><b></b></div>");
        var div = document.Body!.FirstElementChild!;
        var bold = div.FirstElementChild!;

        await Assert.That(() => bold.AppendChild(div)).Throws<InvalidOperationException>();
        await Assert.That(() => div.AppendChild(div)).Throws<InvalidOperationException>();
        await Assert.That(() => div.InsertBefore(document.CreateElement("i"), document.Body)).Throws<InvalidOperationException>();
        await Assert.That(() => div.AppendChild(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => div.ReplaceChild(bold, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks nodes are replaced, unwrapped and removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceChild_PutsANodeWhereAnotherWas()
    {
        var document = HtmlDocumentParser.Parse("<div><b>1<u>2</u></b><i>3</i>4</div>");
        var div = document.Body!.FirstElementChild!;
        var bold = div.FirstElementChild!;
        var italic = bold.NextElementSibling!;

        _ = div.ReplaceChild(italic, italic);
        _ = div.ReplaceChild(document.CreateElement("br"), italic);
        bold.Unwrap();
        italic.Unwrap();
        italic.Remove();

        await Assert.That(div.InnerHtml).IsEqualTo("1<u>2</u><br>4");
        await Assert.That(italic.Parent).IsNull();
        await Assert.That(italic.TextContent).IsEqualTo("3");
        div.RemoveChildren();
        await Assert.That(div.FirstChild).IsNull();
        await Assert.That(div.LastChild).IsNull();
    }

    /// <summary>Checks the content of a template moves as the nodes it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppendChild_MovesTheNodesOfTemplateContent()
    {
        var document = HtmlDocumentParser.Parse("<template><b></b>x</template><div></div>");
        var template = document.Head!.FirstElementChild!;
        var content = template.TemplateContent!;

        _ = document.Body!.FirstElementChild!.AppendChild(content);

        await Assert.That(document.Body.InnerHtml).IsEqualTo("<div><b></b>x</div>");
        await Assert.That(content.FirstChild).IsNull();
        await Assert.That(content.Kind).IsEqualTo(HtmlNodeKind.Fragment);
        await Assert.That(document.Body.TemplateContent).IsNull();
    }

    /// <summary>Checks a copy has the same markup and is apart from the original.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clone_CopiesANodeAloneOrWithWhatItHolds()
    {
        var document = HtmlDocumentParser.Parse("<!DOCTYPE html><div a=1><template><i>2</i></template><!--3-->4<svg></svg></div>");
        var div = document.Body!.FirstElementChild!;

        var alone = div.Clone(false);
        var whole = div.Clone(true);
        var wholeDocument = document.Clone(true);
        whole.SetAttribute("a", "9");

        await Assert.That(alone.OuterHtml).IsEqualTo("<div a=\"1\"></div>");
        await Assert.That(whole.OuterHtml).IsEqualTo("<div a=\"9\"><template><i>2</i></template><!--3-->4<svg></svg></div>");
        await Assert.That(div.GetAttribute("a")).IsEqualTo("1");
        await Assert.That(whole.Parent).IsNull();
        await Assert.That(wholeDocument.ToHtml()).IsEqualTo(document.ToHtml());
        await Assert.That(div.FirstElementChild!.TemplateContent!.Clone(true).ToHtml()).IsEqualTo("<i>2</i>");
        await Assert.That(document.Body.Clone(false).GetAttribute("a")).IsNull();
    }

    /// <summary>Checks text is read and set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextContent_IsTheTextOfEveryNodeBelow()
    {
        var document = HtmlDocumentParser.Parse("<div>a<b>b<!--c--></b><template>t</template>d</div><p></p>");
        var div = document.Body!.FirstElementChild!;
        var text = div.FirstChild!;
        var comment = div.FirstElementChild!.LastChild!;

        await Assert.That(div.TextContent).IsEqualTo("abd");
        await Assert.That(div.NextElementSibling!.TextContent).IsEmpty();
        await Assert.That(comment.TextContent).IsEqualTo("c");
        await Assert.That(comment.IsComment).IsTrue();
        await Assert.That(text.IsText).IsTrue();

        text.TextContent = "A";
        comment.Data = "C";
        comment.Data = null!;
        div.NextElementSibling.TextContent = "<e>";

        await Assert.That(text.Data).IsEqualTo("A");
        await Assert.That(comment.Data).IsEmpty();
        await Assert.That(div.NextElementSibling.OuterHtml).IsEqualTo("<p>&lt;e&gt;</p>");
        div.TextContent = string.Empty;
        await Assert.That(div.FirstChild).IsNull();
        await Assert.That(div.Data).IsEmpty();
        await Assert.That(document.CreateText((string)null!).Data).IsEmpty();
    }

    /// <summary>Checks the text of a node made from a string or from part of one is read back, and is the same object each time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Data_IsTheTextTheNodeWasMadeFrom()
    {
        var document = HtmlNode.CreateDocument();
        var fromString = document.CreateText("\u00E9");
        var fromSpan = document.CreateText("abc".AsSpan(1));
        var comment = document.CreateComment("c".AsSpan());
        var empty = document.CreateText((string)null!);
        fromString.AppendData("x");

        await Assert.That(fromString.Data).IsEqualTo("\u00E9x");
        await Assert.That(fromString.Data).IsSameReferenceAs(fromString.Data);
        await Assert.That(fromSpan.Data).IsEqualTo("bc");
        await Assert.That(comment.Data).IsEqualTo("c");
        await Assert.That(empty.Data).IsEmpty();
        await Assert.That(document.Data).IsEmpty();
    }

    /// <summary>Checks attributes are found in either case on HTML, and only as written elsewhere.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetAttribute_SetsAndRemovesAttributes()
    {
        var document = HtmlDocumentParser.Parse("<div id=i></div><svg></svg>");
        var div = document.Body!.FirstElementChild!;
        var drawing = div.NextElementSibling!;

        div.SetAttribute("Data-A", "1");
        div.SetAttribute(Second, "2");
        div.SetAttribute(Empty, null);
        drawing.SetAttribute("viewBox", "3");
        document.SetAttribute("a", "b");

        await Assert.That(div.GetAttribute("DATA-A")).IsEqualTo("2");
        await Assert.That(div.GetAttribute(Empty)).IsEmpty();
        await Assert.That(div.Id).IsEqualTo("i");
        await Assert.That(div.HasAttribute(Empty)).IsTrue();
        await Assert.That(drawing.GetAttribute("viewBox")).IsEqualTo("3");
        await Assert.That(drawing.GetAttribute("viewbox")).IsNull();
        await Assert.That(document.Attributes.Count).IsEqualTo(0);
        div.RemoveAttribute(Second);
        div.RemoveAttribute("missing");
        await Assert.That(div.HasAttribute(Second)).IsFalse();
        await Assert.That(document.CreateElement("p").GetAttribute("a")).IsNull();
        await Assert.That(() => div.SetAttribute(null!, "a")).Throws<ArgumentNullException>();
        await Assert.That(() => document.CreateElement((string)null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the attributes stay in order as one is set again, added and taken away, down to none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveAttribute_KeepsTheOthersInOrder()
    {
        var element = HtmlDocumentParser.Parse("<p a=1 b=2 c=3>").Body!.FirstElementChild!;

        element.SetAttribute("b", null);
        element.RemoveAttribute("a");
        var afterFirst = element.ToHtml();
        element.RemoveAttribute("c");
        var afterLast = element.ToHtml();
        element.RemoveAttribute("b");

        await Assert.That(afterFirst).IsEqualTo("<p b=\"\" c=\"3\"></p>");
        await Assert.That(afterLast).IsEqualTo("<p b=\"\"></p>");
        await Assert.That(element.Attributes.Count).IsEqualTo(0);
        await Assert.That(element.AttributeSpan.IsEmpty).IsTrue();
        await Assert.That(element.CopyAttributes()).IsNull();
        await Assert.That(element.ToHtml()).IsEqualTo("<p></p>");
    }

    /// <summary>Checks text keeps what it has as more is added, whether or not it has room for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppendData_AddsToTheEnd()
    {
        var node = HtmlNode.CreateDocument().CreateText("ab");

        node.AppendData("cdefgh");
        node.AppendData("i");
        node.AppendData([]);
        var appended = node.Data;
        node.Data = "x";
        node.AppendData("y");

        await Assert.That(appended).IsEqualTo("abcdefghi");
        await Assert.That(node.Data).IsEqualTo("xy");
    }

    /// <summary>Checks markup is read and set, through a template too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerHtml_ReplacesTheContent()
    {
        var document = HtmlDocumentParser.Parse("<div>a</div><template>b</template>");
        var div = document.Body!.FirstElementChild!;
        var template = div.NextElementSibling!;

        div.InnerHtml = "<b>c</b>";
        template.InnerHtml = "<td>d";

        await Assert.That(div.InnerHtml).IsEqualTo("<b>c</b>");
        await Assert.That(div.FirstElementChild!.Owner).IsSameReferenceAs(document);
        await Assert.That(template.InnerHtml).IsEqualTo("<td>d</td>");
        await Assert.That(template.FirstChild).IsNull();
        div.InnerHtml = string.Empty;
        await Assert.That(div.FirstChild).IsNull();
    }

    /// <summary>Checks elements are found in document order, and not inside templates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindAll_GivesElementsInDocumentOrder()
    {
        var document = HtmlDocumentParser.Parse("<div a=1><p a=2><b>x</b></p></div><p></p><template><p></p></template>");
        var bold = document.FindFirst(new HtmlMatch("b"))!;

        await Assert.That(HtmlTreeText.Names(document.FindAllElements())).IsEqualTo("html,head,body,div,p,b,p,template");
        await Assert.That(document.FindAll(new HtmlMatch("p")).Count).IsEqualTo(Pair);
        await Assert.That(document.FindAll(new HtmlMatch(null, "a")).Count).IsEqualTo(Pair);
        await Assert.That(document.FindAll(new HtmlMatch("p", "a"), new HtmlMatch("b")).Count).IsEqualTo(Pair);
        await Assert.That(document.FindFirst(new HtmlMatch("i"))).IsNull();
        await Assert.That(document.Descendants().Count).IsEqualTo(Nodes);
        await Assert.That(bold.Closest(new("div"))!.GetAttribute("a")).IsEqualTo("1");
        await Assert.That(bold.Closest(new("b"))).IsSameReferenceAs(bold);
        await Assert.That(bold.Closest(new("i"))).IsNull();
        await Assert.That(bold.FindAllElements().Count).IsEqualTo(0);
    }

    /// <summary>Checks a very deep document is walked, copied and written without using up the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clone_HandlesAnyDepth()
    {
        const int depth = 100_000;
        var document = HtmlNode.CreateDocument();
        var top = document.CreateElement("div");
        var node = top;
        for (var i = 1; i < depth; i++)
        {
            node = node.AppendChild(document.CreateElement("div"));
        }

        _ = node.AppendChild(document.CreateText("x"));

        await Assert.That(top.Clone(true).TextContent).IsEqualTo("x");
        await Assert.That(top.OuterHtml.Length).IsEqualTo((depth * "<div></div>".Length) + 1);
    }
}
