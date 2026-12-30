// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using InfoBarSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using InfoBarSeverity = CrissCross.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>AlarmItem</c>.</summary>
public sealed class AlarmItemPropertyTests
{
    /// <summary>Verifies IsActive keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new AlarmItem(),
            UiValues.Flag,
            static (owner, value) => owner.IsActive = value,
            static owner => owner.IsActive)).IsTrue();

    /// <summary>Verifies IsClosable keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsClosable_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new AlarmItem(),
            UiValues.Flag,
            static (owner, value) => owner.IsClosable = value,
            static owner => owner.IsClosable)).IsTrue();

    /// <summary>Verifies IsAcknowledgeVisible keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsAcknowledgeVisible_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new AlarmItem(),
            UiValues.Flag,
            static (owner, value) => owner.IsAcknowledgeVisible = value,
            static owner => owner.IsAcknowledgeVisible)).IsTrue();

    /// <summary>Verifies Message keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new AlarmItem(),
            UiValues.Text,
            static (owner, value) => owner.Message = value,
            static owner => owner.Message)).IsTrue();

    /// <summary>Verifies Severity keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new AlarmItem(),
            Gen.Enum<InfoBarSeverity>(),
            static (owner, value) => owner.Severity = value,
            static owner => owner.Severity)).IsTrue();

    /// <summary>Verifies AcknowledgeText keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcknowledgeText_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new AlarmItem(),
            UiValues.Text,
            static (owner, value) => owner.AcknowledgeText = value,
            static owner => owner.AcknowledgeText)).IsTrue();
}
