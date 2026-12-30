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
using static CrissCross.Avalonia.UI.Tests.DocxNumberingFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>Imported custom numbering and instance start overrides survive text edits.</summary>
    /// <returns>The assertion task.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>parsed.QuerySelector("ol")</c> is <see langword="null"/>.</exception>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NativeNumbering_EditExport_PreservesDefinitionsAndReferences()
    {
        var fixture = CreateNumberingFixture();
        var original = ReadPart(fixture, NumberingPartPath);
        var html = DocxDocumentConverter.ToHtml(fixture);
        var parsed = HtmlDocumentParser.Parse(html);
        var list = parsed.QuerySelector("ol") ?? throw new InvalidDataException("Missing ordered list.");
        var style = list.GetAttribute("style") ?? throw new InvalidDataException("Missing ordered list style.");
        await Assert.That(list.GetAttribute("start")).IsEqualTo(ExpectedListStart.ToString(System.Globalization.CultureInfo.InvariantCulture));
        await Assert.That(style).Contains("upper-roman");
        var output = DocxDocumentConverter.ToDocx(html.Replace(FirstItemText, "Edited", StringComparison.Ordinal));
        await Assert.That(XNode.DeepEquals(original, ReadPart(output, NumberingPartPath))).IsTrue();
        var before = ReadPart(fixture, DocumentPartPath);
        var after = ReadPart(output, DocumentPartPath);
        await Assert.That(Value(before, Word + NativeNumberProperties, Word + NativeNumberId, Word + "val"))
            .IsEqualTo(Value(after, Word + NativeNumberProperties, Word + NativeNumberId, Word + "val"));
        await Assert.That(after.ToString()).Contains("Edited");
        await Assert.That(ValidationErrors(output)).IsEmpty();
    }

    /// <summary>Fresh Roman lists export their start and format as valid native properties.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HtmlRomanList_Export_UsesNativeFormatAndStart()
    {
        var bytes = DocxDocumentConverter.ToDocx("<ol start='7' style='list-style-type:lower-roman'><li>First</li><li>Second</li></ol>");
        var numbering = ReadPart(bytes, NumberingPartPath);
        await Assert.That(Value(numbering, Word + "lvl", Word + NativeNumberFormat, Word + "val")).IsEqualTo("lowerRoman");
        await Assert.That(Value(numbering, Word + "lvl", Word + "start", Word + "val"))
            .IsEqualTo(ExpectedListStart.ToString(System.Globalization.CultureInfo.InvariantCulture));
        await Assert.That(ValidationErrors(bytes)).IsEmpty();
    }

    /// <summary>Removing an imported list overrides preserved native numbering.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ImportedList_ToggleOff_ExportsExplicitNumberingReset()
    {
        var editor = ImportEditor(CreateNumberingFixture());
        editor.Select(0, FirstItemText.Length);
        editor.ToggleNumberedList();
        var bytes = ExportEditor(editor);
        await Assert.That(Value(ReadPart(bytes, DocumentPartPath), Word + NativeNumberProperties, Word + NativeNumberId, Word + "val")).IsEqualTo("0");
        await Assert.That(ValidationErrors(bytes)).IsEmpty();
    }

    /// <summary>Changing an imported Roman list to bullets allocates native bullet numbering.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ImportedList_ToggleBullets_ExportsNewBulletNumbering()
    {
        var fixture = CreateNumberingFixture();
        var originalId = Value(ReadPart(fixture, DocumentPartPath), Word + NativeNumberProperties, Word + NativeNumberId, Word + "val");
        var editor = ImportEditor(fixture);
        editor.Select(0, FirstItemText.Length);
        editor.ToggleBulletedList();
        var bytes = ExportEditor(editor);
        var numberId = Value(ReadPart(bytes, DocumentPartPath), Word + NativeNumberProperties, Word + NativeNumberId, Word + "val");
        await Assert.That(numberId == originalId).IsFalse();
        await Assert.That(numberId == "0").IsFalse();
        await Assert.That(MarkerFormat(ReadPart(bytes, NumberingPartPath), numberId)).IsEqualTo("bullet");
        await Assert.That(ValidationErrors(bytes)).IsEmpty();
    }
}
