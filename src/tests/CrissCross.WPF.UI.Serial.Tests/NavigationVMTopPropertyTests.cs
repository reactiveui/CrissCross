// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the <c>NavigationVMTop</c> members.</summary>
public sealed partial class NavigationVMTopPropertyTests
{
    /// <summary>The <c>IsExpanded</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExpanded_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationVMTop(),
            NavigationVMTop.IsExpandedProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsExpanded = value,
            static owner => owner.IsExpanded)).IsTrue();

    /// <summary>The <c>Filter</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationVMTop(),
            NavigationVMTop.FilterProperty,
            UiValues.Text,
            static (owner, value) => owner.Filter = value,
            static owner => owner.Filter!)).IsTrue();
}
