// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Page = Microsoft.UI.Xaml.Controls.Page;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks who hears of a page change, and what the frame does when it opens a page itself.</summary>
public sealed partial class NavigationViewContentPresenterPropertyTests
{
    /// <summary>The pages that the frame opens.</summary>
    private const int OpenedPages = 2;

    /// <summary>A page, its view model and its data context each hear of a change once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowPage_TellsEachAwareObjectOnce()
    {
        var page = new AwarePage();
        var viewModel = new Listener();
        var selfModelled = new SelfModelledPage();
        var shared = new Listener();
        var sharing = new ViewElement(shared) { DataContext = shared };
        var selfBound = new AwareElement();
        selfBound.DataContext = selfBound;
        var presenter = new NavigationViewContentPresenter();

        _ = presenter.ShowPage(page);
        _ = presenter.ShowPage(new ViewPage(viewModel));
        _ = presenter.ShowPage(selfModelled);
        _ = presenter.ShowPage(sharing);
        _ = presenter.ShowPage(selfBound);
        _ = presenter.ShowPage(new Grid());

        await Assert.That($"{page.Arrivals} {page.Departures}").IsEqualTo("1 1");
        await Assert.That($"{viewModel.Arrivals} {viewModel.Departures}").IsEqualTo("1 1");
        await Assert.That($"{selfModelled.Arrivals} {selfModelled.Departures}").IsEqualTo("1 1");
        await Assert.That($"{shared.Arrivals} {shared.Departures}").IsEqualTo("1 1");
        await Assert.That($"{selfBound.Arrivals} {selfBound.Departures}").IsEqualTo("1 1");
    }

    /// <summary>A page that the frame opens by its type is announced, the page it replaces hears of it, and no journal grows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_OnTheFrameItself_AnnouncesThePage()
    {
        var presenter = new NavigationViewContentPresenter();
        List<object> announced = [];
        presenter.PageNavigated += (_, args) => announced.Add(args.Page);
        _ = presenter.Navigate(typeof(Page));
        var first = (Page)presenter.Content;
        var listener = new Listener();
        first.DataContext = listener;

        _ = presenter.Navigate(typeof(Page));

        await Assert.That(announced.Count).IsEqualTo(OpenedPages);
        await Assert.That(announced[1]).IsSameReferenceAs(presenter.Content);
        await Assert.That(listener.Departures).IsEqualTo(1);
        await Assert.That(presenter.BackStack.Count).IsEqualTo(0);
    }

    /// <summary>A page that hears of navigation is told when the frame has opened it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnFrameNavigated_TellsTheArrivingPage()
    {
        var presenter = new NavigationViewContentPresenter();
        var page = new AwarePage();
        List<object> announced = [];
        presenter.PageNavigated += (_, args) => announced.Add(args.Page);

        presenter.OnFrameNavigated(page);

        await Assert.That(page.Arrivals).IsEqualTo(1);
        await Assert.That(announced).Contains(page);
    }

    /// <summary>A duration below one millisecond leaves the new page where it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowPage_WithoutADuration_DoesNotMoveThePage()
    {
        var presenter = new NavigationViewContentPresenter { TransitionDuration = 0 };
        var page = new Grid();

        _ = presenter.ShowPage(page);

        await Assert.That(page.RenderTransform is TranslateTransform).IsFalse();
        await Assert.That(presenter.Content).IsSameReferenceAs(page);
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

    /// <summary>A page that is not an element and hears of navigation.</summary>
    private sealed class AwarePage : INavigationAware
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

    /// <summary>A page that is its own view model.</summary>
    private sealed class SelfModelledPage : INavigableView<object>, INavigationAware
    {
        /// <inheritdoc/>
        public object ViewModel => this;

        /// <summary>Gets the number of arrivals.</summary>
        internal int Arrivals { get; private set; }

        /// <summary>Gets the number of departures.</summary>
        internal int Departures { get; private set; }

        /// <inheritdoc/>
        public void OnNavigatedTo() => Arrivals++;

        /// <inheritdoc/>
        public void OnNavigatedFrom() => Departures++;
    }

    /// <summary>A page with a view model that does not hear of navigation itself.</summary>
    /// <param name="viewModel">The view model.</param>
    private sealed class ViewPage(object viewModel) : INavigableView<object>
    {
        /// <inheritdoc/>
        public object ViewModel => viewModel;
    }

    /// <summary>An element with a view model.</summary>
    /// <param name="viewModel">The view model.</param>
    private sealed partial class ViewElement(object viewModel) : UserControl, INavigableView<object>
    {
        /// <inheritdoc/>
        public object ViewModel => viewModel;
    }

    /// <summary>An element that hears of navigation.</summary>
    private sealed partial class AwareElement : UserControl, INavigationAware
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
