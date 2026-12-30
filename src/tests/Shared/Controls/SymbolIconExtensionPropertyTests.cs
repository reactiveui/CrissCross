// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SymbolIconExtension</c>.</summary>
public sealed class SymbolIconExtensionPropertyTests
{
    /// <summary>Verifies Symbol keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Symbol_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new SymbolIconExtension(),
            Gen.Enum<SymbolRegular>(),
            static (owner, value) => owner.Symbol = value,
            static owner => owner.Symbol)).IsTrue();

    /// <summary>Verifies Filled keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filled_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new SymbolIconExtension(),
            UiValues.Flag,
            static (owner, value) => owner.Filled = value,
            static owner => owner.Filled)).IsTrue();

    /// <summary>Verifies FontSize keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSize_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new SymbolIconExtension(),
            UiValues.Number,
            static (owner, value) => owner.FontSize = value,
            static owner => owner.FontSize)).IsTrue();
}
