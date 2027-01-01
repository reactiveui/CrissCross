// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RtfTableImportFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RtfDocumentConverter</c>.</summary>
public sealed partial class RtfDocumentConverterTests
{
    /// <summary>Reads horizontal merge placeholders as a single HTML cell.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_HorizontalMerge_CombinesCellsAndWidth()
    {
        const string Rtf = @"{\rtf1\ansi\trowd\clmgf\cellx1500\clmrg\cellx3000\cellx4500\pard\intbl A\cell B\cell C\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        var cells = document.QuerySelectorAll("td");
        await Assert.That(cells.Count).IsEqualTo(MergedCellCount);
        await Assert.That(cells[0].GetAttribute(ColumnSpanAttribute)).IsEqualTo("2");
        await Assert.That(cells[0].TextContent).IsEqualTo("AB");
        await Assert.That(cells[0].GetAttribute(StyleAttribute)!).Contains(WideCell);
        await Assert.That(cells[1].TextContent).IsEqualTo("C");
    }

    /// <summary>Matches vertical continuations by physical column boundaries.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_VerticalMerge_ExtendsOriginAcrossRows()
    {
        const string Rtf = @"{\rtf1\trowd\clvmgf\cellx1500\cellx3000\intbl A\cell B\cell\row"
            + @"\trowd\clvmrg\cellx1500\cellx3000\intbl\cell C\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        var rows = document.QuerySelectorAll("tr");
        await Assert.That(rows.Count).IsEqualTo(MergedCellCount);
        await Assert.That(rows[0].QuerySelector("td")!.GetAttribute("rowspan")).IsEqualTo("2");
        await Assert.That(rows[1].QuerySelectorAll("td").Count).IsEqualTo(1);
        await Assert.That(rows[1].TextContent).IsEqualTo("C");
    }

    /// <summary>Reads a rectangular merge using both native merge directions.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_RectangularMerge_PreservesBothSpans()
    {
        const string Rtf = @"{\rtf1\trowd\clmgf\clvmgf\cellx1500\clmrg\clvmgf\cellx3000\intbl A\cell\cell\row"
            + @"\trowd\clmgf\clvmrg\cellx1500\clmrg\clvmrg\cellx3000\intbl\cell\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        var cells = document.QuerySelectorAll("td");
        await Assert.That(cells.Count).IsEqualTo(1);
        await Assert.That(cells[0].GetAttribute(ColumnSpanAttribute)).IsEqualTo("2");
        await Assert.That(cells[0].GetAttribute("rowspan")).IsEqualTo("2");
        await Assert.That(cells[0].TextContent).IsEqualTo("A");
    }

    /// <summary>Reads Word's trailing nested definition and ignores legacy reader fallback text.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_TrailingNestedProperties_PreservesParentContents()
    {
        const string Rtf = @"{\rtf1\trowd\cellx4500\intbl\itap1 before"
            + @"\pard\intbl\itap2 inside\nestcell{\nonesttables duplicate\par}"
            + @"{\*\nesttableprops\trowd\cellx1500\nestrow}"
            + @"\pard\intbl\itap1 after\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        await Assert.That(document.QuerySelectorAll("table").Count).IsEqualTo(MergedCellCount);
        await Assert.That(document.QuerySelector(NestedCell)!.TextContent).IsEqualTo("inside");
        await Assert.That(document.QuerySelector("td")!.TextContent).IsEqualTo("beforeinsideafter");
        await Assert.That(document.QuerySelector(NestedCell)!.GetAttribute(StyleAttribute)!).Contains(NarrowCell);
    }

    /// <summary>Reads a nested table that follows a second definition of the open row, which belongs to the parent only.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_RowDefinedAgainBeforeANestedTable_KeepsTheTablesApart()
    {
        const string Rtf = @"{\rtf1\trowd\cellx4500\intbl\itap1 before\trowd\cellx3000"
            + @"\itap2 inside\nestcell{\*\nesttableprops\trowd\cellx1500\nestrow}"
            + @"\itap1 after\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        await Assert.That(document.QuerySelector("td")!.TextContent).IsEqualTo("beforeinsideafter");
        await Assert.That(document.QuerySelector("td")!.GetAttribute(StyleAttribute)!).Contains(WideCell);
        await Assert.That(document.QuerySelector(NestedCell)!.TextContent).IsEqualTo("inside");
        await Assert.That(document.QuerySelector(NestedCell)!.GetAttribute(StyleAttribute)!).Contains(NarrowCell);
    }

    /// <summary>Keeps the left edge that a second definition gives an open row, for that row and for the rows after it.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_LeftEdgeOfAnOpenRow_CarriesOverToTheNextRow()
    {
        const string Rtf = @"{\rtf1\trowd\cellx4500\intbl a\trowd\trleft300\cellx1500\cell\row"
            + @"\intbl b\trowd\cellx1500\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        var cells = document.QuerySelectorAll("td");
        await Assert.That(cells.Count).IsEqualTo(MergedCellCount);
        await Assert.That(cells[0].GetAttribute(StyleAttribute)!).Contains("width:80px");
        await Assert.That(cells[1].GetAttribute(StyleAttribute)!).Contains("width:80px");
    }

    /// <summary>Converts native cell shading, border geometry, and explicit width.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_CellDecoration_PreservesDimensionsAndColors()
    {
        const string Rtf = @"{\rtf1{\colortbl;\red255\green0\blue0;\red0\green0\blue255;}"
            + @"\trowd\clftsWidth3\clwWidth1800\clcbpat1\clvertalc"
            + @"\clbrdrt\brdrdb\brdrw30\brdrcf2\cellx3000\intbl decorated\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        var style = document.QuerySelector("td")!.GetAttribute(StyleAttribute)!;
        await Assert.That(style).Contains("width:120px");
        await Assert.That(style).Contains("background-color:#FF0000");
        await Assert.That(style).Contains("border-top:2px double #0000FF");
        await Assert.That(style).Contains("vertical-align:middle");
    }

