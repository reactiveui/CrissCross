// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextTablePaginationFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PagedDocumentPresenter</c>.</summary>
public sealed partial class PagedDocumentPresenterTests
{
    /// <summary>A long table flows across sheets at row boundaries.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TableRows_FlowAcrossSheetsAndMapCaret()
    {
        var document = new FlowDocument();
        document.SetText("<table><tr><td>First</td><td>A</td></tr><tr><td>Second</td><td>B</td></tr><tr><td>Third</td><td>C</td></tr></table>");
        var surface = new PagedDocumentPresenter { Document = document, PageSize = new(RichTextTablePaginationFixtures.PageWidth, PageHeight), PagePadding = new(Margin) };
        surface.Measure(new(RichTextTablePaginationFixtures.PageWidth, double.PositiveInfinity));
        surface.Arrange(new(surface.DesiredSize));
        await Assert.That(surface.PageCount).IsGreaterThan(1);
        await Assert.That(surface.HasOverflow).IsFalse();
        var offset = document.PlainText.IndexOf("Second", StringComparison.Ordinal);
        var caret = surface.GetDocumentCaretRect(offset);
        await Assert.That(caret.Top).IsGreaterThan(PageHeight);
        await Assert.That(surface.GetDocumentPosition(new(caret.Left, caret.Top + (caret.Height * RichTextTablePaginationFixtures.Half)))).IsEqualTo(offset);
    }
}
