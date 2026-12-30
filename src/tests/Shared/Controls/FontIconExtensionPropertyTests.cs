// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>FontIconExtension</c>.</summary>
public sealed class FontIconExtensionPropertyTests
{
    /// <summary>Verifies Glyph keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Glyph_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FontIconExtension(),
            UiValues.Text,
            static (owner, value) => owner.Glyph = value,
            static owner => owner.Glyph!)).IsTrue();

    /// <summary>Verifies FontFamily keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontFamily_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FontIconExtension(),
            UiValues.Family,
            static (owner, value) => owner.FontFamily = value,
            static owner => owner.FontFamily)).IsTrue();

    /// <summary>Verifies FontSize keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSize_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new FontIconExtension(),
            UiValues.Number,
            static (owner, value) => owner.FontSize = value,
            static owner => owner.FontSize)).IsTrue();
}
