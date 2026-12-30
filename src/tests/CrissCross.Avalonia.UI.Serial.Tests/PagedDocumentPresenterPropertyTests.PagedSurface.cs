// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.PagedSurfacePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PagedDocumentPresenter</c>.</summary>
public sealed partial class PagedDocumentPresenterPropertyTests
{
    /// <summary>Checks a caret's place leads back to its offset on every sheet.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CaretPlace_LeadsBackToItsOffset()
    {
        Gen.Select(Gen.Int[1, Paragraphs], Gen.Bool, Drawn.Of).Sample(PlacesRoundTrip, iter: PagedSurfacePropertyFixtures.Samples, threads: 1);

        await Assert.That(new PagedDocumentPresenter().PageCount).IsEqualTo(0);
    }

    /// <summary>Checks sheets and lines run through the document in order, and the ends stop the caret.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SheetsAndLines_RunThroughTheDocument()
    {
        Gen.Select(Gen.Int[1, Paragraphs], Gen.Bool, Drawn.Of).Sample(RunsThrough, iter: PagedSurfacePropertyFixtures.Samples, threads: 1);

        var empty = new PagedDocumentPresenter();
        await Assert.That(empty.GetDocumentPosition(new(Far, Far))).IsEqualTo(0);
        await Assert.That(empty.GetDocumentCaretRect(1)).IsEqualTo(default(Rect));
        await Assert.That(empty.GetVerticalDocumentPosition(1, false)).IsEqualTo(0);
    }

    /// <summary>Checks a document over a limit of the presenter shows no sheet.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Document_OverALimitShowsNoSheet()
    {
        const int most = 6;

        Gen.Select(Gen.Int[1, most], Gen.Int[1, most], Drawn.Of).Sample(
            static (cells, limit) =>
            {
                var document = new FlowDocument();
                document.SetText($"<table><tr>{string.Concat(Enumerable.Repeat("<td>x</td>", cells))}</tr></table>");
                var presenter = new PagedDocumentPresenter { ResourceLimits = ControlResourceLimits.Default with { MaximumTableCells = limit }, Document = document };
                presenter.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
                return (presenter.PageCount == 0) == (cells > limit);
            },
            iter: PagedSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(ControlResourceLimits.Default.MaximumTableCells).IsGreaterThan(most);
    }

    /// <summary>Checks a sheet repeats its header and footer as accessible stories.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HeaderAndFooter_AreStoriesOfEverySheet()
    {
        Gen.Select(Gen.Int[1, Paragraphs], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (count, header, footer) =>
            {
                var top = header ? "<template data-page-region=\"header\">top <span data-page-field=\"PAGE\">0</span></template>" : string.Empty;
                var bottom = footer ? "<template data-page-region=\"footer\">bottom</template>" : string.Empty;
                var presenter = Show($"<section data-section-id=\"a\">{Body(count)}</section>{top}{bottom}");
                return presenter.CreateAutomationStories(new()).Count == presenter.PageCount * ((header ? 1 : 0) + (footer ? 1 : 0));
            },
            iter: PagedSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new PagedDocumentPresenter().CreateAutomationStories(new())).IsEmpty();
    }

    /// <summary>Checks the caret and the composition underline are drawn in the caret brush, else the text brush, else black.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Caret_IsDrawnInTheChosenBrush()
    {
        // Eight choices are few enough to draw every one, so each brush fallback is reached on every run.
        bool[] choices = [false, true];
        foreach (var hasCaret in choices)
        {
            foreach (var hasText in choices)
            {
                await Assert.That(DrawsCaret(hasCaret, hasText, false)).IsTrue();
                await Assert.That(DrawsCaret(hasCaret, hasText, true)).IsTrue();
            }
        }

        await Assert.That(new PagedDocumentPresenter().CaretBrush).IsNull();
    }

    /// <summary>Checks composition before there is a document previews the composed text, and cancelling restores none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Composition_WorksWithoutADocument()
    {
        Gen.Char['a', 'z'].Array[1, Paragraphs].Sample(
            static letters =>
            {
                var text = new string(letters);
                var presenter = new PagedDocumentPresenter();
                presenter.SetPreedit(null, null, 0);
                presenter.SetPreedit(text, null, 0);
                var previewed = presenter.Document?.PlainText == text;
                presenter.SetPreedit(null, null, 0);

                // Without a document there is nothing to put back, so the preview stays until one is set.
                var restored = presenter.Document;
                presenter.Document = null;
                return previewed && restored is not null;
            },
            iter: PagedSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new PagedDocumentPresenter().Document).IsNull();
    }
}
