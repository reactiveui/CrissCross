// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
using Control = Avalonia.Controls.Control;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationServiceExtensions</c>.</summary>
public sealed class NavigationServiceExtensionsPropertyTests
{
    /// <summary>Checks a typed request reaches its page once, with or without the hierarchy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigateAndNavigateWithHierarchy_ReachThePageOnce() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static keepsHierarchy =>
            {
                OnePage pages = new();
                NavigationService service = new(pages);
                NavigationView view = new();
                _ = view.MenuItems.Add(new NavigationViewItem(typeof(Border)));
                view.SetPageService(pages);
                service.SetNavigationControl(view);
                using ControlHost host = new(view);
                PageNavigationRequest<Border> request = new();
                var first = keepsHierarchy
                    ? NavigationServiceExtensions.NavigateWithHierarchy(service, request)
                    : NavigationServiceExtensions.Navigate(service, request);
                var again = keepsHierarchy
                    ? NavigationServiceExtensions.NavigateWithHierarchy(service, request)
                    : NavigationServiceExtensions.Navigate(service, request);
                return first && !again;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Makes one border page.</summary>
    [System.Diagnostics.DebuggerDisplay("OnePage")]
    private sealed class OnePage : IPageService, IServiceProvider
    {
        /// <summary>The page.</summary>
        private readonly Border _page = new();

        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(request.PageType) as T;

        /// <inheritdoc/>
        public Control? GetPage(Type pageType) => pageType == typeof(Border) ? _page : null;

        /// <inheritdoc/>
        public object? GetService(Type serviceType) => serviceType == typeof(Border) ? _page : null;
    }
}
