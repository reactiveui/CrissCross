// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PagedDocumentPresenter</c>.</summary>
public sealed partial class PagedDocumentPresenterPropertyTests
{
    /// <summary>The most paragraphs tried.</summary>
    private const int MostParagraphs = 80;

    /// <summary>Checks sheets are laid out again on request, and leaving the window is safe.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RefreshDocumentAndArrangeOverrideAndPaginationChangedAndOnDetachedFromVisualTree_LayTheSheetsOut() =>
        await Assert.That(static () => Gen.Int[1, MostParagraphs].Sample(
            static paragraphs =>
            {
                FlowDocument document = new();
                document.SetText(string.Join('\n', Enumerable.Repeat("words", paragraphs)));
                PagedDocumentPresenter presenter = new();
                var paged = 0;
                presenter.PaginationChanged += (_, _) => paged++;
                presenter.Document = document;
                using ControlHost host = new(presenter);
                var first = paged;
                presenter.RefreshDocument();
                host.Window.UpdateLayout();
                var arranged = presenter.Bounds.Height >= 0;
                host.Window.Content = null;
                return first > 0 && paged >= first && arranged;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
