// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationVMBase</c>.</summary>
public sealed class NavigationVMBasePropertyTests
{
    /// <summary>Verifies IsExpanded keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExpanded_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationVMBase(),
            NavigationVMBase.IsExpandedProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsExpanded = value,
            static owner => owner.IsExpanded)).IsTrue();

    /// <summary>Verifies Filter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationVMBase(),
            NavigationVMBase.FilterProperty,
            UiValues.Text,
            static (owner, value) => owner.Filter = value,
            static owner => owner.Filter!)).IsTrue();

    /// <summary>Verifies only entries whose name holds the filter show, whichever of the two is set first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filter_HidesTheEntriesThatDoNotMatch()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            string[] names = ["alpha", "beta", "gamma", string.Empty];
            string[] filters = ["a", "et", "z", string.Empty];
            Gen.Select(Gen.Int[0, names.Length - 1].Array[1, 4], Gen.Int[0, filters.Length - 1], Gen.Bool, Drawn.Of).Sample(
                (picks, pick, filterFirst) =>
                {
                    var filter = filters[pick];
                    var entries = new NavigationModel[picks.Length];
                    for (var i = 0; i < picks.Length; i++)
                    {
                        entries[i] = new(null, []) { Name = names[picks[i]] };
                    }

                    var list = new NavigationVMBase();
                    if (filterFirst)
                    {
                        list.Filter = filter;
                        list.ItemsSource = entries;
                    }
                    else
                    {
                        list.ItemsSource = entries;
                        list.Filter = filter;
                    }

                    return Array.TrueForAll(
                        entries,
                        entry => (entry.Visibility == Visibility.Visible) == (entry.Name!.Length == 0 || entry.Name.Contains(filter, StringComparison.Ordinal)));
                },
                iter: 60,
                threads: 1);
            return true;
        }
    }

    /// <summary>A navigation view model accepts its items being cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemsSource_CanBeCleared()
    {
        var navigation = new NavigationVMBase { ItemsSource = [] };
        navigation.ClearValue(NavigationVMBase.ItemsSourceProperty);
        await Assert.That(navigation.ReadLocalValue(NavigationVMBase.ItemsSourceProperty) == DependencyProperty.UnsetValue).IsTrue();
    }
}
