// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using ListViewViewState = CrissCross.Reactive.WinUI.UI.Controls.ListViewViewState;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingGridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ListViewViewState = CrissCross.WinUI.UI.Controls.ListViewViewState;
using Subject = CrissCross.WinUI.UI.Controls.VirtualizingGridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>VirtualizingGridView</c>.</summary>
public sealed partial class VirtualizingGridViewPropertyTests
{
    /// <summary>Verifies ViewState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.ViewStateProperty,
            Gen.Enum<ListViewViewState>(),
            static (owner, value) => owner.ViewState = value,
            static owner => owner.ViewState)).IsTrue();
}
