// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.DocxEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterPropertyTests
{
    /// <summary>Checks a known word, or one a letter away from it, keeps the text wherever it is used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeywordsAndNearMisses_KeepTheirText()
    {
        foreach (var keyword in Keywords)
        {
            for (var index = -1; index < keyword.Length; index++)
            {
                var word = index < 0 ? keyword : $"{keyword[..index]}z{keyword[(index + 1)..]}";
                var block = $"<w:p><w:r><w:rPr><w:highlight w:val=\"{word}\"/></w:rPr><w:t>keep</w:t></w:r></w:p>"
                    + $"<w:tbl><w:tblPr><w:tblBorders><w:top w:val=\"{word}\"/></w:tblBorders></w:tblPr><w:tr><w:tc><w:p/></w:tc></w:tr></w:tbl>";
                await Assert.That(DocxDocumentConverter.ToHtml(Package(block, null, string.Empty))).Contains("keep");

                var html = $"<ul style='list-style-type:{word}'><li>keep</li></ul><ol style='list-style-type:{word}'><li>x</li></ol>"
                    + $"<table style='border:1px {word} red'><tr><td style='border-top:{word}'>y</td></tr></table>";
                await Assert.That(ReadBody(DocxDocumentConverter.ToDocx(html))).Contains("keep");
            }
        }
    }

    /// <summary>Checks an even page header is written into settings of any shape, which then ask for it once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EvenPageHeader_TurnsTheSettingOnOnce()
    {
        string?[] settings = [null, string.Empty, "<w:zoom/><w:compat/>", "<w:evenAndOddHeaders w:val=\"0\"/>", "<w:compat/>"];
        foreach (var content in settings)
        {
            var html = DocxDocumentConverter.ToHtml(WithSettings(DocxDocumentConverter.ToDocx("<p>keep</p>"), content));
            const string Header = "<template data-page-region='header' data-page-variant='even' data-section-id='docx-section-1'><p>even</p></template>";
            const string Footer = "<template data-page-region='footer' data-page-variant='even' data-section-id='docx-section-1'><p>even</p></template>";
            var written = DocxDocumentConverter.ToDocx(html + Header + Footer);

            await Assert.That(ReadPart(written, "word/settings.xml").Split("evenAndOddHeaders").Length).IsEqualTo(1 + 1);
        }
    }

    /// <summary>Checks metadata which names other properties than the element takes is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WrongMetadata_IsRefused()
    {
        var wrong = Convert.ToBase64String("<w:rPr xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"/>"u8);

        await Assert.That(() => DocxDocumentConverter.ToDocx($"<p data-docx-properties='{wrong}'>keep</p>")).Throws<InvalidDataException>();
    }

    /// <summary>Checks a part which unpacks to more than it says it holds is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PartLongerThanItSays_IsRefused()
    {
        var package = WithShortDeclaredLength(Package("<w:p/>", null, string.Empty));

        await Assert.That(() => DocxDocumentConverter.ToHtml(package)).Throws<InvalidDataException>();
    }

    /// <summary>Checks a package with no content types, or with a picture kept outside it, is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingOrOutsideParts_AreRefused()
    {
        const string External = "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
            + "<Relationship Id=\"x\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/image\" Target=\"http://example.com/a.png\" TargetMode=\"External\"/>"
            + "</Relationships>";
        const string Types = "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"/>";
        var missing = await ZipOfAsync(Drawn.Of("word/document.xml", "<a/>"));
        const string TypesPart = "[Content_Types].xml";
        const string RootRelationships = "_rels/.rels";
        var linked = await ZipOfAsync(Drawn.Of(TypesPart, Types), Drawn.Of(RootRelationships, External));

        await Assert.That(() => DocxDocumentConverter.ToHtml(missing)).Throws<InvalidDataException>();
        await Assert.That(() => DocxDocumentConverter.ToHtml(linked)).Throws<NotSupportedException>();

        // A relationship need not name its kind, and then it is of no kind which is followed.
        const string Untyped = "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
            + "<Relationship Id=\"u\" Target=\"word/other.xml\"/></Relationships>";
        const string Story = "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">"
            + "<w:body><w:p><w:r><w:t>kept</w:t></w:r></w:p></w:body></w:document>";
        var untyped = await ZipOfAsync(
            Drawn.Of(TypesPart, Types),
            Drawn.Of(RootRelationships, Untyped.Replace(
                "</Relationships>",
                "<Relationship Id=\"m\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>",
                StringComparison.Ordinal)),
            Drawn.Of("word/document.xml", Story),
            Drawn.Of("word/_rels/document.xml.rels", Untyped.Replace("Target=\"word/other.xml\"", string.Empty, StringComparison.Ordinal)));
        await Assert.That(DocxDocumentConverter.ToHtml(untyped)).Contains("kept");
    }

    /// <summary>Checks each section but the last ends in its own paragraph, and the last ends the body.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeveralSections_EachKeepTheirPage()
    {
        const string Section = "<section data-section-id='s' data-page-width='500' data-page-height='700'><p>x</p></section>";
        for (var count = 1; count <= Parts; count++)
        {
            var html = DocxDocumentConverter.ToHtml(DocxDocumentConverter.ToDocx(new StringBuilder().Insert(0, Section, count).ToString()));
            await Assert.That(html.Split("data-page-width").Length - 1).IsEqualTo(count);
        }
    }

    /// <summary>Checks more ranges open at once than the limit are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TooManyOpenRanges_AreRefused()
    {
        const string Block = "<w:p><w:bookmarkStart w:id=\"1\" w:name=\"a\"/><w:bookmarkStart w:id=\"2\" w:name=\"b\"/></w:p><w:p><w:r><w:t>keep</w:t></w:r>"
            + "<w:bookmarkEnd w:id=\"1\"/><w:bookmarkEnd w:id=\"2\"/><w:commentRangeEnd w:id=\"7\"/><w:bookmarkStart w:id=\"8\"/></w:p><w:sectPr/>";
        var package = Package(Block, null, string.Empty);
        await Assert.That(DocxDocumentConverter.ToHtml(package)).Contains("keep");
        await Assert.That(() => DocxDocumentConverter.ToHtml(package, new ControlResourceLimits { MaximumInlineNestingDepth = 1 })).Throws<InvalidDataException>();
    }

    /// <summary>Checks a new picture does not take the name of one the package already has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewPicture_DoesNotReplaceAnOldOne()
    {
        var html = $"{DocxDocumentConverter.ToHtml(WithOldPictures(DocxDocumentConverter.ToDocx("<p>keep</p>")))}<p><img src='data:image/png;base64,AAAA'></p>";

        await Assert.That(CountPictures(DocxDocumentConverter.ToDocx(html))).IsEqualTo(OldPictures + 1);
    }

    /// <summary>Checks each sparse block, with and without comment parts, keeps its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SparsePackages_KeepTheirText()
    {
        foreach (var block in Blocks)
        {
            foreach (var comments in Comments)
            {
                foreach (var types in ContentTypes)
                {
                    var html = DocxDocumentConverter.ToHtml(Package(block, comments, types));

                    // Content the editor cannot show is carried along, so it is looked for in what is written back.
                    // A picture with no image type is shown, but is not a picture the writer can put back.
                    var kept = html.Contains("data:application/octet-stream", StringComparison.Ordinal) ? html : ReadBody(DocxDocumentConverter.ToDocx(html));
                    await Assert.That(kept).Contains("keep");
                }
            }
        }
    }

    /// <summary>Checks sparse blocks in any order read, and what was read writes back with the same text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SparseBlocks_InAnyOrder_RoundTrip()
    {
        Gen.Int[0, Blocks.Count - 1].Array[1, Parts].Sample(
            static chosen =>
            {
                var body = new StringBuilder();
                foreach (var index in chosen)
                {
                    _ = body.Append(Blocks[index]);
                }

                var package = Package(body.ToString(), Comments[^1], "<Default Extension=\"png\" ContentType=\"image/png\"/>");
                var html = DocxDocumentConverter.ToHtml(package);
                var written = DocxDocumentConverter.ToDocx(html);
                var again = DocxDocumentConverter.ToDocx(DocxDocumentConverter.ToHtml(written));
                return ReadBody(again).Split("keep").Length == ReadBody(written).Split("keep").Length;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Blocks).IsNotEmpty();
    }

    /// <summary>Checks unusual HTML is written, and written again from what was read, and keeps its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusualHtml_KeepsItsText()
    {
        foreach (var html in Html)
        {
            var written = DocxDocumentConverter.ToDocx(html);
            await Assert.That(DocxDocumentConverter.ToHtml(written)).Contains("keep");
            await Assert.That(DocxDocumentConverter.ToHtml(DocxDocumentConverter.ToDocx(DocxDocumentConverter.ToHtml(written)))).Contains("keep");
        }
    }
}
