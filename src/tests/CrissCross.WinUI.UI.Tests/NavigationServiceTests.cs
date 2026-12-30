// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <see cref="NavigationService"/> hands each request to its control.</summary>
public sealed class NavigationServiceTests
{
    /// <summary>Without a control every request is refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WithoutAControl_RequestsAreRefused()
    {
        var service = new Probe(new Pages());
        var refused = 0;
        Action[] requests =
        [
            () => service.GetNavigationControl(),
            () => service.Navigate(typeof(Page)),
            () => service.Navigate(typeof(Page), "data"),
            () => service.Navigate("page"),
            () => service.Navigate("page", "data"),
            () => service.GoBack(),
            () => service.GoForward(),
            () => service.NavigateWithHierarchy(typeof(Page)),
            () => service.NavigateWithHierarchy(typeof(Page), "data"),
            service.CheckPages,
            service.CheckControl,
        ];
        foreach (var request in requests)
        {
            try
            {
                request();
            }
            catch (ArgumentNullException)
            {
                refused++;
            }
        }

        var seen = ($"{refused} of {requests.Length}");

        await Assert.That(seen).IsEqualTo("11 of 11");
    }

    /// <summary>The control gets the page service or the service provider, whichever is set first.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Requests_ReachTheControl()
    {
        var pages = new Pages();
        var first = new Probe(pages);
        var control = new NavigationView();
        first.SetNavigationControl(control);
        first.SetPageService(pages);
        first.CheckControl();
        first.CheckPages();
        var same = ReferenceEquals(first.GetNavigationControl(), control);
        var results = string.Join(
            " ",
            first.Navigate(typeof(Page)),
            first.Navigate(typeof(Page), "data"),
            first.Navigate("page"),
            first.Navigate("page", "data"),
            first.GoBack(),
            first.GoForward(),
            first.NavigateWithHierarchy(typeof(Page)),
            first.NavigateWithHierarchy(typeof(Page), "data"));
        var second = new Probe(pages);
        second.SetPageService(pages);
        second.SetNavigationControl(new NavigationView());
        var seen = ($"{same} {results} {pages.Requests > 0}");

        await Assert.That(seen).StartsWith("True ");
    }

    /// <summary>A navigation asked for before the control loads is kept: the page shows and labels its item.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_BeforeTheControlLoads_KeepsThePageAndItsHeader()
    {
        var page = new Microsoft.UI.Xaml.Controls.Border { Name = "EarlyPage" };
        NavigationView.SetHeaderContent(page, "Early");
        var item = new NavigationViewItem("Before", typeof(Microsoft.UI.Xaml.Controls.Border));
        using var view = new NavigationView();
        _ = view.MenuItems.Add(item);
        var service = new Probe(new TestPageProvider(page));
        service.SetNavigationControl(view);
        var navigated = service.Navigate(typeof(Microsoft.UI.Xaml.Controls.Border));
        var shown = false;

        await TestWindow.Show(view, async () => shown = await TestWindow.WaitUntil(() => TestWindow.Find<Microsoft.UI.Xaml.Controls.Border>(view, page.Name) is not null));

        await Assert.That(navigated).IsTrue();
        await Assert.That(shown).IsTrue();
        await Assert.That(item.Content).IsEqualTo("Early");
        await Assert.That(ReferenceEquals(view.SelectedItem, item)).IsTrue();
    }

    /// <summary>A page service set after the service provider supplies every later page.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetPageService_AfterTheServiceProvider_SuppliesLaterPages()
    {
        var services = new Pages();
        var pages = new Pages();
        using var view = new NavigationView();
        var service = new Probe(services);
        service.SetNavigationControl(view);
        service.SetPageService(pages);

        var navigated = view.Navigate(typeof(Microsoft.UI.Xaml.Controls.Border));
        var replaced = view.ReplaceContent(typeof(Microsoft.UI.Xaml.Controls.Grid));

        await Assert.That(navigated).IsTrue();
        await Assert.That(replaced).IsTrue();
        await Assert.That(services.Requests).IsEqualTo(0);
        const int BothPages = 2;
        await Assert.That(pages.Requests).IsEqualTo(BothPages);
    }

    /// <summary>Reaches the checks that a derived service can use.</summary>
    /// <param name="services">The services.</param>
    private sealed class Probe(IServiceProvider services) : NavigationService(services)
    {
        /// <summary>Refuses when there is no control.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void CheckControl() => ThrowIfNavigationControlIsNull();

        /// <summary>Refuses when there is no page service.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void CheckPages() => ThrowIfPageServiceIsNull();
    }

    /// <summary>Services that make a new element for each page.</summary>
    private sealed class Pages : IServiceProvider, IPageService
    {
        /// <summary>Gets the number of requests.</summary>
        internal int Requests { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(typeof(T)) as T;

        /// <inheritdoc/>
        public FrameworkElement? GetPage(Type pageType)
        {
            Requests++;
            return new Microsoft.UI.Xaml.Controls.Border();
        }
    }
}
