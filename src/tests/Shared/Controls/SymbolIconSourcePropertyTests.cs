// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using SymbolIconSource = CrissCross.Reactive.WinUI.UI.Controls.SymbolIconSource;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using SymbolIconSource = CrissCross.WinUI.UI.Controls.SymbolIconSource;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SymbolIconSource</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SymbolIconSourcePropertyTests
#else
public sealed partial class SymbolIconSourcePropertyTests
#endif
{
    /// <summary>Verifies FontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SymbolIconSource(),
            SymbolIconSource.FontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.FontSize = value,
            static owner => owner.FontSize)).IsTrue();

    /// <summary>Verifies FontWeight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontWeight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SymbolIconSource(),
            SymbolIconSource.FontWeightProperty,
            UiValues.Weight,
            static (owner, value) => owner.FontWeight = value,
            static owner => owner.FontWeight)).IsTrue();

    /// <summary>Verifies FontStyle reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontStyle_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new SymbolIconSource(),
            SymbolIconSource.FontStyleProperty,
            static owner => owner.FontStyle)).IsTrue();

    /// <summary>Verifies Symbol keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Symbol_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SymbolIconSource(),
            SymbolIconSource.SymbolProperty,
            Gen.Enum<SymbolRegular>(),
            static (owner, value) => owner.Symbol = value,
            static owner => owner.Symbol)).IsTrue();

    /// <summary>Verifies Filled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SymbolIconSource(),
            SymbolIconSource.FilledProperty,
            UiValues.Flag,
            static (owner, value) => owner.Filled = value,
            static owner => owner.Filled)).IsTrue();
}
