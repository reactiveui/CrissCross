// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="NavigationViewActivator"/> makes pages.</summary>
public sealed partial class NavigationViewActivatorTests
{
    /// <summary>A registered page comes from its registration and takes the data context.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ARegisteredPage_TakesTheDataContext()
    {
        var check = static () =>
        {
            PageRegistrations.Register(static data => new Registered { Tag = data });
            try
            {
                var page = NavigationViewActivator.CreateInstance(typeof(Registered), "data", null)!;
                var bare = NavigationViewActivator.CreateInstance(typeof(Registered), null, null)!;
                return $"{page.Tag} {page.DataContext} {bare.DataContext is null}";
            }
            finally
            {
                _ = PageRegistrations.Unregister(typeof(Registered));
            }
        };
        var seen = check();

        await Assert.That(seen).IsEqualTo("data data True");
    }

    /// <summary>A page without a registration comes from the services.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AnUnregisteredPage_ComesFromTheServices()
    {
        var seen = NavigationViewActivator.CreateInstance(typeof(Served), "data", new Services())!.DataContext;

        await Assert.That(seen).IsEqualTo("data");
    }

    /// <summary>A page that is in neither place is refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AnUnknownPage_IsRefused() =>
        await Assert.That(static () => NavigationViewActivator.CreateInstance(typeof(string), null, null))
            .Throws<InvalidOperationException>();

    /// <summary>A registration that does not make an element gives no page.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ARegistrationThatIsNotAnElement_GivesNoPage()
    {
        PageRegistrations.Register(static _ => new Services());
        try
        {
            await Assert.That(NavigationViewActivator.CreateInstance(typeof(Services), "data", null)).IsNull();
        }
        finally
        {
            _ = PageRegistrations.Unregister(typeof(Services));
        }
    }

    /// <summary>A registered page.</summary>
    private sealed class Registered : UserControl;

    /// <summary>A page that the services hold.</summary>
    private sealed class Served : UserControl;

    /// <summary>Services that give the served page.</summary>
    private sealed class Services : IServiceProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => serviceType == typeof(Served) ? new Served() : null;
    }
}
