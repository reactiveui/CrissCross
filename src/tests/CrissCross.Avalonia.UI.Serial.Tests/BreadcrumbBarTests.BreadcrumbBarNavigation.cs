// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using CsCheck;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using CrissCross.Reactive.Avalonia.UI.Controls;
using ReactiveUI.Binding.Reactive;
#else
using CrissCross.Avalonia;
using CrissCross.Avalonia.UI.Controls;
using ReactiveUI;
using ReactiveUI.Binding;
#endif
using static CrissCross.Avalonia.UI.Tests.BreadcrumbBarNavigationFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarTests
{
    /// <summary>Checks breadcrumbs follow the host: each view adds one, and going back or to an earlier view removes the later ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    [Test]
    public async Task Breadcrumbs_FollowTheHost()
    {
        const string BreadcrumbHost = "breadcrumb-host";
        const string Title = "Details";
        TestNavigationWindow window = new() { HostName = BreadcrumbHost };
        window.InitializeForTest();
        window.NavigationFrame!.Name = BreadcrumbHost;
        window.NavigationFrame!.HostName = BreadcrumbHost;
        var bar = new BreadcrumbBar();
        try
        {
            RegisterViews();
            window.NavigationFrame!.ViewLocator = MappedViews();
            window.SetMainNavigationHost(window.NavigationFrame!);
            await Assert.That(() => bar.NavigateTo(typeof(PageViewModel))).Throws<InvalidOperationException>();
            bar.SetupNavigation(BreadcrumbHost);

            bar.NavigateTo(typeof(PageViewModel));
            bar.NavigateTo(typeof(DetailsViewModel), null, null, Title);
            await Assert.That(GetTitles(bar)).IsEqualTo($"{nameof(PageViewModel)}/{Title}");
            await Assert.That(window.NavigationFrame!.NavigationStack.Count).IsEqualTo(TwoViews);
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<DetailsView>();

            await Assert.That(bar.NavigateBack()).IsTypeOf<PageViewModel>();
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<PageView>();
            await Assert.That(GetTitles(bar)).IsEqualTo(nameof(PageViewModel));

            bar.NavigateTo(typeof(DetailsViewModel), null, Parameter);
            bar.NavigateTo(typeof(PageViewModel), null);
            await Assert.That(GetTitles(bar)).IsEqualTo(nameof(PageViewModel));

            bar.NavigateTo(new NavigationKeyRequest<DetailsViewModel>(), Title);
            await Assert.That(GetTitles(bar)).IsEqualTo($"{nameof(PageViewModel)}/{Title}");
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<DetailsView>();
            bar.RaiseEvent(new BreadcrumbBarItemClickedEventArgs(BreadcrumbBar.ItemClickedEvent, bar, Title, 0));
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<DetailsView>();
            bar.RaiseEvent(new BreadcrumbBarItemClickedEventArgs(BreadcrumbBar.ItemClickedEvent, bar, bar.Items[0]!, 0));
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<PageView>();
            await Assert.That(GetTitles(bar)).IsEqualTo(nameof(PageViewModel));
            var request = new NavigationKeyRequest<PageViewModel> { Options = new() { HostName = "ignored" } };
            bar.NavigateTo(request);
            await Assert.That(GetTitles(bar)).IsEqualTo(nameof(PageViewModel));
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<PageView>();
            await Assert.That(request.Options.HostName).IsEqualTo("ignored");
            await Assert.That(() => bar.NavigateTo((NavigationKeyRequest<PageViewModel>)null!)).Throws<ArgumentNullException>();
            await Assert.That(static () => new BreadcrumbBar().NavigateTo(new NavigationKeyRequest<PageViewModel>())).Throws<InvalidOperationException>();

            // An item that is not a crumb never matches a view model type.
            bar.Items.Insert(0, Parameter);
            bar.NavigateTo(new NavigationKeyRequest<PageViewModel>());
            await Assert.That(bar.Items.Count).IsEqualTo(TwoViews);
        }
        finally
        {
            window.CloseForTest();
        }
    }

    /// <summary>Checks the trail grows, is cut back to a page already on it, and follows the host back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    [Test]
    public async Task Trail_FollowsAModelOfItsTitles()
    {
        const string host = "breadcrumb-model-host";
        var window = new TestNavigationWindow { HostName = host };
        window.InitializeForTest();
        window.NavigationFrame!.Name = host;
        window.NavigationFrame!.HostName = host;
        try
        {
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
            AppLocator.CurrentMutable.RegisterConstant(new PageViewModel());
            AppLocator.CurrentMutable.RegisterConstant(new DetailsViewModel());
            AppLocator.CurrentMutable.Register<IViewFor<PageViewModel>>(static () => new PageView());
            AppLocator.CurrentMutable.Register<IViewFor<DetailsViewModel>>(static () => new DetailsView());
            window.NavigationFrame!.ViewLocator = MappedViews();
            window.SetMainNavigationHost(window.NavigationFrame!);

            Gen.Select(Gen.Int[0, (int)Move.TypedTitle], Gen.Bool, Drawn.Of).Array[0, 8].Sample(static steps => Follows(host, steps), iter: 60, threads: 1);
            await Assert.That(Follows(host, [])).IsTrue();
        }
        finally
        {
            window.CloseForTest();
        }
    }

    /// <summary>Registers the view models and views of the test.</summary>
    private static void RegisterViews()
    {
        AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        AppLocator.CurrentMutable.RegisterConstant(new PageViewModel());
        AppLocator.CurrentMutable.RegisterConstant(new DetailsViewModel());
        AppLocator.CurrentMutable.Register<IViewFor<PageViewModel>>(static () => new PageView());
        AppLocator.CurrentMutable.Register<IViewFor<DetailsViewModel>>(static () => new DetailsView());
    }
}
