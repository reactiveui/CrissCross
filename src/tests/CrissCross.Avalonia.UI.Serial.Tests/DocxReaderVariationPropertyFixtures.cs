// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx reader variation tests share.</summary>
internal static class DocxReaderVariationPropertyFixtures
{
    /// <summary>The number of documents to read.</summary>
    internal const int Documents = 3000;

    /// <summary>The most blocks of a document.</summary>
    internal const int MostBlocks = 5;

    /// <summary>The most cells of a row, rows of a table and runs of a paragraph.</summary>
    internal const int MostParts = 3;

    /// <summary>The namespace of a Word document.</summary>
    internal const string Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>The namespace of office relationships.</summary>
    internal const string Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    /// <summary>The namespace of package relationships.</summary>
    internal const string Relationships = "http://schemas.openxmlformats.org/package/2006/relationships";

    /// <summary>The root of the main document part.</summary>
    internal const string Namespaces = $"xmlns:w=\"{Word}\" xmlns:r=\"{Office}\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" "
        + "xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\"";

    /// <summary>Text that is in no other part of a document, replaced by a number for each place it is used.</summary>
    internal const string Place = "\u00A7"; // section sign

    /// <summary>Properties of a run.</summary>
    internal static readonly Gen<string> RunProperty = Gen.OneOf(
        Gen.OneOf("<w:b/>", "<w:i w:val=\"0\"/>", "<w:u w:val=\"none\"/>", "<w:u/>", "<w:strike/>", "<w:caps/>", "<w:vanish w:val=\"false\"/>"),
        Gen.OneOf("<w:sz w:val=\"24\"/>", "<w:sz w:val=\"big\"/>", "<w:sz/>", "<w:color w:val=\"FF0000\"/>", "<w:color w:val=\"auto\"/>", "<w:color/>"),
        Gen.OneOf("<w:highlight w:val=\"yellow\"/>", "<w:highlight w:val=\"darkBlue\"/>", "<w:highlight w:val=\"odd\"/>", "<w:highlight w:val=\"none\"/>", "<w:highlight/>"),
        Gen.OneOf("<w:rFonts w:ascii=\"Arial\"/>", "<w:rFonts/>", "<w:shd w:fill=\"00FF00\"/>", "<w:shd w:fill=\"auto\"/>", "<w:vertAlign w:val=\"superscript\"/>"),
        Gen.OneOf("<w:rStyle w:val=\"c\"/>", "<w:rStyle w:val=\"missing\"/>", "<w:rStyle/>", "<w:spacing w:val=\"x\"/>", "<w:vertAlign/>"));

    /// <summary>A drawing, whose parts can be missing.</summary>
    internal static readonly Gen<string> Drawing = Gen.Select(
        Gen.OneOf("<wp:extent cx=\"914400\" cy=\"914400\"/>", "<wp:extent cx=\"wide\"/>", string.Empty),
        Gen.OneOf("<wp:docPr id=\"1\" name=\"p\" descr=\"words\"/>", "<wp:docPr id=\"1\" name=\"p\"/>", string.Empty),
        Gen.OneOf("<a:blip r:embed=\"img\"/>", "<a:blip r:embed=\"gone\"/>", "<a:blip r:link=\"web\"/>", "<a:blip/>", string.Empty),
        static (extent, properties, blip) => $"<w:drawing><wp:inline>{extent}{properties}<a:graphic><a:graphicData>{blip}</a:graphicData></a:graphic></wp:inline></w:drawing>");

    /// <summary>A run of text, with a tab, break or drawing beside it.</summary>
    internal static readonly Gen<string> Run = Gen.Select(
        RunProperty.Array[0, MostParts],
        Gen.OneOf(Gen.OneOf(string.Empty, "<w:tab/>", "<w:br/>", "<w:br w:type=\"page\"/>", "<w:cr/>", "<w:noBreakHyphen/>", "<w:softHyphen/>", "<w:sym/>"), Drawing),
        static (properties, extra) => $"<w:r><w:rPr>{string.Concat(properties)}</w:rPr>{extra}<w:t>{Place}</w:t></w:r>");

