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
using static CrissCross.Avalonia.UI.Tests.DocxTableStyleFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>Fresh table and cell styles use native units and valid property order.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FreshCss_ExportsNativeTableAndCellStyles()
    {
        var bytes = DocxDocumentConverter.ToDocx("""
            <table style='width:50%;padding:1px 2px 3px 4px;border:2px dashed #112233;background-color:#ABCDEF'>
            <tr><td style='width:120px;padding:6px;border:1px solid red;border-left:3px double blue;vertical-align:middle;background-color:rgb(10,20,30)'><p>Styled</p></td></tr>
            </table>
            """);
        var xml = ReadXml(bytes);
        await Assert.That(Value(xml, TablePropertiesElement, "tblW", "w")).IsEqualTo("2500");
        await Assert.That(Value(xml, TablePropertiesElement, "shd", "fill")).IsEqualTo("ABCDEF");
        await Assert.That(Value(xml, "tblCellMar", "left", "w")).IsEqualTo("60");
        await Assert.That(Value(xml, TableBordersElement, "top", "sz")).IsEqualTo("12");
        await Assert.That(Value(xml, "tcPr", "tcW", "w")).IsEqualTo("1800");
        await Assert.That(Value(xml, "tcPr", "vAlign", "val")).IsEqualTo("center");
        await Assert.That(Value(xml, "tcPr", "shd", "fill")).IsEqualTo("0A141E");
        await Assert.That(Value(xml, "tcBorders", "left", "val")).IsEqualTo("double");
        await Assert.That(SchemaErrors(bytes)).IsEmpty();
    }

    /// <summary>Unchanged visible CSS retains native border variants and metadata.</summary>
    /// <returns>The assertion task.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>html.QuerySelector("table")</c> is <see langword="null"/>.</exception>
    [Test]
    public async Task ImportedCss_UnchangedBorderSurvivesFillEdit()
    {
        var original = NativeBorderPackage();
        var html = HtmlDocumentParser.Parse(DocxDocumentConverter.ToHtml(original));
        var table = html.QuerySelector("table") ?? throw new InvalidDataException("Missing imported table.");
        var body = html.Body ?? throw new InvalidDataException("Missing document body.");
        table.SetAttribute(HtmlStyleAttribute, $"{table.GetAttribute(HtmlStyleAttribute)}background-color:#00FF00;");
        var bytes = DocxDocumentConverter.ToDocx(body.InnerHtml);
        var exported = ReadXml(bytes);
        await Assert.That(Value(exported, TableBordersElement, "top", "val")).IsEqualTo("dashDotStroked");
        await Assert.That(Value(exported, TableBordersElement, "top", "space")).IsEqualTo("7");
        await Assert.That(Value(exported, TablePropertiesElement, "shd", "fill")).IsEqualTo("00FF00");
        await Assert.That(SchemaErrors(bytes)).IsEmpty();
    }

    /// <summary>Editing an imported CSS border replaces its visible native formatting.</summary>
    /// <returns>The assertion task.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>html.QuerySelector("table")</c> is <see langword="null"/>.</exception>
    [Test]
    public async Task ImportedCss_ChangedBorderUpdatesNativeFormatting()
    {
        var html = HtmlDocumentParser.Parse(DocxDocumentConverter.ToHtml(NativeBorderPackage()));
        var table = html.QuerySelector("table") ?? throw new InvalidDataException("Missing imported table.");
        var body = html.Body ?? throw new InvalidDataException("Missing document body.");
        table.SetAttribute(HtmlStyleAttribute, "border:4px dotted #445566;width:75%;padding:0;");
        var bytes = DocxDocumentConverter.ToDocx(body.InnerHtml);
        var xml = ReadXml(bytes);
        await Assert.That(Value(xml, TableBordersElement, "top", "val")).IsEqualTo("dotted");
        await Assert.That(Value(xml, TableBordersElement, "top", "sz")).IsEqualTo("24");
        await Assert.That(Value(xml, TableBordersElement, "top", "color")).IsEqualTo("445566");
        await Assert.That(Value(xml, TablePropertiesElement, "tblW", "w")).IsEqualTo("3750");
        await Assert.That(SchemaErrors(bytes)).IsEmpty();
    }

    /// <summary>Cell typography reaches text in an ordinary nested paragraph.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CellTypography_InheritsIntoNestedParagraph()
    {
        var bytes = DocxDocumentConverter.ToDocx(
            "<table><tr><td style='font-family:Consolas;font-size:20px;color:#123456'><p>Inherited</p></td></tr></table>");
        var xml = ReadXml(bytes);
        await Assert.That(Value(xml, "rPr", "rFonts", "ascii")).IsEqualTo("Consolas");
        await Assert.That(Value(xml, "rPr", "sz", "val")).IsEqualTo("30");
        await Assert.That(Value(xml, "rPr", "color", "val")).IsEqualTo("123456");
        await Assert.That(SchemaErrors(bytes)).IsEmpty();
    }
}
