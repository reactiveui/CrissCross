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

/// <summary>Tests for <c>HtmlContentParser</c>.</summary>
public sealed partial class HtmlContentParserPropertyTests
{
    /// <summary>Checks each corner of HTML reads, normalizes and converts, or is refused as unreadable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CornerHtml_IsConvertedOrRefused()
    {
        foreach (var html in Html)
        {
            var standalone = HtmlDocumentNormalizer.ToStandaloneFragment(html, ControlResourceLimits.Default);
            var pieces = HtmlContentParser.Parse(standalone);
            await Assert.That(pieces).IsNotNull();
            var rtf = RtfDocumentConverter.TryToRtf(html);
            await Assert.That(rtf is null || RtfDocumentConverter.TryToHtml(rtf, ControlResourceLimits.Default) is not null).IsTrue();
        }
    }

    /// <summary>Checks formatting which has no name is neither present nor added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UnknownFormatting_AddsNothing()
    {
        Gen.Int[0, SmallImage].Sample(
            static start =>
            {
                var toggled = HtmlFormattingHelper.Toggle("<b>text</b>", start, 1, (TextFormatType)UnknownFormat, ControlResourceLimits.Default);
                return toggled.Content.Contains("text", StringComparison.Ordinal) && !toggled.Applied;
            },
            iter: HtmlRtfEdgePropertyFixtures.Samples);

        await Assert.That(HtmlContentParser.GetListPrefix(HtmlDocumentNormalizer.ParseAsBody("<ol><li>a</li></ol>").FirstElementChild!.FirstElementChild!)).StartsWith("1");
        await Assert.That(HtmlContentParser.GetListPrefix(HtmlDocumentNormalizer.ParseAsBody("x").Owner!.CreateElement("li"))).IsNotEmpty();
    }
}
