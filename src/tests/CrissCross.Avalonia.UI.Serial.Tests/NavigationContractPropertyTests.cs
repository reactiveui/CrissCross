// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks what pages hear about navigation, and the contracts an application implements to navigate.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationContractPropertyTests
{
    /// <summary>The number of pages.</summary>
    private const int Pages = 4;

    /// <summary>The most navigations in one run.</summary>
    private const int Steps = 10;

    /// <summary>Checks each page, its view model and its data context hear once when shown and once when left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pages_HearWhenShownAndLeft()
    {
        Gen.Select(Gen.Int[0, Pages - 1].Array[0, Steps], Gen.Bool, Drawn.Of).Sample(Hears, threads: 1);

        await Assert.That(Hears([0, 1, 0], true)).IsTrue();
    }

    /// <summary>Checks a window over a navigation view, navigated by type, request and service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedRequests_ReachTheirPages()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (usesProvider, keepsHierarchy, hasData) =>
            {
                var window = new HostWindow();
                var pages = new PageService();
                if (usesProvider)
                {
                    window.SetServiceProvider(pages);
                }
                else
                {
                    window.SetPageService(pages);
                }

                var view = window.GetNavigation();
                _ = view.MenuItems.Add(new NavigationViewItem(typeof(Border)));
                window.ShowWindow();
                var wasOpen = window.IsOpen;

                var service = new NavigationService(pages);
                service.SetNavigationControl(view);
                var data = hasData ? new object() : null;
                var request = new PageNavigationRequest<Border> { DataContext = data };
                var other = request with { DataContext = pages };
                var isNavigated = keepsHierarchy
                    ? NavigationServiceExtensions.NavigateWithHierarchy(service, request)
                    : NavigationServiceExtensions.Navigate(service, request);
                var page = pages.GetPage(request);
                var isAgain = keepsHierarchy ? service.NavigateWithHierarchy(request) : service.Navigate(request);
                var isShown = window.Shown is Border shown && (data is null || ReferenceEquals(shown.DataContext, data));
                var isRepeat = window.Navigate(typeof(Border));
                window.CloseWindow();
                return Every.One(
                    isNavigated && isShown,
                    !isRepeat && !isAgain,
                    wasOpen && !window.IsOpen,
                    page is not null && page.GetType() == request.PageType,
                    ReferenceEquals(other.DataContext, pages),
                    ReferenceEquals(request.DataContext, data),
                    UiAssembly.Assembly == typeof(NavigationService).Assembly);
            },
            iter: Steps,
            threads: 1);

        await Assert.That(static () => new NavigationService(new PageService()).Navigate<Border>(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Navigates between pages and counts what each heard.</summary>
    /// <param name="visits">The pages to visit.</param>
    /// <param name="shares">Whether a page's view model is also its data context.</param>
    /// <returns><see langword="true"/> when the counts agree with the visits.</returns>
    private static bool Hears(int[] visits, bool shares)
    {
        var owner = new Ear();
        var view = new NavigationView { DataContext = owner };
        var pages = new ListeningPage[Pages];
        var items = new NavigationViewItem[Pages];
        for (var i = 0; i < Pages; i++)
        {
            var model = new Ear();
            pages[i] = new(model) { DataContext = shares ? model : new Ear() };
            items[i] = new(typeof(ListeningPage)) { TargetPageTag = $"tag{i}" };
            _ = view.MenuItems.Add(items[i]);
        }

        var next = 0;
        view.SetPageService(new Sequence(() => pages[next]));
        var arrivals = new int[Pages];
        var departures = new int[Pages];
        var current = -1;
        foreach (var visit in visits)
        {
            next = visit;
            var isMove = visit != current;
            if (view.Navigate($"tag{visit}") != isMove)
            {
                return false;
            }

            if (isMove && current >= 0)
            {
                departures[current]++;
            }

            arrivals[visit] += isMove ? 1 : 0;
            current = visit;
        }

        return HeardBy(pages, arrivals, departures) && CountsWhenTold(owner);
    }

    /// <summary>Checks the owner heard nothing from navigation, and does count when told.</summary>
    /// <param name="owner">The listener which owns the navigation view's data context.</param>
    /// <returns><see langword="true"/> when both hold.</returns>
    private static bool CountsWhenTold(Ear owner)
    {
        INavigationAware listener = owner;
        var isUntouched = owner.Heard == Drawn.Of(0, 0);
        return Every.One(
            isUntouched,
            Every.Ran(listener.OnNavigatedTo) && owner.Heard == Drawn.Of(1, 0),
            Every.Ran(listener.OnNavigatedFrom) && owner.Heard == Drawn.Of(1, 1));
    }

    /// <summary>Compares what each page heard with the visits.</summary>
    /// <param name="pages">The pages.</param>
    /// <param name="arrivals">How often each was arrived at.</param>
    /// <param name="departures">How often each was left.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    private static bool HeardBy(ListeningPage[] pages, int[] arrivals, int[] departures)
    {
        for (var i = 0; i < pages.Length; i++)
        {
            var expected = Drawn.Of(arrivals[i], departures[i]);
            var data = (Ear)pages[i].DataContext!;
            if (pages[i].Heard != expected || pages[i].ViewModel.Heard != expected || data.Heard != expected)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Counts what it hears.</summary>
    [System.Diagnostics.DebuggerDisplay("Ear: {Heard}")]
    private sealed class Ear : INavigationAware
    {
        /// <summary>Gets the times shown and left.</summary>
        internal Drawn<int, int> Heard { get; private set; }

        /// <inheritdoc/>
        public void OnNavigatedTo() => Heard = new(Heard.First + 1, Heard.Second);

        /// <inheritdoc/>
        public void OnNavigatedFrom() => Heard = new(Heard.First, Heard.Second + 1);
    }

    /// <summary>A page which listens and has a view model.</summary>
    /// <param name="viewModel">The view model.</param>
    [System.Diagnostics.DebuggerDisplay("ListeningPage: {Heard}")]
    private sealed class ListeningPage(Ear viewModel) : UserControl, INavigationAware, INavigableView<Ear>, INavigableView<object>
    {
        /// <inheritdoc/>
        public Ear ViewModel { get; } = viewModel;

        /// <inheritdoc/>
        object INavigableView<object>.ViewModel => ViewModel;

        /// <summary>Gets the times shown and left.</summary>
        internal Drawn<int, int> Heard { get; private set; }

        /// <inheritdoc/>
        public void OnNavigatedTo() => Heard = new(Heard.First + 1, Heard.Second);

        /// <inheritdoc/>
        public void OnNavigatedFrom() => Heard = new(Heard.First, Heard.Second + 1);
    }

    /// <summary>A page service which gives whichever page is next.</summary>
    /// <param name="next">Gives the next page.</param>
    [System.Diagnostics.DebuggerDisplay("Sequence")]
    private sealed class Sequence(Func<Control> next) : IPageService
    {
        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => next() as T;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Control? GetPage(Type pageType) => next();
    }

    /// <summary>Makes border pages, one of each.</summary>
    [System.Diagnostics.DebuggerDisplay("PageService")]
    private sealed class PageService : IPageService, IServiceProvider
    {
        /// <summary>The one page.</summary>
        private readonly Border _page = new();

        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(request.PageType) as T;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Control? GetPage(Type pageType) => pageType == typeof(Border) ? _page : null;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);
    }

    /// <summary>An application window over a navigation view.</summary>
    [System.Diagnostics.DebuggerDisplay("HostWindow: {IsOpen}")]
    private sealed class HostWindow : INavigationWindow
    {
        /// <summary>The navigation view.</summary>
        private readonly NavigationView _view = new();

        /// <summary>Gets a value indicating whether the window is open.</summary>
        internal bool IsOpen { get; private set; }

        /// <summary>Gets the page shown.</summary>
        internal object? Shown => _view.Content;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public INavigationView GetNavigation() => _view;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool Navigate(Type pageType) => _view.Navigate(pageType);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void SetServiceProvider(IServiceProvider serviceProvider) => _view.SetServiceProvider(serviceProvider);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void SetPageService(IPageService pageService) => _view.SetPageService(pageService);

        /// <inheritdoc/>
        public void ShowWindow() => IsOpen = true;

        /// <inheritdoc/>
        public void CloseWindow() => IsOpen = false;
    }
}
