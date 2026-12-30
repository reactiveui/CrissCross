// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>Checks places in a shown document map to the layout and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task GetLayoutOffsetAndGetDocumentPositionAndGetDocumentRangeRectangles_AgreeWithTheText() =>
        await Assert.That(static () => Gen.Int[1, Registration.Least].Sample(
            static length =>
            {
                FlowDocument document = new();
                document.SetText($"<p>{new string('a', length)}</p>");
                FormattedTextPresenter presenter = new() { Document = document };
                using ControlHost host = new(presenter);
                host.Window.UpdateLayout();
                var rectangles = presenter.GetDocumentRangeRectangles(0, length);
                return presenter.GetLayoutOffset(length) >= presenter.GetLayoutOffset(0)
                    && presenter.GetDocumentPosition(rectangles[0].TopLeft) >= 0
                    && presenter.GetDocumentPosition(rectangles[0].TopLeft) <= document.Length;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
