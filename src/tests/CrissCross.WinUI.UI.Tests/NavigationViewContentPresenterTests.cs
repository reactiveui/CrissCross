// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Page = Microsoft.UI.Xaml.Controls.Page;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the notices and the scrolling of <see cref="NavigationViewContentPresenter"/>.</summary>
public sealed class NavigationViewContentPresenterTests
{
    /// <summary>A data context hears of each page change once.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowPage_TellsTheDataContextOnce()
    {
        var context = new Listener();
        var presenter = new NavigationViewContentPresenter();

        _ = presenter.ShowPage(new Grid { DataContext = context });
        var arrived = context.Arrivals;
        _ = presenter.ShowPage(new Grid());

        await Assert.That(arrived).IsEqualTo(1);
        await Assert.That(context.Departures).IsEqualTo(1);
    }

    /// <summary>Moving a page to another template tells nobody.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReleaseAndRestore_AreSilent()
    {
        var context = new Listener();
        var page = new Grid { DataContext = context };
        var presenter = new NavigationViewContentPresenter();
        _ = presenter.ShowPage(page);
        var notices = 0;
        presenter.PageNavigating += (_, _) => notices++;
        presenter.PageNavigated += (_, _) => notices++;
        var next = new NavigationViewContentPresenter();

        next.Restore(presenter.Release()!);

        await Assert.That(next.Content).IsSameReferenceAs(page);
        await Assert.That(notices).IsEqualTo(0);
        await Assert.That(context.Arrivals).IsEqualTo(1);
        await Assert.That(context.Departures).IsEqualTo(0);
    }

    /// <summary>A page scrolls, another element does not, and a scroll mode that was set wins.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowPage_ReadsTheScrollMode()
    {
        var presenter = new NavigationViewContentPresenter();
        var scrolling = new Grid();
        ScrollViewer.SetVerticalScrollMode(scrolling, ScrollMode.Auto);
        var still = new Page();
        ScrollViewer.SetVerticalScrollMode(still, ScrollMode.Disabled);

        _ = presenter.ShowPage(new Page());
        var page = presenter.IsDynamicScrollViewerEnabled;
        _ = presenter.ShowPage(new Grid());
        var element = presenter.IsDynamicScrollViewerEnabled;
        _ = presenter.ShowPage(scrolling);
        var asked = presenter.IsDynamicScrollViewerEnabled;
        _ = presenter.ShowPage(still);
        var refused = presenter.IsDynamicScrollViewerEnabled;

        await Assert.That(page).IsTrue();
        await Assert.That(element).IsFalse();
        await Assert.That(asked).IsTrue();
        await Assert.That(refused).IsFalse();
    }

    /// <summary>Counts the navigation notices.</summary>
    private sealed class Listener : INavigationAware
    {
        /// <summary>Gets the number of arrivals.</summary>
        internal int Arrivals { get; private set; }

        /// <summary>Gets the number of departures.</summary>
        internal int Departures { get; private set; }

        /// <inheritdoc/>
        public void OnNavigatedTo() => Arrivals++;

        /// <inheritdoc/>
        public void OnNavigatedFrom() => Departures++;
    }
}
