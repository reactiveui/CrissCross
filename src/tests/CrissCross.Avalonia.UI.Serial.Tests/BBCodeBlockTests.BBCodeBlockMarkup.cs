// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.BBCodeBlockMarkupFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockTests
{
    /// <summary>Checks every name of a style gives that style.</summary>
    /// <param name="tag">The tag.</param>
    /// <param name="expected">The style.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("b", "bold")]
    [Arguments("STRONG", "bold")]
    [Arguments("i", "italic")]
    [Arguments("em", "italic")]
    [Arguments("u", "underline")]
    [Arguments("ins", "underline")]
    [Arguments("s", "strikethrough")]
    [Arguments("strike", "strikethrough")]
    [Arguments("del", "strikethrough")]
    [Arguments("code", "monospace")]
    [Arguments("c", "monospace")]
    [Arguments("pre", "monospace")]
    [Arguments("nfo", "monospace")]
    public async Task StyleTag_StylesItsText(string tag, string expected) =>
        await Assert.That(Describe($"[{tag}]text[/{tag}]")).IsEqualTo($"<{expected}>text</>");

    /// <summary>Checks lists, line breaks, and text that only looks like a tag.</summary>
    /// <param name="markup">The BBCode.</param>
    /// <param name="expected">What is drawn.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("[list][*]one[/*][li]two[/li][/list]", "\u2022 one\n\u2022 two\n")] // bullet
    [Arguments("[list][*]one[*]two[/list]", "\u2022 one\n\u2022 two\n")] // bullet
    [Arguments("[list][*][b]x[/b][/list]", "\u2022 <bold>x</>\n")] // bullet
    [Arguments("[i][b]x[/i]y", "<italic><bold>x</></>y")] // closing a tag closes what is open inside it
    [Arguments("[list]\n[*]one\n[*]two\n[/list]", "\n\u2022 one\n\u2022 two\n")] // bullet
    [Arguments("[noparse][b]x[/b][/noparse]", "[b]x[/b]")]
    [Arguments("a[hr]b[line]c", "a\nb\nc")] // each rule takes a place of its own
    [Arguments("[code][i]x[/i][/code]", "<monospace>[i]x[/i]</>")]
    [Arguments("[size=1/]text", "text")] // the slash belongs to the value
    [Arguments("[ul]one[/ul][ol]two[/ol]", "onetwo")]
    [Arguments("one[br]two[br/]three", "one\ntwo\nthree")]
    [Arguments("[b/]text", "<bold></>text")]
    [Arguments("[ b ]text[ / b ]", "<bold>text</>")]
    [Arguments("[]text", "[]text")]
    [Arguments("[ ]text", "[ ]text")]
    [Arguments("[=x]text", "[=x]text")]
    [Arguments("text [b", "text [b")]
    [Arguments("[size=\"18\"]text[/size]", "<18>text</>")]
    [Arguments("[size='18']text[/size]", "<18>text</>")]
    [Arguments("[size=\"18']text[/size]", "text")]
    [Arguments("[size='18\"]text[/size]", "text")]
    [Arguments("[size=\"]text[/size]", "text")]
    [Arguments("[size=-1]text[/size]", "text")]
    public async Task Markup_IsDrawn(string markup, string expected) => await Assert.That(Describe(markup)).IsEqualTo(expected);
}
