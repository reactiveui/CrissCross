// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>CustomMessageBoxRequest</c>.</summary>
public sealed class CustomMessageBoxRequestPropertyTests
{
    /// <summary>Verifies BBCode keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BBCode_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new CustomMessageBoxRequest(),
            UiValues.Text,
            static (owner, value) => owner.BBCode = value,
            static owner => owner.BBCode)).IsTrue();

    /// <summary>Verifies Title keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new CustomMessageBoxRequest(),
            UiValues.Text,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();
}