    /// <summary>Properties of a paragraph.</summary>
    internal static readonly Gen<string> ParagraphProperty = Gen.OneOf(
        Gen.OneOf("<w:jc w:val=\"center\"/>", "<w:jc w:val=\"odd\"/>", "<w:jc/>", "<w:pStyle w:val=\"p\"/>", "<w:pStyle w:val=\"h\"/>", "<w:pStyle w:val=\"missing\"/>"),
        Gen.Select(
            Gen.OneOf("<w:numId w:val=\"1\"/>", "<w:numId w:val=\"2\"/>", "<w:numId w:val=\"3\"/>", "<w:numId w:val=\"9\"/>", "<w:numId w:val=\"0\"/>", "<w:numId/>", string.Empty),
            Gen.OneOf("<w:ilvl w:val=\"0\"/>", "<w:ilvl w:val=\"1\"/>", "<w:ilvl w:val=\"8\"/>", "<w:ilvl w:val=\"deep\"/>", string.Empty),
            static (id, level) => $"<w:numPr>{level}{id}</w:numPr>"),
        Gen.OneOf("<w:ind w:left=\"720\"/>", "<w:ind w:left=\"x\"/>", "<w:spacing w:before=\"240\" w:line=\"360\"/>", "<w:spacing/>", "<w:bidi/>", "<w:pageBreakBefore/>"));

    /// <summary>A paragraph.</summary>
    internal static readonly Gen<string> Paragraph = Gen.Select(
        ParagraphProperty.Array[0, MostParts],
        Run.Array[0, MostParts],
        static (properties, runs) => $"<w:p><w:pPr>{string.Concat(properties)}</w:pPr>{string.Concat(runs)}</w:p>");

    /// <summary>Properties of a table cell.</summary>
    internal static readonly Gen<string> CellProperty = Gen.Select(
        Gen.OneOf(string.Empty, "<w:gridSpan w:val=\"2\"/>", "<w:gridSpan/>"),
        Gen.OneOf(string.Empty, "<w:vMerge w:val=\"restart\"/>", "<w:vMerge/>", "<w:vMerge w:val=\"continue\"/>"),
        Gen.OneOf(
            string.Empty,
            "<w:tcMar><w:left w:w=\"120\"/></w:tcMar>",
            "<w:tcMar><w:top w:w=\"x\"/><w:bottom/></w:tcMar>",
            "<w:shd w:fill=\"EEEEEE\"/>",
            "<w:tcW w:w=\"1440\" w:type=\"dxa\"/>",
            "<w:tcW w:w=\"50\" w:type=\"pct\"/>",
            "<w:vAlign w:val=\"center\"/>"),
        static (span, merge, other) => $"<w:tcPr>{span}{merge}{other}</w:tcPr>");

    /// <summary>A table.</summary>
    internal static readonly Gen<string> Table = Gen.Select(
        Gen.OneOf(string.Empty, "<w:tblPr><w:tblStyle w:val=\"t\"/></w:tblPr>", "<w:tblPr><w:tblStyle w:val=\"missing\"/><w:jc w:val=\"center\"/></w:tblPr>"),
        Gen.OneOf(string.Empty, "<w:tblGrid><w:gridCol w:w=\"1440\"/><w:gridCol/></w:tblGrid>"),
        Gen.Select(
            CellProperty,
            Paragraph,
            static (properties, paragraph) => ContinuesMerge(properties) ? $"<w:tc>{properties}<w:p/></w:tc>" : $"<w:tc>{properties}{paragraph}</w:tc>").Array[1, MostParts]
            .Select(static cells => $"<w:tr>{string.Concat(cells)}</w:tr>").Array[1, MostParts],
        static (properties, grid, rows) => $"<w:tbl>{properties}{grid}{string.Concat(rows)}</w:tbl>");

