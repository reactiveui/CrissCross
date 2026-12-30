// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SegmentedControl</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SegmentedControlPropertyTests
#else
public sealed partial class SegmentedControlPropertyTests
#endif
{
    /// <summary>Verifies SelectionState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SegmentedControl(),
            SegmentedControl.SelectionStateProperty,
            ObjectValues.Selections,
            static (owner, value) => owner.SelectionState = value,
            static owner => owner.SelectionState)).IsTrue();

    /// <summary>Verifies SelectedKey keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedKey_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SegmentedControl(),
            SegmentedControl.SelectedKeyProperty,
            UiValues.Text,
            static (owner, value) => owner.SelectedKey = value,
            static owner => owner.SelectedKey!)).IsTrue();

    /// <summary>Verifies SelectionChangedCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionChangedCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SegmentedControl(),
            SegmentedControl.SelectionChangedCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.SelectionChangedCommand = value,
            static owner => owner.SelectionChangedCommand!)).IsTrue();
}
