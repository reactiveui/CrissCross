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

/// <summary>Checks the members of <c>ValidationSummary</c>.</summary>
public sealed class ValidationSummaryPropertyTests
{
    /// <summary>Verifies SummaryState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SummaryState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ValidationSummary(),
            ValidationSummary.SummaryStateProperty,
            ObjectValues.Summaries,
            static (owner, value) => owner.SummaryState = value,
            static owner => owner.SummaryState)).IsTrue();

    /// <summary>Verifies NavigateToFieldCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateToFieldCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ValidationSummary(),
            ValidationSummary.NavigateToFieldCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.NavigateToFieldCommand = value,
            static owner => owner.NavigateToFieldCommand!)).IsTrue();

    /// <summary>A validation summary accepts its state being cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SummaryState_CanBeCleared()
    {
        var summary = new ValidationSummary { SummaryState = new([]) };
        summary.SummaryState = null;
        await Assert.That(summary.SummaryState is null).IsTrue();
    }
}
