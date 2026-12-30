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

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx edge tests share.</summary>
internal static class DocxEdgePropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 2_000;

    /// <summary>The most parts a generated document has.</summary>
    internal const int Parts = 6;

    /// <summary>The number of pictures a package already has.</summary>
    internal const int OldPictures = 40;

    /// <summary>The name of the main part.</summary>
    internal const string MainPart = "word/document.xml";

    /// <summary>The name of the relationships of the main part.</summary>
    internal const string MainRelationships = "word/_rels/document.xml.rels";

    /// <summary>The namespace of Word markup.</summary>
    internal const string Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>The namespace of relationship types.</summary>
    internal const string Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    /// <summary>Gets blocks which leave out something a reader might expect. Each holds the text <c>keep</c>.</summary>
    internal static IReadOnlyList<string> Blocks =>
    [
        "<w:p><w:r><w:footnoteReference/><w:endnoteReference/><w:footnoteRef/><w:endnoteRef/><w:t>keep</w:t></w:r></w:p>",
        "<w:p><w:commentRangeStart w:id=\"1\"/><w:r><w:t>keep</w:t></w:r><w:commentRangeEnd w:id=\"1\"/><w:r><w:commentReference w:id=\"1\"/></w:r></w:p>",
        "<w:p><w:commentRangeStart w:id=\"9\"/><w:r><w:t>keep</w:t></w:r><w:commentRangeEnd w:id=\"9\"/><w:r><w:commentReference w:id=\"9\"/></w:r></w:p>",
        "<w:p><w:fldSimple><w:r><w:t>keep</w:t></w:r></w:fldSimple></w:p>",
        "<w:p><w:fldSimple w:instr=\"  \"><w:r><w:t>keep</w:t></w:r></w:fldSimple></w:p>",
        "<w:p><w:r><w:fldChar w:fldCharType=\"begin\"/><w:fldChar w:fldCharType=\"separate\"/><w:t>keep</w:t><w:fldChar w:fldCharType=\"end\"/></w:r></w:p>",
        "<w:p><w:pPr><w:numPr><w:ilvl w:val=\"x\"/><w:numId w:val=\"1\"/></w:numPr></w:pPr><w:r><w:t>keep</w:t></w:r></w:p>",
        "<w:p><w:pPr><w:pStyle w:val=\"s\"/></w:pPr><w:r><w:rPr><w:highlight w:val=\"odd\"/></w:rPr><w:t>keep</w:t></w:r></w:p>",
        "<w:p><w:bookmarkStart w:id=\"3\"/><w:r><w:t>keep</w:t></w:r><w:bookmarkEnd w:id=\"3\"/></w:p>",
        "<w:p><w:hyperlink><w:commentRangeStart w:id=\"1\"/><w:r><w:t>keep</w:t></w:r><w:commentRangeEnd w:id=\"1\"/></w:hyperlink></w:p>",
        "<w:tbl><w:tr><w:tc><w:p><w:r><w:t>keep</w:t></w:r></w:p></w:tc></w:tr></w:tbl>",
        "<w:tbl><w:tr><w:tc><w:tcPr><w:vMerge w:val=\"restart\"/></w:tcPr><w:p><w:r><w:t>keep</w:t></w:r></w:p></w:tc></w:tr>"
            + "<w:tr><w:tc><w:p/></w:tc></w:tr><w:tr><w:tc><w:tcPr><w:vMerge/></w:tcPr><w:p/></w:tc></w:tr></w:tbl>",
        "<w:tbl><w:tblPr><w:tblBorders><w:top/><w:left w:val=\"odd\"/></w:tblBorders></w:tblPr><w:tr><w:tc><w:p><w:r><w:t>keep</w:t></w:r></w:p></w:tc></w:tr></w:tbl>",
        "<w:sdt><w:sdtContent><w:p><w:r><w:t>keep</w:t></w:r></w:p></w:sdtContent></w:sdt>",
        "<w:p><w:ins w:id=\"1\"><w:r><w:t>keep</w:t></w:r></w:ins><w:del w:id=\"2\"><w:r><w:delText>gone</w:delText></w:r></w:del></w:p>",
        "<w:p><w:commentRangeEnd w:id=\"5\"/><w:r><w:t>keep</w:t></w:r><w:commentRangeStart w:id=\"5\"/></w:p>",
        "<w:p><w:pPr><w:sectPr/></w:pPr><w:r><w:t>keep</w:t></w:r></w:p>",
        "<w:p><w:r><w:drawing><a:blip xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" r:embed=\"img\"/></w:drawing><w:t>keep</w:t></w:r></w:p>",
    ];

    /// <summary>Gets content type lists which leave out something about the picture.</summary>
    internal static IReadOnlyList<string> ContentTypes =>
    [
        string.Empty,
        "<Default Extension=\"png\"/><Override PartName=\"/word/media/a.png\"/>",
        "<Default/><Override/><Default Extension=\"jpg\" ContentType=\"image/jpeg\"/>",
    ];

    /// <summary>Gets the comment parts: none at all, a relationship to a part that is not there, and a comment without text.</summary>
    internal static IReadOnlyList<string?> Comments => [null, string.Empty, "<w:comment w:id=\"1\"/>"];

    /// <summary>Gets HTML which asks the writer for something unusual. Each holds the text <c>keep</c>.</summary>
    internal static IReadOnlyList<string> Html =>
    [
        "<p>keep<span></span></p><h9>x</h9><h0>y</h0>",
        "<table><tr><td><table><tr><td>keep</td></tr></table></td><td></td><td><div></div></td></tr></table>",
        "<template data-docx-region-type='default' data-docx-region='header'></template><p>keep</p>",
        "<div data-docx-region='header' data-page-variant='even'>head</div><p>keep</p>",
        "<div data-docx-region='header' data-page-variant='first'></div><p>keep</p>",
        "<ul><li>keep</li></ul><ol style='list-style-type:odd'><li>x</li></ol><ol start='3'><li>y</li></ol>",
        "<p><ins data-docx-native-revision-id='1'>keep</ins><ins data-docx-native-revision-id='1'>y</ins><ins>z</ins></p>",
        "<p><mark data-comment-id='c' data-comment='note'>keep</mark><mark data-comment-id='c' data-comment='note'>y</mark></p>",
        "<p><img src='data:image/png;base64,AAAA'><img src='data:image/png;base64,AAAA'>keep</p>",
        "<table style='border:wavy 1px'><tr><td style='border:none'>keep</td></tr></table>",
        "<table><tr><th>keep</th><script></script></tr></table><template></template>",
        "<section><p>keep</p></section><section><p>y</p></section>",
        "<p><ins data-revision-id='abc'>keep</ins><del data-revision-id='1'>y</del></p>",
        "<p><ins data-docx-native-revision-id='1'>keep</ins><ins data-docx-native-revision-id='2'>a</ins><ins data-docx-native-revision-id='3'>b</ins>"
            + "<ins data-docx-native-revision-id='1'>c</ins><ins data-docx-native-revision-id='2'>d</ins><ins>e</ins><ins>f</ins></p>",
    ];

    /// <summary>Gets words Word and CSS use for a line, a marker or a highlight, and some they do not.</summary>
    internal static IReadOnlyList<string> Keywords =>
    [
        "double", "dashed", "dashSmallGap", "dashDotStroked", "dotDash", "dotDotDash", "dotted", "inset", "threeDEngrave", "outset", "threeDEmboss",
        "none", "hidden", "solid", "groove", "ridge", "upper-roman", "lower-roman", "upper-alpha", "upper-latin", "lower-alpha", "lower-latin",
        "disc", "circle", "square", "decimal", "green", "darkBlue", "darkCyan", "darkGreen", "darkMagenta", "darkRed", "darkYellow", "darkGray", "lightGray",
    ];

    /// <summary>Adds pictures with the names the writer gives new ones.</summary>
    /// <param name="package">The package.</param>
    /// <returns>The package with the pictures.</returns>
    internal static byte[] WithOldPictures(byte[] package)
    {
        using var output = new MemoryStream();
        output.Write(package);
        using (var zip = new ZipArchive(output, ZipArchiveMode.Update, leaveOpen: true))
        {
            for (var number = 0; number < OldPictures; number++)
            {
                Write(zip, $"word/media/crisscross-{number}.png", "old");
            }
        }

        return output.ToArray();
    }

    /// <summary>Counts the pictures of a package.</summary>
    /// <param name="package">The package.</param>
    /// <returns>The number of media parts.</returns>
    internal static int CountPictures(byte[] package)
    {
        using var zip = new ZipArchive(new MemoryStream(package), ZipArchiveMode.Read);
        var pictures = 0;
        foreach (var entry in zip.Entries)
        {
            pictures += entry.FullName.StartsWith("word/media/", StringComparison.Ordinal) ? 1 : 0;
        }

        return pictures;
    }

    /// <summary>Reads the main part of a package.</summary>
    /// <param name="package">The package.</param>
    /// <returns>The XML of the main part.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ReadBody(byte[] package) => ReadPart(package, MainPart);

    /// <summary>Reads a part of a package.</summary>
    /// <param name="package">The package.</param>
    /// <param name="name">The part name.</param>
    /// <returns>The text of the part.</returns>
    internal static string ReadPart(byte[] package, string name)
    {
        using var zip = new ZipArchive(new MemoryStream(package), ZipArchiveMode.Read);
        using var reader = new StreamReader(zip.GetEntry(name)!.Open());
        return reader.ReadToEnd();
    }

    /// <summary>Gives a package a settings part.</summary>
    /// <param name="package">The package.</param>
    /// <param name="settings">The content of the settings part, or null for none.</param>
    /// <returns>The new package.</returns>
    internal static byte[] WithSettings(byte[] package, string? settings)
    {
        if (settings is null)
        {
            return package;
        }

        const string Added = $"<Relationship Id=\"settings\" Type=\"{Office}/settings\" Target=\"settings.xml\"/>";
        var relationships = ReadPart(package, MainRelationships).Replace("</Relationships>", $"{Added}</Relationships>", StringComparison.Ordinal);
        using var output = new MemoryStream();
        output.Write(package);
        using (var zip = new ZipArchive(output, ZipArchiveMode.Update, leaveOpen: true))
        {
            Replace(zip, MainRelationships, relationships);
            Replace(zip, "word/settings.xml", $"<w:settings xmlns:w=\"{Word}\">{settings}</w:settings>");
        }

        return output.ToArray();
    }

    /// <summary>Writes a part in place of any of the same name.</summary>
    /// <param name="zip">The package.</param>
    /// <param name="name">The part name.</param>
    /// <param name="content">The content.</param>
    internal static void Replace(ZipArchive zip, string name, string content)
    {
        zip.GetEntry(name)?.Delete();
        Write(zip, name, content);
    }

    /// <summary>Makes the directory of a package say every part holds one byte.</summary>
    /// <param name="package">The package.</param>
    /// <returns>The changed package.</returns>
    internal static byte[] WithShortDeclaredLength(byte[] package)
    {
        const int SizeOffset = 24;
        ReadOnlySpan<byte> entry = [0x50, 0x4B, 0x01, 0x02];
        using var stored = new MemoryStream();
        using (var source = new ZipArchive(new MemoryStream(package), ZipArchiveMode.Read))
        using (var target = new ZipArchive(stored, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var part in source.Entries)
            {
                using var read = part.Open();
                using var written = target.CreateEntry(part.FullName, CompressionLevel.NoCompression).Open();
                read.CopyTo(written);
            }
        }

        var bytes = stored.ToArray();
        for (var index = 0; index <= bytes.Length - entry.Length; index++)
        {
            if (bytes.AsSpan(index, entry.Length).SequenceEqual(entry))
            {
                BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(index + SizeOffset), 1);
            }
        }

        return bytes;
    }

    /// <summary>Makes a ZIP of text parts.</summary>
    /// <param name="parts">The name and text of each part.</param>
    /// <returns>The ZIP.</returns>
    internal static async Task<byte[]> ZipOfAsync(params Drawn<string, string>[] parts)
    {
        await using var output = new MemoryStream();
        await using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, text) in parts)
            {
                await using var stream = await zip.CreateEntry(name).OpenAsync();
                await stream.WriteAsync(Encoding.UTF8.GetBytes(text));
            }
        }

        return output.ToArray();
    }

    /// <summary>Makes a package.</summary>
    /// <param name="body">The blocks of the body.</param>
    /// <param name="comments">The comments: null for none, empty for a relationship to nothing.</param>
    /// <param name="types">The content types.</param>
    /// <returns>The package.</returns>
    internal static byte[] Package(string body, string? comments, string types)
    {
        const string Relationships = "http://schemas.openxmlformats.org/package/2006/relationships";
        const string Namespaces = $"xmlns:w=\"{Word}\" xmlns:r=\"{Office}\"";
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            var relationships = new StringBuilder($"<Relationship Id=\"img\" Type=\"{Office}/image\" Target=\"media/a.png\"/>");
            _ = relationships.Append($"<Relationship Id=\"head\" Type=\"{Office}/header\" Target=\"header1.xml\"/>");
            _ = relationships.Append($"<Relationship Id=\"styles\" Type=\"{Office}/styles\" Target=\"styles.xml\"/>");
            if (comments is not null)
            {
                _ = relationships.Append($"<Relationship Id=\"comments\" Type=\"{Office}/comments\" Target=\"comments.xml\"/>");
                if (comments.Length > 0)
                {
                    Write(zip, "word/comments.xml", $"<w:comments {Namespaces}>{comments}</w:comments>");
                }
            }

            Write(zip, "[Content_Types].xml", $"<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">{types}</Types>");
            const string Styles = "<w:docDefaults/><w:style w:type=\"paragraph\" w:styleId=\"s\"><w:pPr><w:numPr><w:numId w:val=\"1\"/></w:numPr></w:pPr></w:style>";
            Write(zip, "word/styles.xml", $"<w:styles {Namespaces}>{Styles}</w:styles>");
            _ = relationships.Append($"<Relationship Id=\"numbering\" Type=\"{Office}/numbering\" Target=\"nothing.xml\"/>");
            Write(
                zip,
                "customXml/crisscross-revision-identifiers.xml",
                "<r:revisions xmlns:r=\"urn:crisscross:revision-identifiers:1\"><r:revision native=\"1\"/><r:revision/></r:revisions>");
            Write(zip, "word/media/a.png", "picture");
            Write(zip, "_rels/.rels", $"<Relationships xmlns=\"{Relationships}\"><Relationship Id=\"r1\" Type=\"{Office}/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
            Write(zip, MainRelationships, $"<Relationships xmlns=\"{Relationships}\">{relationships}</Relationships>");

            // A header whose root is not the usual one still reads.
            Write(zip, "word/header1.xml", $"<w:other {Namespaces}><w:p><w:bookmarkStart w:id=\"4\" w:name=\"n\"/><w:r><w:t>head</w:t></w:r></w:p></w:other>");
            const string Section = "<w:sectPr><w:headerReference w:type=\"default\" r:id=\"head\"/></w:sectPr>";
            Write(zip, MainPart, $"<w:document {Namespaces}><w:body>{body}{Section}</w:body></w:document>");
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
}
