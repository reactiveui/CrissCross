// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Verifies the attached HeaderContent value is kept on the element it is set on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderContent_IsKeptOnTheElement() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new System.Windows.Controls.Button(),
            NavigationView.HeaderContentProperty,
            UiValues.Block,
            NavigationView.SetHeaderContent,
            static element => (FrameworkElement)NavigationView.GetHeaderContent(element)!)).IsTrue();

    /// <summary>Verifies raising the routed event calls the PaneOpened handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneOpened_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationView(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.PaneOpened += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(NavigationView.PaneOpenedEvent));
                }

                owner.PaneOpened -= handler;
                owner.RaiseEvent(new(NavigationView.PaneOpenedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the PaneClosed handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneClosed_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationView(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.PaneClosed += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(NavigationView.PaneClosedEvent));
                }

                owner.PaneClosed -= handler;
                owner.RaiseEvent(new(NavigationView.PaneClosedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the SelectionChanged handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionChanged_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationView(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.SelectionChanged += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(NavigationView.SelectionChangedEvent));
                }

                owner.SelectionChanged -= handler;
                owner.RaiseEvent(new(NavigationView.SelectionChangedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the ItemInvoked handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemInvoked_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationView(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.ItemInvoked += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(NavigationView.ItemInvokedEvent));
                }

                owner.ItemInvoked -= handler;
                owner.RaiseEvent(new(NavigationView.ItemInvokedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the BackRequested handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackRequested_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationView(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.BackRequested += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(NavigationView.BackRequestedEvent));
                }

                owner.BackRequested -= handler;
                owner.RaiseEvent(new(NavigationView.BackRequestedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>A menu item with no list has no children, and only an element has a view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChildrenAndViewModel_AreReadOnlyWhereTheyExist()
    {
        const string Context = "context";
        var element = new Grid();
        var without = NavigationView.ViewModelOf(element);
        element.DataContext = Context;
        await Assert.That(!NavigationView.ChildrenOf(null).GetEnumerator().MoveNext()
            && NavigationView.ViewModelOf(null) is null
            && NavigationView.ViewModelOf(Context) is null
            && without is null
            && Equals(NavigationView.ViewModelOf(element), Context)).IsTrue();
    }
}
