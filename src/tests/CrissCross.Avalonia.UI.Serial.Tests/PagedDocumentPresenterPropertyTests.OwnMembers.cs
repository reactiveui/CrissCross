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
    /// <summary>Checks a shown document has at least one page, and its text has places on a page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CapturePageBoundsAndGetDocumentRangeRectangles_DescribeThePages() =>
        await Assert.That(static () => Gen.Int[1, Registration.Least].Sample(
            static length =>
            {
                FlowDocument document = new();
                document.SetText($"<p>{new string('a', length)}</p>");
                PagedDocumentPresenter presenter = new() { Document = document };
                using ControlHost host = new(presenter);
                host.Window.UpdateLayout();
                return presenter.CapturePageBounds().Count > 0 && presenter.GetDocumentRangeRectangles(0, length).Count > 0;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