    /// <summary>The settings of the last section.</summary>
    internal static readonly Gen<string> Section = Gen.Select(
        Gen.OneOf(
            string.Empty,
            "<w:headerReference r:id=\"head\" w:type=\"default\"/>",
            "<w:headerReference r:id=\"head\"/>",
            "<w:footerReference r:id=\"head\" w:type=\"first\"/>",
            "<w:headerReference r:id=\"gone\"/>",
            "<w:headerReference/>"),
        Gen.OneOf(string.Empty, "<w:pgSz w:w=\"12240\" w:h=\"15840\"/>", "<w:pgSz w:w=\"x\"/>", "<w:pgMar w:top=\"1440\" w:left=\"720\"/>", "<w:titlePg/>"),
        static (reference, page) => $"<w:sectPr>{reference}{page}</w:sectPr>");

    /// <summary>The definitions of the lists, whose parts can be missing.</summary>
    internal static readonly Gen<string> Numbering = Gen.Select(
        Gen.OneOf(string.Empty, "<w:start w:val=\"3\"/>", "<w:start w:val=\"x\"/>", "<w:start/>"),
        Gen.OneOf(string.Empty, "<w:numFmt w:val=\"bullet\"/>", "<w:numFmt w:val=\"lowerRoman\"/>", "<w:numFmt w:val=\"odd\"/>", "<w:numFmt/>"),
        Gen.OneOf(string.Empty, "<w:lvlText w:val=\"%1.\"/>", "<w:lvlText/>"),
        Gen.OneOf(string.Empty, "<w:lvlOverride w:ilvl=\"0\"><w:startOverride w:val=\"7\"/></w:lvlOverride>", "<w:lvlOverride w:ilvl=\"0\"/>", "<w:lvlOverride/>"),
        static (start, format, text, replaced) =>
            $"<w:abstractNum w:abstractNumId=\"0\"><w:lvl w:ilvl=\"0\">{start}{format}{text}</w:lvl><w:lvl w:ilvl=\"1\">{format}</w:lvl><w:lvl/></w:abstractNum>"
            + $"<w:num w:numId=\"1\"><w:abstractNumId w:val=\"0\"/>{replaced}</w:num><w:num w:numId=\"2\"><w:abstractNumId w:val=\"5\"/></w:num><w:num w:numId=\"3\"/><w:num/>");

    /// <summary>The parts of a document.</summary>
    internal static readonly Gen<Parts> Document = Gen.Select(
        Gen.OneOf(Paragraph, Paragraph, Paragraph, Table).Array[1, MostBlocks],
        Section,
        Numbering,
        Gen.Int[0, (int)Missing.Everything],
        static (blocks, section, numbering, missing) => new Parts(Number(string.Concat(blocks)), section, numbering, (Missing)missing));

    /// <summary>The optional parts that are left out.</summary>
    [Flags]
    internal enum Missing
    {
        /// <summary>Nothing is left out.</summary>
        Nothing = 0,

        /// <summary>The style definitions.</summary>
        Styles = 1 << 0,

        /// <summary>The list definitions.</summary>
        Numbering = 1 << 1,

        /// <summary>The picture that drawings show.</summary>
        Picture = 1 << 2,

        /// <summary>Every optional part.</summary>
        Everything = Styles | Numbering | Picture,
    }

    /// <summary>Determines whether cell properties continue a vertical merge.</summary>
    /// <param name="properties">The properties.</param>
    /// <returns><see langword="true"/> when they do.</returns>
    internal static bool ContinuesMerge(string properties) =>
        properties.Contains("<w:vMerge/>", StringComparison.Ordinal) || properties.Contains("\"continue\"", StringComparison.Ordinal);

    /// <summary>Gives each place for text its own number.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The body with numbered text.</returns>
    internal static string Number(string body)
    {
        var text = new StringBuilder(body);
        var number = 0;
        for (var index = body.Length - 1; index >= 0; index--)
        {
            if (body[index] != Place[0])
            {
                continue;
            }

            _ = text.Remove(index, 1).Insert(index, $"{{{number}}}");
            number++;
        }

        return text.ToString();
    }

