// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using static CrissCross.Avalonia.UI.Tests.HostileDocumentFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlContentParser</c>.</summary>
public sealed class HtmlContentParserTests
{
    /// <summary>Verifies cells that span a huge grid are refused by every reader and writer of tables.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TableWithHugeSpans_IsRefused()
    {
        var html = $"<table><tr>{Repeat($"<td rowspan={HugeSpan} colspan={HugeSpan}>a</td>", HugeSpan)}</tr></table>";

        using (Assert.Multiple())
        {
            await Assert.That(() => HtmlContentParser.Parse(html)).Throws<InvalidDataException>();
            await Assert.That(() => DocxDocumentConverter.ToDocx(html)).Throws<InvalidDataException>();
            await Assert.That(RtfDocumentConverter.TryToRtf(html)).IsNull();
        }
    }

    /// <summary>Verifies deeply nested markup is refused before the text of the document is mapped to its source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DeeplyNestedMarkup_IsRefused()
    {
        var html = Repeat("<span>", Many);

        using (Assert.Multiple())
        {
            await Assert.That(() => HtmlTextProjection.Create(html)).Throws<InvalidDataException>();
            await Assert.That(() => HtmlContentParser.Parse(html)).Throws<InvalidDataException>();
        }
    }

    /// <summary>Verifies long lists and many empty elements are read without time that grows with the square of their number.</summary>
    /// <param name="cancellationToken">Stops the test when it runs too long.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Timeout(TimeAllowed)]
    public async Task LongListsAndEmptyElements_AreRead(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var segments = HtmlContentParser.Parse($"<ol>{Repeat("<li>a</li>", Many)}</ol>");
        var document = new RichTextDocument();
        document.SetText($"a{Repeat("<b>", NestedFormatting)}{Repeat("</b>", NestedFormatting)}{Repeat("<i></i>", Many)}");
        document.Delete(0, 1);

        await Assert.That(segments.Count).IsGreaterThanOrEqualTo(Many);
        await Assert.That(document.PlainText).IsEmpty();
    }
}
