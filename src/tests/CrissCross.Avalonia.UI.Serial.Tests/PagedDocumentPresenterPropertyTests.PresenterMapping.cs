// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.PresenterMappingPropertyFixtures;
using Point = Avalonia.Point;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PagedDocumentPresenter</c>.</summary>
public sealed partial class PagedDocumentPresenterPropertyTests
{
    /// <summary>Checks each line on its own sheet is found again from its caret, and the sheets are stacked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Paged_MapsEveryPositionBothWays()
    {
        Gen.Select(Text, Gen.Int[0, Lines * Lines], Drawn.Of).Sample(Paginates, iter: PresenterMappingPropertyFixtures.Samples, threads: 1);

        await Assert.That(new PagedDocumentPresenter().PageCount).IsEqualTo(0);
    }

    /// <summary>Checks a link on a sheet reports its address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Paged_ReportsFollowedLinks()
    {
        Gen.String[Gen.Char['a', 'z'], 1, 6].Sample(
            static word =>
            {
                var document = new FlowDocument();
                document.SetText($"<a href=\"https://example.com/{word}\">{word}</a>");
                var presenter = new PagedDocumentPresenter { Document = document };
                List<string> followed = [];
                presenter.HyperlinkActivated += (_, e) => followed.Add(e.NavigationUri);
                using ControlHost host = new(presenter);
                var caret = presenter.GetDocumentCaretRect(0);
                Click(host, presenter, new(caret.X + Inside, caret.Center.Y));
                return followed is [var address] && address == $"https://example.com/{word}" && presenter.PageCount == 1;
            },
            iter: PresenterMappingPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new PagedDocumentPresenter().HasOverflow).IsFalse();
    }
}
