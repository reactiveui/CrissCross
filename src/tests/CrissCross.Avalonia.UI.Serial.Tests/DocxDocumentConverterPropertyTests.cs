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
using static CrissCross.Avalonia.UI.Tests.DocxReaderVariationPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterPropertyTests
{
    /// <summary>Verifies all text of a document is kept in order, when it is read and after it is written and read again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Text_IsKeptInOrder()
    {
        Document.Sample(
            static parts =>
            {
                var html = DocxDocumentConverter.ToHtml(Package(parts));
                var again = DocxDocumentConverter.ToHtml(DocxDocumentConverter.ToDocx(html));
                return HoldsInOrder(html, parts.Body) && HoldsInOrder(again, parts.Body);
            },
            iter: Documents,
            threads: 1);
        await Task.CompletedTask;
    }

    /// <summary>Verifies a table span that is not a count of columns is refused.</summary>
    /// <param name="span">The span.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("0")]
    [Arguments("-1")]
    [Arguments("x")]
    [Arguments("1001")]
    public async Task WrongSpan_IsRefused(string span)
    {
        var body = $"<w:tbl><w:tr><w:tc><w:tcPr><w:gridSpan w:val=\"{span}\"/></w:tcPr><w:p/></w:tc></w:tr></w:tbl>";

        await Assert.That(() => DocxDocumentConverter.ToHtml(Package(new(body, string.Empty, string.Empty, Missing.Nothing))))
            .Throws<InvalidDataException>();
    }

    /// <summary>Verifies a cell that continues a merge which does not start above it keeps its content.</summary>
    /// <param name="above">The properties of the cell above.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("")]
    [Arguments("<w:vMerge/>")]
    [Arguments("<w:gridSpan w:val=\"2\"/><w:vMerge w:val=\"restart\"/>")]
    public async Task ContinuedCellWithoutStart_KeepsItsText(string above)
    {
        const string Orphan = "<w:tr><w:tc><w:tcPr><w:vMerge/></w:tcPr><w:p><w:r><w:t>orphan</w:t></w:r></w:p></w:tc></w:tr>";
        var body = $"<w:tbl><w:tr><w:tc><w:tcPr>{above}</w:tcPr><w:p/></w:tc></w:tr>{Orphan}</w:tbl>";

        var html = DocxDocumentConverter.ToHtml(Package(new(body, string.Empty, string.Empty, Missing.Nothing)));

        await Assert.That(html).Contains("orphan");
        await Assert.That(html).DoesNotContain("rowspan");
    }
}
