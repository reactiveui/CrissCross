// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using SystemText = System.Windows.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how a navigation view makes a page.</summary>
public sealed partial class NavigationViewActivatorPropertyTests
{
    /// <summary>Verifies a type that is not an element is refused, and a designer gets a placeholder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateInstance_RefusesOtherTypesAndStandsInForADesigner()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            try
            {
                _ = NavigationViewActivator.CreateInstance(typeof(string), null, false, null);
                return false;
            }
            catch (InvalidCastException)
            {
                return NavigationViewActivator.CreateInstance(typeof(UnknownPage), null, true, null) is System.Windows.Controls.Page { Content: not null };
            }
        }
    }

    /// <summary>Verifies a registered page gets the context, both from the factory and as its data context.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateInstance_MakesARegisteredPage()
    {
        PageRegistrations.Register(static context => new ContextPage(context));
        var context = new Version(1, 0);
        var page = NavigationViewActivator.CreateInstance(typeof(ContextPage), context, false, null);
        var removed = PageRegistrations.Unregister(typeof(ContextPage));
        await Assert.That(page is ContextPage made
            && ReferenceEquals(made.Taken, context)
            && ReferenceEquals(made.DataContext, context)
            && removed).IsTrue();
    }

    /// <summary>Verifies a page that is not registered comes from the services, and otherwise is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateInstance_AsksTheServices()
    {
        var service = new UnknownPage();
        var made = NavigationViewActivator.CreateInstance(typeof(UnknownPage), null, false, new SingleService(service));
        await Assert.That(ReferenceEquals(made, service)
            && Refuses(typeof(UnknownPage), null)
            && Refuses(typeof(UnknownPage), new SingleService(new SystemText()))).IsTrue();
    }

    /// <summary>Determines whether the page cannot be made.</summary>
    /// <param name="page">The page type.</param>
    /// <param name="services">The services.</param>
    /// <returns>True when creating the page is refused.</returns>
    private static bool Refuses(Type page, IServiceProvider? services)
    {
        try
        {
            _ = NavigationViewActivator.CreateInstance(page, null, false, services);
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    /// <summary>A page nothing registers.</summary>
    private sealed class UnknownPage : FrameworkElement;

    /// <summary>A page made from the context of the navigation.</summary>
    /// <param name="taken">The context.</param>
    [DebuggerDisplay("ContextPage: {Taken}")]
    private sealed class ContextPage(object? taken) : FrameworkElement
    {
        /// <summary>Gets the context given.</summary>
        internal object? Taken { get; } = taken;
    }

    /// <summary>Services that know one object.</summary>
    /// <param name="service">The object.</param>
    private sealed class SingleService(object service) : IServiceProvider
    {
        /// <inheritdoc/>
        public object? GetService(Type serviceType) => serviceType.IsInstanceOfType(service) ? service : null;
    }
}
