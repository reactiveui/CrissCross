// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.DocxSchemaFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>Editor paper settings become native Word section settings.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Export_PreservesEditorPaperGeometry()
    {
        var editor = new RichTextBox { PageSize = new(PaperWidth, PaperHeight), PagePadding = new(PaperMargin) };
        editor.SetHtml("<html><body style='font-family:Consolas'><p>Custom paper</p></body></html>");
        await using var stream = new MemoryStream();
        editor.Save(stream, RichTextDataFormat.Docx);
        stream.Position = 0;
        using var document = WordprocessingDocument.Open(stream, false);
        var body = Required(document.MainDocumentPart?.Document?.Body);
        var section = Required(body.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.SectionProperties>());
        var size = Required(section.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.PageSize>());
        var margins = Required(section.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.PageMargin>());
        var font = FindFont(body);
        await Assert.That(Required(size.Width).Value).IsEqualTo((uint)(PaperWidth * TwipsPerPixel));
        await Assert.That(Required(size.Height).Value).IsEqualTo((uint)(PaperHeight * TwipsPerPixel));
        await Assert.That(Required(margins.Left).Value).IsEqualTo((uint)(PaperMargin * TwipsPerPixel));
        await Assert.That(Required(font.Ascii).Value).IsEqualTo("Consolas");
        await Assert.That(ValidationErrors(document)).IsEmpty();
    }

    /// <summary>Fresh packages containing rich elements satisfy Office schema constraints.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Export_RichElementsProduceValidWordprocessingPackage()
    {
        var editor = new RichTextBox();
        editor.SetHtml($"<p><strong>\u65E5\u672C\u8A9E</strong> <a href='https://avaloniaui.net'>Link</a><img src='{ImageSource}' width='16' height='16'></p>" // Japanese: nihongo
            + "<ol start='3'><li>One</li><li>Two</li></ol><table><tr><td colspan='2'>Merged</td></tr><tr><td>A</td><td>B</td></tr></table>"
            + "<p style='break-before:page;font-family:Consolas;color:#FF0000'>Page two</p>");
        await using var stream = new MemoryStream();
        editor.Save(stream, RichTextDataFormat.Docx);
        stream.Position = 0;
        using var document = WordprocessingDocument.Open(stream, false);
        await Assert.That(ValidationErrors(document)).IsEmpty();
        await Assert.That(document.MainDocumentPart?.Document?.Body?.InnerText).Contains("\u65E5\u672C\u8A9E");
        await Assert.That(stream.CanRead).IsTrue();
    }

    /// <summary>A real Word package remains valid after importing and editing its text.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NativeWordFixture_EditAndExportRemainsSchemaValid()
    {
        var editor = new RichTextBox();
        await using (var input = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", NativeFixtureName)))
        {
            editor.Load(input, RichTextDataFormat.Docx);
        }

        editor.Select(0, "CrissCross".Length);
        editor.ReplaceSelection("CrissCross edited");
        await using var output = new MemoryStream();
        editor.Save(output, RichTextDataFormat.Docx);
        output.Position = 0;
        using var package = WordprocessingDocument.Open(output, false);
        await Assert.That(ValidationErrors(package)).IsEmpty();
        await Assert.That(package.MainDocumentPart?.Document?.Body?.InnerText).Contains("CrissCross edited");
        await Assert.That(package.MainDocumentPart?.Document?.Body?.InnerText).Contains("\u65E5\u672C\u8A9E");
        await File.WriteAllBytesAsync(Path.Combine(Path.GetTempPath(), "CrissCrossEditedWordFixture.docx"), output.ToArray());
    }
}