    /// <summary>Determines whether HTML holds every numbered text of a body, in order.</summary>
    /// <param name="html">The HTML.</param>
    /// <param name="body">The body.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool HoldsInOrder(string html, string body)
    {
        var position = 0;
        for (var start = body.IndexOf('{', StringComparison.Ordinal); start >= 0; start = body.IndexOf('{', start + 1))
        {
            var text = body[start..(body.IndexOf('}', start) + 1)];
            position = html.IndexOf(text, position, StringComparison.Ordinal);
            if (position < 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Makes the package of a document.</summary>
    /// <param name="parts">The parts.</param>
    /// <returns>The package.</returns>
    internal static byte[] Package(Parts parts)
    {
        const string Styles = "<w:style w:type=\"paragraph\" w:styleId=\"p\"><w:basedOn w:val=\"h\"/><w:rPr><w:b/></w:rPr></w:style>"
            + "<w:style w:type=\"paragraph\" w:styleId=\"h\"><w:name w:val=\"heading 1\"/><w:pPr><w:numPr><w:numId w:val=\"1\"/></w:numPr></w:pPr></w:style>"
            + "<w:style w:type=\"character\" w:styleId=\"c\"><w:rPr><w:i/></w:rPr></w:style>"
            + "<w:style w:type=\"table\" w:styleId=\"t\"><w:tblPr><w:tblBorders><w:top w:val=\"single\"/></w:tblBorders></w:tblPr></w:style><w:style/>"
            + "<w:docDefaults><w:rPrDefault/><w:pPrDefault><w:pPr/></w:pPrDefault></w:docDefaults>";
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            var relationships = new StringBuilder($"<Relationship Id=\"head\" Type=\"{Office}/header\" Target=\"header1.xml\"/>");
            if ((parts.Missing & Missing.Styles) == Missing.Nothing)
            {
                _ = relationships.Append($"<Relationship Id=\"styles\" Type=\"{Office}/styles\" Target=\"styles.xml\"/>");
                Write(zip, "word/styles.xml", $"<w:styles {Namespaces}>{Styles}</w:styles>");
            }

            if ((parts.Missing & Missing.Numbering) == Missing.Nothing)
            {
                _ = relationships.Append($"<Relationship Id=\"numbering\" Type=\"{Office}/numbering\" Target=\"numbering.xml\"/>");
                Write(zip, "word/numbering.xml", $"<w:numbering {Namespaces}>{parts.Numbering}</w:numbering>");
            }

            Write(
                zip,
                "[Content_Types].xml",
                "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"png\" ContentType=\"image/png\"/>"
                + "<Default/><Override/></Types>");

            if ((parts.Missing & Missing.Picture) == Missing.Nothing)
            {
                _ = relationships.Append($"<Relationship Id=\"img\" Type=\"{Office}/image\" Target=\"media/a.png\"/>");
                Write(zip, "word/media/a.png", "picture");
            }

            Write(zip, "_rels/.rels", $"<Relationships xmlns=\"{Relationships}\"><Relationship Id=\"r1\" Type=\"{Office}/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
            Write(zip, "word/_rels/document.xml.rels", $"<Relationships xmlns=\"{Relationships}\">{relationships}</Relationships>");
            Write(zip, "word/header1.xml", $"<w:hdr {Namespaces}><w:p><w:r><w:t>head</w:t></w:r></w:p></w:hdr>");
            Write(zip, "word/document.xml", $"<w:document {Namespaces}><w:body>{parts.Body}{parts.Section}</w:body></w:document>");
        }

        return output.ToArray();
    }

    /// <summary>Writes a part.</summary>
    /// <param name="zip">The package.</param>
    /// <param name="name">The part name.</param>
    /// <param name="content">The content.</param>
    internal static void Write(ZipArchive zip, string name, string content)
    {
        using var stream = zip.CreateEntry(name).Open();
        stream.Write(Encoding.UTF8.GetBytes(content));
    }

    /// <summary>A generated document.</summary>
    /// <param name="Body">The blocks of the body.</param>
    /// <param name="Section">The settings of the last section.</param>
    /// <param name="Numbering">The list definitions.</param>
    /// <param name="Missing">The optional parts that are left out.</param>
    internal sealed record Parts(string Body, string Section, string Numbering, Missing Missing);
}
