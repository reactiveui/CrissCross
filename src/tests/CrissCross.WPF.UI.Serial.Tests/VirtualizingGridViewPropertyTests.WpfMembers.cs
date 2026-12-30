// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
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

/// <summary>Properties of the <c>VirtualizingGridView</c> members WPF declares.</summary>
public sealed partial class VirtualizingGridViewPropertyTests
{
    /// <summary>The <c>ViewState</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingGridView(),
            VirtualizingGridView.ViewStateProperty,
            Gen.Enum<ListViewViewState>(),
            static (owner, value) => owner.ViewState = value,
            static owner => owner.ViewState)).IsTrue();
}
