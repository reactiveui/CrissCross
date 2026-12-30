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

/// <summary>Checks the members of <c>CheckBoxResultEventArgs</c>.</summary>
public sealed class CheckBoxResultEventArgsPropertyTests
{
    /// <summary>Verifies Checked keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Checked_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new CheckBoxResultEventArgs(),
            UiValues.Flag,
            static (owner, value) => owner.Checked = value,
            static owner => owner.Checked)).IsTrue();

    /// <summary>Verifies UserClicked keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UserClicked_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new CheckBoxResultEventArgs(),
            UiValues.Flag,
            static (owner, value) => owner.UserClicked = value,
            static owner => owner.UserClicked)).IsTrue();
}
