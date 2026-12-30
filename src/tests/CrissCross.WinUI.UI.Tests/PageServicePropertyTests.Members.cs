// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using PageService = CrissCross.Reactive.WinUI.UI.PageService;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using PageService = CrissCross.WinUI.UI.PageService;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PageService</c>.</summary>
public sealed class PageServicePropertyTests
{
    /// <summary>Both requests give the page of the provider, and a type that is no element is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPage_AsksTheProvider() =>
        await Assert.That(await UiProperty.Sample(
            static () => new OnePage(),
            Gen.Bool,
            static (provider, generic) =>
            {
                var pages = new PageService(provider);
                var made = generic ? pages.GetPage(new PageNavigationRequest<NativeGrid>()) : pages.GetPage(typeof(NativeGrid)) as object;
                try
                {
                    _ = pages.GetPage(typeof(string));
                    return false;
                }
                catch (InvalidOperationException)
                {
                    return ReferenceEquals(made, provider.Page);
                }
            })).IsTrue();

    /// <summary>A provider of one page.</summary>
    private sealed class OnePage : IServiceProvider
    {
        /// <summary>Gets the page.</summary>
        internal NativeGrid Page { get; } = new();

        /// <inheritdoc/>
        public object? GetService(Type serviceType) => serviceType == typeof(NativeGrid) ? Page : null;
    }
}
