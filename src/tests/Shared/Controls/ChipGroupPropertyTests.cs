// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross;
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

/// <summary>Checks the members of <c>ChipGroup</c>.</summary>
public sealed class ChipGroupPropertyTests
{
    /// <summary>Verifies GroupState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GroupState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ChipGroup(),
            ChipGroup.GroupStateProperty,
            ObjectValues.ChipGroups,
            static (owner, value) => owner.GroupState = value,
            static owner => owner.GroupState)).IsTrue();

    /// <summary>Verifies SelectionMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ChipGroup(),
            ChipGroup.SelectionModeProperty,
            Gen.Enum<ChipGroupSelectionMode>(),
            static (owner, value) => owner.SelectionMode = value,
            static owner => owner.SelectionMode)).IsTrue();

    /// <summary>Verifies SelectChipCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectChipCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ChipGroup(),
            ChipGroup.SelectChipCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.SelectChipCommand = value,
            static owner => owner.SelectChipCommand!)).IsTrue();

    /// <summary>Verifies RemoveChipCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveChipCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ChipGroup(),
            ChipGroup.RemoveChipCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.RemoveChipCommand = value,
            static owner => owner.RemoveChipCommand!)).IsTrue();
}
