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

/// <summary>Checks the members of <c>CommandButton</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class CommandButtonPropertyTests
#else
public sealed partial class CommandButtonPropertyTests
#endif
{
    /// <summary>Verifies State keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CommandButton(),
            CommandButton.StateProperty,
            Gen.Enum<CommandButtonState>(),
            static (owner, value) => owner.State = value,
            static owner => owner.State)).IsTrue();

    /// <summary>Verifies IsExecuting keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecuting_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CommandButton(),
            CommandButton.IsExecutingProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsExecuting = value,
            static owner => owner.IsExecuting)).IsTrue();

    /// <summary>Verifies Progress keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CommandButton(),
            CommandButton.ProgressProperty,
            UiValues.Number.Nullable(),
            static (owner, value) => owner.Progress = value,
            static owner => owner.Progress)).IsTrue();

    /// <summary>Verifies ExecutingContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecutingContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CommandButton(),
            CommandButton.ExecutingContentProperty,
            UiValues.Content,
            static (owner, value) => owner.ExecutingContent = value,
            static owner => owner.ExecutingContent!)).IsTrue();

    /// <summary>Verifies ErrorContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CommandButton(),
            CommandButton.ErrorContentProperty,
            UiValues.Content,
            static (owner, value) => owner.ErrorContent = value,
            static owner => owner.ErrorContent!)).IsTrue();
}
