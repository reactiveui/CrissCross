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

/// <summary>Checks the members of <c>Chip</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ChipPropertyTests
#else
public sealed partial class ChipPropertyTests
#endif
{
    /// <summary>Verifies Model keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Model_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Chip(),
            Chip.ModelProperty,
            ObjectValues.Chips,
            static (owner, value) => owner.Model = value,
            static owner => owner.Model)).IsTrue();

    /// <summary>Verifies Text keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Chip(),
            Chip.TextProperty,
            UiValues.Text,
            static (owner, value) => owner.Text = value,
            static owner => owner.Text!)).IsTrue();

    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Chip(),
            Chip.IconProperty,
            UiValues.Content,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon!)).IsTrue();

    /// <summary>Verifies IsSelected keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSelected_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Chip(),
            Chip.IsSelectedProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsSelected = value,
            static owner => owner.IsSelected)).IsTrue();

    /// <summary>Verifies IsRemovable keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsRemovable_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Chip(),
            Chip.IsRemovableProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsRemovable = value,
            static owner => owner.IsRemovable)).IsTrue();

    /// <summary>Verifies SelectCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Chip(),
            Chip.SelectCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.SelectCommand = value,
            static owner => owner.SelectCommand!)).IsTrue();

    /// <summary>Verifies RemoveCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Chip(),
            Chip.RemoveCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.RemoveCommand = value,
            static owner => owner.RemoveCommand!)).IsTrue();

    /// <summary>A chip whose model is cleared keeps the text it showed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Model_WhenCleared_KeepsTheText()
    {
        var chip = new Chip { Model = new("key", "text") };
        chip.Model = null;
        await Assert.That(chip.Text == "text").IsTrue();
    }
}
