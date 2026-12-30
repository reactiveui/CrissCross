// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.HtmlRtfEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlDrawnTextMap</c>.</summary>
public sealed class HtmlDrawnTextMapPropertyTests
{
    /// <summary>Checks a table with a span which is not a small whole number is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BadSpans_AreRefused()
    {
        // A larger span is refused before the document is shown, as the table limits say.
        string[] spans = ["-1", "x", "999999999999", " ", "0"];
        foreach (var span in spans)
        {
            var html = $"<table><tr><td colspan='{span}'>a</td><td rowspan='{span}'>b</td></tr></table>";
            var clipboard = new RichTextMemoryClipboardAdapter();
            var editor = new RichTextBox { Text = html, ClipboardAdapter = clipboard };
            editor.SelectAll();
            editor.CutCommand.Execute(null);

            // The span does not stop the cut, whether or not the table can be written as RTF.
            await Assert.That(editor.PlainText.Trim()).IsEmpty();
            await Assert.That(clipboard.PlainText).Contains("a");
        }

        var shallow = new ControlResourceLimits { MaximumRtfTableDepth = 1 };
        await Assert.That(RtfDocumentConverter.TryToHtml("{\\rtf1\\intbl\\itap2 a\\nestcell}", shallow)).IsNull();
        await Assert.That(HtmlMarkup.GetEnd("<pre>\r\nx", 0)).IsEqualTo("<pre>\r\n".Length);
        await Assert.That(HtmlMarkup.GetEnd("<pre>\nx", 0)).IsEqualTo("<pre>\n".Length);
        await Assert.That(HtmlMarkup.GetEnd("<pre>\r", 0)).IsEqualTo("<pre>\r".Length);
        await Assert.That(HtmlMarkup.GetEnd("<pre>", 0)).IsEqualTo("<pre>".Length);
        await Assert.That(HtmlMarkup.FindTagEnd("</", 0)).IsLessThan(0);
        await Assert.That(HtmlDrawnTextMap.ReadReference("&#", 0).Decoded).IsNull();
        await Assert.That(HtmlDrawnTextMap.ReadReference("&#X41;", 0).Decoded).IsEqualTo("A");
        await Assert.That(HtmlDrawnTextMap.GetNextMarkup("<![CDATA[x", 0, new(new() { [0] = false }, [], []))).IsEqualTo("<![CDATA[x".Length);
    }

    /// <summary>Checks references cut short are placed as the parser draws them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CutReferences_AreMappedTheSameOrLeftAlone()
    {
        string[] references = ["&amp;", "&lt;", "&gt;", "&quot;", "&nbsp;"];
        foreach (var reference in references)
        {
            for (var length = 1; length <= reference.Length; length++)
            {
                var source = $"<p>{reference[..length]}!</p>";
                var projection = HtmlTextProjection.Create(source, ControlResourceLimits.Default);
                var plain = HtmlDrawnTextMap.TryReadPlain(source, projection.Text);
                await Assert.That(plain is null || plain.SequenceEqual(HtmlDrawnTextMap.MapMarked(source, projection.Text, ControlResourceLimits.Default))).IsTrue();
            }
        }

        string[] sources = ["a\r", "a\r\nb", "a\rb", "\U000F1000a", "<p>a</p>"];
        foreach (var source in sources)
        {
            var places = HtmlDrawnTextMap.MapMarked(source, $"{source}x", ControlResourceLimits.Default);
            await Assert.That(places.Count).IsEqualTo(source.Length + 1);
        }
    }
}
