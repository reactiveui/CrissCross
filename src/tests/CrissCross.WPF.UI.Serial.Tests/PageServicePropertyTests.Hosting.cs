// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using CsCheck;
using Microsoft.Extensions.Hosting;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>PageService</c>.</summary>
public sealed class PageServicePropertyTests
{
    /// <summary>Verifies the page service returns the registered page and refuses types that are not controls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageService_ResolvesControlsOnly()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static registered =>
                {
                    var page = new Page();
                    var service = new PageService(new Provider(registered ? page : null));
                    var expected = registered ? page : null;
                    if (!ReferenceEquals(service.GetPage(typeof(Page)), expected)
                        || !ReferenceEquals(service.GetPage(new PageNavigationRequest<Page>()), expected))
                    {
                        return false;
                    }

                    try
                    {
                        _ = service.GetPage(typeof(string));
                        return false;
                    }
                    catch (InvalidOperationException)
                    {
                        return true;
                    }
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A service provider holding one service.</summary>
    /// <param name="service">The service.</param>
    private sealed class Provider(object? service) : IServiceProvider
    {
        /// <inheritdoc/>
        public object? GetService(Type serviceType) => serviceType.IsInstanceOfType(service) ? service : null;
    }
}
