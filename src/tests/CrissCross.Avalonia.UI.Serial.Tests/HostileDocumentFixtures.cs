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

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the hostile document tests share.</summary>
internal static class HostileDocumentFixtures
{
    /// <summary>The number of repeats of the large hostile inputs.</summary>
    internal const int Many = 100_000;

    /// <summary>The depth of nested formatting elements.</summary>
    internal const int NestedFormatting = 125;

    /// <summary>The most pieces of generated markup.</summary>
    internal const int MostPieces = 12;

    /// <summary>The part that holds the body of a document.</summary>
    internal const string DocumentPart = "word/document.xml";

    /// <summary>The number of drawings of one large picture.</summary>
    internal const int Drawings = 200;

    /// <summary>A span that covers more cells than are accepted.</summary>
    internal const int HugeSpan = 1000;

    /// <summary>The longest a reading of a hostile file may take, in milliseconds.</summary>
    internal const int TimeAllowed = 120_000;

    /// <summary>The bytes of the large picture that many drawings share.</summary>
    internal const int LargePictureBytes = 1024 * 1024;

    /// <summary>The namespace of a Word document.</summary>
    internal const string Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>The namespace of package relationships.</summary>
    internal const string Relationships = "http://schemas.openxmlformats.org/package/2006/relationships";

    /// <summary>The namespace of office relationships.</summary>
    internal const string Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    /// <summary>Gets the deepest level of tags under a node.</summary>
    /// <param name="root">The root.</param>
    /// <returns>The number of levels of nodes with children.</returns>
    internal static int Depth(BbCodeNode root)
    {
        var depth = 0;
        for (var node = root; node.Children.Count > 0 && !node.Children[0].IsText; node = node.Children[0])
        {
            depth++;
        }

        return depth;
    }

    /// <summary>Repeats text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="count">The number of times.</param>
    /// <returns>The repeated text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string Repeat(string text, int count) => new StringBuilder(text.Length * count).Insert(0, text, count).ToString();

    /// <summary>Makes a package whose document draws its one picture many times.</summary>
    /// <param name="package">A package with one drawing.</param>
    /// <param name="count">The number of drawings.</param>
    /// <returns>The package.</returns>
    internal static byte[] RepeatDrawing(byte[] package, int count)
    {
        using var stream = new MemoryStream();
        stream.Write(package);
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, leaveOpen: true))
        {
            var entry = zip.GetEntry(DocumentPart)!;
            string xml;
            using (var reader = new StreamReader(entry.Open()))
            {
                xml = reader.ReadToEnd();
            }

            var start = xml.IndexOf("<w:p>", StringComparison.Ordinal);
            var end = xml.IndexOf("</w:p>", StringComparison.Ordinal) + "</w:p>".Length;
            entry.Delete();
            Write(zip, DocumentPart, string.Concat(xml.AsSpan(0, start), Repeat(xml[start..end], count), xml.AsSpan(end)));
        }

        return stream.ToArray();
    }

    /// <summary>Makes a minimal DOCX package.</summary>
    /// <param name="body">The content of the body.</param>
    /// <param name="styles">The style definitions.</param>
    /// <returns>The package.</returns>
    internal static byte[] Package(string body, string styles = "")
    {
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            Write(zip, "[Content_Types].xml", "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"/>");
            Write(zip, "_rels/.rels", $"<Relationships xmlns=\"{Relationships}\"><Relationship Id=\"r1\" Type=\"{Office}/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
            Write(zip, "word/_rels/document.xml.rels", $"<Relationships xmlns=\"{Relationships}\"><Relationship Id=\"r1\" Type=\"{Office}/styles\" Target=\"styles.xml\"/></Relationships>");
            Write(zip, "word/styles.xml", $"<w:styles xmlns:w=\"{Word}\">{styles}</w:styles>");
            Write(zip, DocumentPart, $"<w:document xmlns:w=\"{Word}\"><w:body>{body}</w:body></w:document>");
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
