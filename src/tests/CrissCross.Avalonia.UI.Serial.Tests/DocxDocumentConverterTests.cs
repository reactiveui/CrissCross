// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.IO.Compression;
using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.DocumentRefusalFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>Checks a package that is too large to read is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TooLargePackage_IsRefused()
    {
        await Assert.That(static () => DocxDocumentConverter.ToHtml(new byte[TooLarge])).Throws<InvalidDataException>();
        await Assert.That(static () => DocxDocumentConverter.ToHtml(Add("word/large.bin", new byte[TooLarge]))).Throws<InvalidDataException>();
    }

    /// <summary>Checks a part with a name that could leave the package is refused.</summary>
    /// <param name="name">The part name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("/word/a.xml")]
    [Arguments("word\\a.xml")]
    [Arguments("word/../a.xml")]
    [Arguments("./a.xml")]
    [Arguments("word/document.xml")]
    public async Task UnsafeOrRepeatedPartName_IsRefused(string name) =>
        await Assert.That(() => DocxDocumentConverter.ToHtml(Add(name, "<a/>"u8.ToArray()))).Throws<InvalidDataException>();

    /// <summary>Checks a part with the wrong root element is refused.</summary>
    /// <param name="name">The part name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(ContentTypesPart)]
    [Arguments(PackageRelationships)]
    public async Task WrongRootElement_IsRefused(string name) =>
        await Assert.That(() => DocxDocumentConverter.ToHtml(Replace(name, static _ => "<a/>"))).Throws<InvalidDataException>();

    /// <summary>Checks a document with no body is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MissingBody_IsRefused() =>
        await Assert.That(static () => DocxDocumentConverter.ToHtml(Replace(
                "word/document.xml",
                static _ => "<w:document xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'/>")))
            .Throws<InvalidDataException>();

    /// <summary>Checks active content is refused.</summary>
    /// <param name="type">The end of the relationship type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("oleObject")]
    [Arguments("package")]
    [Arguments("control")]
    [Arguments("attachedTemplate")]
    [Arguments("aFChunk")]
    public async Task ActiveContent_IsRefused(string type) =>
        await Assert.That(() => DocxDocumentConverter.ToHtml(Replace(
                PackageRelationships,
                xml => xml.Replace(
                    "</Relationships>",
                    $"<Relationship Id=\"rActive\" Type=\"urn:test/{type}\" Target=\"a.bin\"/></Relationships>",
                    StringComparison.Ordinal))))
            .Throws<NotSupportedException>();

    /// <summary>Checks markup that cannot be written to Word is refused as unsupported.</summary>
    /// <param name="html">The markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("<p><span data-page-field=\"DATE\">1</span></p>")]
    [Arguments("<template data-page-region=\"header\"><p>h</p></template><p>a</p>")]
    [Arguments("<template data-page-region=\"header\" data-section-id=\"none\"><p>a</p></template>")]
    [Arguments("<p><img src=\"data:image/x-test;base64,AAAA\"></p>")]
    public async Task UnsupportedMarkup_IsNotSaved(string html) =>
        await Assert.That(() => DocxDocumentConverter.ToDocx(html)).Throws<NotSupportedException>();

    /// <summary>Checks markup with wrong metadata is refused as invalid.</summary>
    /// <param name="html">The markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("<template data-page-region=\"sidebar\"><p>a</p></template>")]
    [Arguments("<div data-note-kind=\"margin\" id=\"a\">a</div>")]
    [Arguments("<div data-note-kind=\"footnote\">a</div>")]
    [Arguments("<div data-note-kind=\"footnote\" id=\"a\" data-docx-note-id=\"0\">a</div>")]
    [Arguments("<div data-note-kind=\"footnote\" id=\"a\" data-docx-note-id=\"x\">a</div>")]
    [Arguments("<div data-note-kind=\"footnote\" id=\"a\" data-docx-note-id=\"3\">a</div><div data-note-kind=\"footnote\" id=\"b\" data-docx-note-id=\"3\">b</div>")]
    public async Task WrongMetadata_IsNotSaved(string html) =>
        await Assert.That(() => DocxDocumentConverter.ToDocx(html)).Throws<InvalidDataException>();

    /// <summary>Checks a picture that is too large to store is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TooLargePicture_IsNotSaved() =>
        await Assert.That(static () => DocxDocumentConverter.ToDocx(
                $"<p><img src=\"data:image/png;base64,{Convert.ToBase64String(new byte[TooLarge])}\"></p>"))
            .Throws<InvalidDataException>();

    /// <summary>Checks page fields, numbered notes, empty notes and dated changes are saved.</summary>
    /// <param name="html">The markup.</param>
    /// <param name="expected">A part of the Word markup that must be written.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("<p><span data-page-field=\"NUMPAGES\">2</span></p>", "w:instr=\"NUMPAGES\"")]
    [Arguments("<p><a href=\"#a\">1</a></p><div data-note-kind=\"footnote\" id=\"a\" data-docx-note-id=\"5\"></div>", "w:footnoteReference w:id=\"5\"")]
    [Arguments("<p><ins data-revision-id=\"1\" data-docx-date=\"2020-01-02T03:04:05Z\">a</ins></p>", "w:date=\"2020-01-02T03:04:05Z\"")]
    public async Task SupportedMetadata_IsSaved(string html, string expected)
    {
        await using var stream = new MemoryStream(DocxDocumentConverter.ToDocx(html));
        await using var zip = new ZipArchive(stream);
        using var reader = new StreamReader(await zip.GetEntry("word/document.xml")!.OpenAsync());

        await Assert.That(await reader.ReadToEndAsync()).Contains(expected);
    }
}
