// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationService</c>.</summary>
public sealed class NavigationServicePropertyTests
{
    /// <summary>Verifies each navigation call reaches the control with the same answer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_IsForwardedToTheControl()
    {
        var scene = new NavigationScene();
        var service = new ExposedNavigationService(new PageSource());
        service.SetNavigationControl(scene.View);
        var data = new object();
        var attached = ReferenceEquals(service.GetNavigationControl(), scene.View);
        var moved = service.Navigate(typeof(Border))
            && service.Navigate(typeof(System.Windows.Controls.TextBlock), data)
            && service.Navigate("Button")
            && service.Navigate("Home", data)
            && service.GoBack()
            && service.GoForward()
            && service.NavigateWithHierarchy(typeof(Grid))
            && service.NavigateWithHierarchy(typeof(System.Windows.Controls.Canvas), data);
        var missing = !service.Navigate("Missing") && !service.Navigate("Missing", data);
        var chained = ReferenceEquals(service.SetPaneDisplayMode(NavigationViewPaneDisplayMode.Top), service);
        service.ExposedThrowIfControlIsNull();
        await Assert.That(attached).IsTrue();
        await Assert.That(moved).IsTrue();
        await Assert.That(missing).IsTrue();
        await Assert.That(chained).IsTrue();
        await Assert.That(scene.View.PaneDisplayMode).IsEqualTo(NavigationViewPaneDisplayMode.Top);
    }

    /// <summary>Verifies every call needs a control, and the page service guard needs a page service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_WithoutAControl_Throws()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var service = new ExposedNavigationService(new PageSource());
            Action[] calls =
            [
                () => _ = service.GetNavigationControl(),
                () => _ = service.Navigate(typeof(Border)),
                () => _ = service.Navigate(typeof(Border), null),
                () => _ = service.Navigate("Home"),
                () => _ = service.Navigate("Home", null),
                () => _ = service.GoBack(),
                () => _ = service.GoForward(),
                () => _ = service.NavigateWithHierarchy(typeof(Border)),
                () => _ = service.NavigateWithHierarchy(typeof(Border), null),
                service.ExposedThrowIfControlIsNull,
                service.ExposedThrowIfPageServiceIsNull,
            ];
            foreach (var call in calls)
            {
                try
                {
                    call();
                    return false;
                }
                catch (ArgumentNullException)
                {
                    // Expected.
                }
            }

            service.SetPageService(new PageSource());
            service.ExposedThrowIfPageServiceIsNull();
            return true;
        }
    }

    /// <summary>Verifies the page service supplies pages whether it is set before or after the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPageService_SuppliesThePages()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static first =>
                {
                    var scene = new NavigationScene();
                    var pages = new PageSource();
                    var service = new NavigationService(new PageSource());
                    if (first)
                    {
                        service.SetPageService(pages);
                        service.SetNavigationControl(scene.View);
                    }
                    else
                    {
                        service.SetNavigationControl(scene.View);
                        service.SetPageService(pages);
                    }

                    return service.Navigate(typeof(Border)) && pages.Requests == 1;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A navigation service that lets the tests reach its guards.</summary>
    /// <param name="provider">The service provider.</param>
    private sealed class ExposedNavigationService(IServiceProvider provider) : NavigationService(provider)
    {
        /// <summary>Checks a control was set.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ExposedThrowIfControlIsNull() => ThrowIfNavigationControlIsNull();

        /// <summary>Checks a page service was set.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ExposedThrowIfPageServiceIsNull() => ThrowIfPageServiceIsNull();
    }

    /// <summary>Creates a page of the requested type and counts the requests.</summary>
    private sealed class PageSource : IServiceProvider, IPageService
    {
        /// <summary>Gets the number of requests.</summary>
        internal int Requests { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(typeof(T)) as T;

        /// <inheritdoc/>
        public FrameworkElement GetPage(Type pageType)
        {
            Requests++;
            return NavigationScene.CreatePage(pageType);
        }
    }
}
