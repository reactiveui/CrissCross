// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.DocxCrossRangeFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>Crossing native ranges retain semantic coverage and one native pair after export.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CrossParagraphRanges_ImportExport_PreservesCoverageAndSchema()
    {
        var bytes = CreateCrossingFixture();
        var html = DocxDocumentConverter.ToHtml(bytes);
        var parsed = HtmlDocumentParser.Parse(html);
        var paragraphs = parsed.QuerySelectorAll("p");
        await Assert.That(paragraphs[0].QuerySelector("span[data-bookmark='target']")?.TextContent).IsEqualTo("First");
        await Assert.That(paragraphs[1].QuerySelector("span[data-bookmark='target']")?.TextContent).IsEqualTo("Second");
        await Assert.That(paragraphs[1].QuerySelector("mark[data-comment-id]")?.TextContent).IsEqualTo("Second");
        await Assert.That(paragraphs[1].QuerySelector("mark")?.GetAttribute("data-author")).IsEqualTo("Reviewer");
        await Assert.That(paragraphs[2].QuerySelector("mark[data-comment-id]")?.TextContent).IsEqualTo("Third");
        await Assert.That(paragraphs[2].QuerySelector("span[data-bookmark]") is null).IsTrue();
        await using var stream = new MemoryStream(DocxDocumentConverter.ToDocx(html));
        using var package = WordprocessingDocument.Open(stream, false);
        var native = XDocument.Parse(NativeXml(package));
        await Assert.That(CountMarkers(native, "bookmarkStart")).IsEqualTo(1);
        await Assert.That(CountMarkers(native, "bookmarkEnd")).IsEqualTo(1);
        await Assert.That(CountMarkers(native, "commentRangeStart")).IsEqualTo(1);
        await Assert.That(CountMarkers(native, "commentRangeEnd")).IsEqualTo(1);
        List<string> errors = [];
        foreach (var error in new OpenXmlValidator(FileFormatVersions.Microsoft365).Validate(package))
        {
            errors.Add(error.Description ?? "Open XML validation error.");
        }

        await Assert.That(errors).IsEmpty();
    }
}
