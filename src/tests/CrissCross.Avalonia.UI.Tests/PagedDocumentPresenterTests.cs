// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for the page break rules of <see cref="PagedDocumentPresenter"/>.</summary>
public sealed class PagedDocumentPresenterTests
{
    /// <summary>Where the listed block starts.</summary>
    private const int BlockStart = 4;

    /// <summary>No document, or no block that asks for a sheet, lists nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindPageBreakStarts_IsNullWithoutBreaks()
    {
        var document = new FlowDocument();
        document.SetText("<p>a</p><p>b</p>");

        await Assert.That(PagedDocumentPresenter.FindPageBreakStarts(null)).IsNull();
        await Assert.That(PagedDocumentPresenter.FindPageBreakStarts(document)).IsNull();
    }

    /// <summary>A block that asks for a new sheet is listed where it starts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindPageBreakStarts_ListsTheBlocks()
    {
        var document = new FlowDocument();
        document.SetText("<p>a</p><p style=\"page-break-before: always\">b</p>");

        var starts = PagedDocumentPresenter.FindPageBreakStarts(document);

        await Assert.That(starts).IsNotNull();
        var segments = document.Segments;
        var expected = -1;
        for (var i = segments.Count - 1; i >= 0; i--)
        {
            expected = segments[i].BreakPageBefore ? segments[i].StartIndex : expected;
        }

        await Assert.That(starts![0]).IsEqualTo(expected);
    }

    /// <summary>A line starts a sheet when a listed block starts inside it.</summary>
    /// <param name="start">The line start.</param>
    /// <param name="end">The line end.</param>
    /// <param name="expected">Whether it starts a sheet.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 4, false)]
    [Arguments(4, 5, true)]
    [Arguments(0, 9, true)]
    [Arguments(5, 9, false)]
    public async Task HasPageBreakBefore_ChecksTheLine(int start, int end, bool expected)
    {
        await Assert.That(PagedDocumentPresenter.HasPageBreakBefore([BlockStart], start, end)).IsEqualTo(expected);
        await Assert.That(PagedDocumentPresenter.HasPageBreakBefore(null, start, end)).IsFalse();
    }
}
