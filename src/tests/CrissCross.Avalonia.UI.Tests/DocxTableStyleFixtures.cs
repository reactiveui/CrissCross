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

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx table style tests share.</summary>
internal static class DocxTableStyleFixtures
{
    /// <summary>The native document part path.</summary>
    internal const string DocumentPartPath = "word/document.xml";

    /// <summary>The HTML style attribute name.</summary>
    internal const string HtmlStyleAttribute = "style";

    /// <summary>The native table properties element name.</summary>
    internal const string TablePropertiesElement = "tblPr";

    /// <summary>The native table borders element name.</summary>
    internal const string TableBordersElement = "tblBorders";

    /// <summary>The WordprocessingML namespace.</summary>
    internal static readonly XNamespace Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>Creates a package with a native border variant CSS cannot represent exactly.</summary>
    /// <returns>The native package.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>archive.GetEntry(DocumentPartPath)</c> is <see langword="null"/>.</exception>
    internal static byte[] NativeBorderPackage()
    {
        var bytes = DocxDocumentConverter.ToDocx("<table style='border:2px dashed #112233'><tr><td>Native</td></tr></table>");
        using var stream = new MemoryStream();
        stream.Write(bytes);
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            var entry = archive.GetEntry(DocumentPartPath) ?? throw new InvalidDataException("Missing document part.");
            XElement xml;
            using (var input = entry.Open())
            {
                xml = XElement.Load(input);
            }

            var border = Find(xml, TableBordersElement).Element(Word + "top") ?? throw new InvalidDataException("Missing border.");
            border.SetAttributeValue(Word + "val", "dashDotStroked");
            border.SetAttributeValue(Word + "space", "7");
            entry.Delete();
            using var output = archive.CreateEntry(DocumentPartPath).Open();
            xml.Save(output);
        }

        return stream.ToArray();
    }

    /// <summary>Reads the main native Word XML part.</summary>
    /// <param name="bytes">The package bytes.</param>
    /// <returns>The main Word XML.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>archive.GetEntry(DocumentPartPath)</c> is <see langword="null"/>.</exception>
    internal static XElement ReadXml(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var entry = archive.GetEntry(DocumentPartPath) ?? throw new InvalidDataException("Missing document part.");
        using var part = entry.Open();
        return XElement.Load(part);
    }

    /// <summary>Finds the first native element with a particular name.</summary>
    /// <param name="xml">The document XML.</param>
    /// <param name="name">The native local name.</param>
    /// <returns>The matching element.</returns>
    /// <exception cref="InvalidDataException">The table XML has no element with the requested name.</exception>
    internal static XElement Find(XElement xml, string name)
    {
        using var enumerator = xml.Descendants(Word + name).GetEnumerator();
        return enumerator.MoveNext()
            ? enumerator.Current
            : throw new InvalidDataException($"Missing {name} element.");
    }

    /// <summary>Reads a required native XML attribute through a checked element path.</summary>
    /// <param name="xml">The document containing the native elements.</param>
    /// <param name="container">The container element local name.</param>
    /// <param name="child">The child element local name.</param>
    /// <param name="attribute">The attribute local name.</param>
    /// <returns>The required attribute value.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>parent.Element(Word + child)</c> is <see langword="null"/>.</exception>
    internal static string Value(XElement xml, string container, string child, string attribute)
    {
        var parent = Find(xml, container);
        var element = parent.Element(Word + child)
            ?? throw new InvalidDataException($"Missing {child} element.");
        var value = element.Attribute(Word + attribute)
            ?? throw new InvalidDataException($"Missing {attribute} attribute.");
        return value.Value;
    }

    /// <summary>Collects independent Open XML schema failures.</summary>
    /// <param name="bytes">The package bytes.</param>
    /// <returns>The validation messages.</returns>
    internal static List<string> SchemaErrors(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var document = WordprocessingDocument.Open(stream, false);
        var errors = new List<string>();
        foreach (var error in new OpenXmlValidator(FileFormatVersions.Microsoft365).Validate(document))
        {
            errors.Add(error.Description);
        }

        return errors;
    }
}