    /// <summary>Draws each border style Word names, and keeps the solid default for a word that only resembles one.</summary>
    /// <param name="word">The control word after the border side.</param>
    /// <param name="expected">The CSS border style.</param>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("brdrs", "solid")]
    [Arguments("brdrdb", "double")]
    [Arguments("brdrdash", "dashed")]
    [Arguments("brdrdot", "dotted")]
    [Arguments("brdrnil", "none")]
    [Arguments("brdrnone", "none")]
    [Arguments("brdrx", "solid")]
    [Arguments("brdrdx", "solid")]
    [Arguments("brdrdashd", "solid")]
    [Arguments("brdrdasx", "solid")]
    [Arguments("brdrnix", "solid")]
    [Arguments("brdrnonx", "solid")]
    [Arguments("brdrhair", "solid")]
    public async Task ToHtml_BorderWord_NamesItsStyle(string word, string expected)
    {
        var rtf = @"{\rtf1\trowd\clbrdrt\" + word + @"\brdrw30\cellx3000\intbl a\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(rtf));
        var style = document.QuerySelector("td")!.GetAttribute(StyleAttribute) ?? string.Empty;
        string[] styles = ["solid", "double", "dashed", "dotted", "none"];

        await Assert.That(Array.Find(styles, name => style.Contains($" {name}", StringComparison.Ordinal)) ?? string.Empty).IsEqualTo(expected);
    }

    /// <summary>Uses the final row definition when Word repeats properties after cell contents.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_RepeatedRowDefinition_UsesTrailingProperties()
    {
        const string Rtf = @"{\rtf1\trowd\cellx1500\intbl A\cell"
            + @"{\trowd\cellx3000\row}}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        await Assert.That(document.QuerySelectorAll("td").Count).IsEqualTo(1);
        await Assert.That(document.QuerySelector("td")!.TextContent).IsEqualTo("A");
        await Assert.That(document.QuerySelector("td")!.GetAttribute(StyleAttribute)!).Contains(WideCell);
    }

    /// <summary>Keeps the outer edge border supplied by a horizontal continuation cell.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_MergedCellEdge_PreservesContinuationBorder()
    {
        const string Rtf = @"{\rtf1\trowd\clmgf\clbrdrl\brdrs\brdrw15\cellx1500"
            + @"\clmrg\clbrdrr\brdrdash\brdrw30\cellx3000\intbl A\cell\cell\row}";
        var document = HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf));
        var style = document.QuerySelector("td")!.GetAttribute(StyleAttribute)!;
        await Assert.That(style).Contains("border-left:1px solid currentColor");
        await Assert.That(style).Contains("border-right:2px dashed currentColor");
    }

    /// <summary>Retains inherited row geometry when the next row omits its definition.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToHtml_InheritedRowDefinition_PreservesCellWidths()
    {
        const string Rtf = @"{\rtf1\trowd\cellx1500\intbl A\cell\row\intbl B\cell\row}";
        var cells = (HtmlDocumentParser.Parse(RtfDocumentConverter.ToHtml(Rtf))).QuerySelectorAll("td");
        await Assert.That(cells.Count).IsEqualTo(MergedCellCount);
        await Assert.That(cells[1].TextContent).IsEqualTo("B");
        await Assert.That(cells[1].GetAttribute(StyleAttribute)!).Contains(NarrowCell);
    }

    /// <summary>Pastes a native merged RTF table when the clipboard has no HTML representation.</summary>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Paste_RtfOnlyClipboard_PreservesMergedTable()
    {
        var clipboard = new RichTextMemoryClipboardAdapter { RtfText = @"{\rtf1\trowd\clmgf\cellx1500\clmrg\cellx3000\intbl merged\cell\cell\row}" };
        var editor = new RichTextBox { ClipboardAdapter = clipboard };
        await editor.PasteFromClipboardAsync();
        var document = HtmlDocumentParser.Parse(editor.Html);
        await Assert.That(document.QuerySelector("td")!.GetAttribute(ColumnSpanAttribute)).IsEqualTo("2");
        await Assert.That(document.QuerySelector("td")!.TextContent).IsEqualTo("merged");
        editor.Undo();
        await Assert.That(editor.PlainText).IsEqualTo(string.Empty);
        editor.Redo();
        await Assert.That((HtmlDocumentParser.Parse(editor.Html)).QuerySelector("td")!.TextContent).IsEqualTo("merged");
    }

    /// <summary>Rejects malformed merge ranges and cell definitions instead of losing structure.</summary>
    /// <param name="rtf">The invalid table fixture.</param>
    /// <returns>The test execution task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(@"{\rtf1\trowd\clmrg\cellx1500\intbl A\cell\row}")]
    [Arguments(@"{\rtf1\trowd\clvmrg\cellx1500\intbl A\cell\row}")]
    [Arguments(@"{\rtf1\trowd\cellx1500\cellx1000\intbl A\cell\row}")]
    [Arguments(@"{\rtf1\trowd\cellx1500\cellx3000\intbl A\cell\row}")]
    [Arguments(@"{\rtf1\trowd\cellx1500\intbl A\cell}")]
    [Arguments(@"{\rtf1\itap3 orphan}")]
    public async Task ToHtml_InvalidTable_ThrowsFormatException(string rtf) =>
        await Assert.That(() => RtfDocumentConverter.ToHtml(rtf)).Throws<FormatException>();
}
