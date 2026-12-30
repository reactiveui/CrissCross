// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="NavigationService"/> against calling its navigation view directly.</summary>
public sealed class NavigationServicePropertyTests
{
    /// <summary>The number of kinds of request.</summary>
    private const int Requests = 10;

    /// <summary>The longest list of requests.</summary>
    private const int LongestRun = 20;

    /// <summary>The number of menu items.</summary>
    private const int Pages = 3;

    /// <summary>A tag that no item has.</summary>
    private const string Unknown = "missing";

    /// <summary>Every request through the service answers and selects as the same request made on the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_AnswerAsTheViewDoes() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Requests - 1], Gen.Int[0, Pages], Drawn.Of).Array[0, LongestRun].Sample(
                static requests =>
                {
                    using var through = new NavigationView();
                    using var direct = new NavigationView();
                    var first = Fill(through);
                    var second = Fill(direct);
                    var service = new NavigationService(new PageSource());
                    service.SetNavigationControl(through);
                    direct.SetServiceProvider(new PageSource());
                    var agrees = ReferenceEquals(service.GetNavigationControl(), through);
                    foreach (var (request, page) in requests)
                    {
                        agrees = agrees && ViaService(service, request, page) == OnView(direct, request, page)
                            && first.IndexOf(through.SelectedItem as NavigationViewItem) == second.IndexOf(direct.SelectedItem as NavigationViewItem);
                    }

                    return agrees;
                },
                iter: 20,
                threads: 1)).ThrowsNothing();

    /// <summary>A request before there is a view is refused, and a page source is demanded until one is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_WithoutAView_AreRefused() =>
        await Assert.That(static () => Gen.Select(
                Gen.Int[0, Requests - 1],
                Gen.Int[0, Pages],
                static (firstNumber, secondNumber) => new RequestAndPage(firstNumber, secondNumber)).Sample(
                static request =>
                {
                    var service = new Probe(new PageSource());
                    var refused = Refuses(() => _ = ViaService(service, request.Request, request.Page))
                        && Refuses(() => _ = service.GetNavigationControl())
                        && Refuses(service.RequireControl)
                        && Refuses(service.RequirePages);
                    service.SetPageService(new PageSource());
                    service.RequirePages();
                    using var view = new NavigationView();
                    service.SetNavigationControl(view);
                    service.RequireControl();
                    return refused;
                },
                iter: 20,
                threads: 1)).ThrowsNothing();

    /// <summary>Puts the menu items in a view.</summary>
    /// <param name="view">The view.</param>
    /// <returns>The items.</returns>
    private static List<NavigationViewItem?> Fill(NavigationView view)
    {
        List<NavigationViewItem?> items =
        [
            new("Home", typeof(Microsoft.UI.Xaml.Controls.Border)) { TargetPageTag = "0" },
            new("Text", typeof(Microsoft.UI.Xaml.Controls.TextBlock)) { TargetPageTag = "1" },
            new("Box", typeof(Microsoft.UI.Xaml.Controls.CheckBox)) { TargetPageTag = "2" },
        ];
        foreach (var item in items)
        {
            _ = view.MenuItems.Add(item);
        }

        return items;
    }

    /// <summary>Gets the page type that a number names; the last number names a page without an item.</summary>
    /// <param name="page">The number.</param>
    /// <returns>The type.</returns>
    private static Type TypeOf(int page) => page switch
    {
        0 => typeof(Microsoft.UI.Xaml.Controls.Border),
        1 => typeof(Microsoft.UI.Xaml.Controls.TextBlock),
        Pages - 1 => typeof(Microsoft.UI.Xaml.Controls.CheckBox),
        _ => typeof(Microsoft.UI.Xaml.Controls.Grid),
    };

    /// <summary>Makes a request through the service.</summary>
    /// <param name="service">The service.</param>
    /// <param name="request">The kind of request.</param>
    /// <param name="page">The page.</param>
    /// <returns>The answer.</returns>
    private static bool ViaService(NavigationService service, int request, int page)
    {
        var tag = page.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Func<bool>[] requests =
        [
            () => service.Navigate(TypeOf(page)),
            () => service.Navigate(TypeOf(page), page),
            () => service.Navigate(tag),
            () => service.Navigate(tag, page),
            service.GoBack,
            service.GoForward,
            () => service.NavigateWithHierarchy(TypeOf(page)),
            () => service.NavigateWithHierarchy(TypeOf(page), page),
            () => service.Navigate(Unknown),
            () => service.Navigate(Unknown, page),
        ];
        return requests[request]();
    }

    /// <summary>Makes the same request on the view.</summary>
    /// <param name="view">The view.</param>
    /// <param name="request">The kind of request.</param>
    /// <param name="page">The page.</param>
    /// <returns>The answer.</returns>
    private static bool OnView(NavigationView view, int request, int page)
    {
        var tag = page.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Func<bool>[] requests =
        [
            () => view.Navigate(TypeOf(page)),
            () => view.Navigate(TypeOf(page), page),
            () => view.Navigate(tag),
            () => view.Navigate(tag, page),
            view.GoBack,
            view.GoForward,
            () => view.NavigateWithHierarchy(TypeOf(page)),
            () => view.NavigateWithHierarchy(TypeOf(page), page),
            () => view.Navigate(Unknown),
            () => view.Navigate(Unknown, page),
        ];
        return requests[request]();
    }

    /// <summary>Tells whether a call is refused for want of something.</summary>
    /// <param name="call">The call.</param>
    /// <returns>True when it is refused.</returns>
    private static bool Refuses(Action call)
    {
        try
        {
            call();
            return false;
        }
        catch (ArgumentNullException)
        {
            return true;
        }
    }

    /// <summary>Reaches the guards of the service.</summary>
    /// <param name="services">The services.</param>
    private sealed class Probe(IServiceProvider services) : NavigationService(services)
    {
        /// <summary>Demands a navigation view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RequireControl() => ThrowIfNavigationControlIsNull();

        /// <summary>Demands a page source.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RequirePages() => ThrowIfPageServiceIsNull();
    }

    /// <summary>Makes the pages that the requests name.</summary>
    private sealed class PageSource : IServiceProvider, IPageService
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => null;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public FrameworkElement? GetPage(Type pageType) =>
            pageType.Name switch
            {
                nameof(Microsoft.UI.Xaml.Controls.Border) => new Microsoft.UI.Xaml.Controls.Border(),
                nameof(Microsoft.UI.Xaml.Controls.TextBlock) => new Microsoft.UI.Xaml.Controls.TextBlock(),
                nameof(Microsoft.UI.Xaml.Controls.CheckBox) => new Microsoft.UI.Xaml.Controls.CheckBox(),
                nameof(Microsoft.UI.Xaml.Controls.Grid) => new Microsoft.UI.Xaml.Controls.Grid(),
                _ => null,
            };
    }
}
