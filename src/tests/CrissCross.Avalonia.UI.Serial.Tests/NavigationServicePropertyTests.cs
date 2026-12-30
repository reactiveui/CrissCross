// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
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

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>NavigationService</c>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class NavigationServicePropertyTests
{
    /// <summary>Checks a navigation request reaches the service with its page and data, and missing parts are reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_ReportsMissingParts()
    {
        var service = new ExposedNavigationService();
        await Assert.That(service.CheckPageService).Throws<ArgumentNullException>();
        service.SetPageService(new EmptyPageService());
        service.CheckPageService();

        Gen.String.Sample(
            static data =>
            {
                var request = new PageNavigationRequest<global::Avalonia.Controls.Button> { DataContext = data };
                return request.PageType == typeof(global::Avalonia.Controls.Button) && ReferenceEquals(request.DataContext, data);
            },
            threads: 1);
        var navigation = new PageNavigationRequest<global::Avalonia.Controls.Button>();
        await Assert.That(() => service.Navigate(navigation)).Throws<ArgumentNullException>();
        await Assert.That(() => service.NavigateWithHierarchy(navigation)).Throws<ArgumentNullException>();
        await Assert.That(() => service.Navigate<global::Avalonia.Controls.Button>(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => service.NavigateWithHierarchy<global::Avalonia.Controls.Button>(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>A page service with no pages.</summary>
    private sealed class EmptyPageService : IPageService
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => null;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public global::Avalonia.Controls.Control? GetPage(Type pageType) => null;
    }

    /// <summary>A navigation service whose checks can be called from a test.</summary>
    private sealed class ExposedNavigationService() : NavigationService(new NoServices())
    {
        /// <summary>Checks a page service has been set.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void CheckPageService() => ThrowIfPageServiceIsNull();
    }

    /// <summary>A provider with no services.</summary>
    private sealed class NoServices : IServiceProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => null;
    }
}
