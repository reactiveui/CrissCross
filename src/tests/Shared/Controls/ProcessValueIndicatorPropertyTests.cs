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

/// <summary>Checks the members of <c>ProcessValueIndicator</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ProcessValueIndicatorPropertyTests
#else
public sealed partial class ProcessValueIndicatorPropertyTests
#endif
{
    /// <summary>Verifies State reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.StateProperty,
            static owner => owner.State)).IsTrue();

    /// <summary>Verifies Label reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Label_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.LabelProperty,
            static owner => owner.Label)).IsTrue();

    /// <summary>Verifies DisplayText reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayText_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.DisplayTextProperty,
            static owner => owner.DisplayText)).IsTrue();

    /// <summary>Verifies StatusText reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StatusText_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.StatusTextProperty,
            static owner => owner.StatusText)).IsTrue();

    /// <summary>Verifies Percentage reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Percentage_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.PercentageProperty,
            static owner => owner.Percentage)).IsTrue();

    /// <summary>Verifies NormalizedValue reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NormalizedValue_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.NormalizedValueProperty,
            static owner => owner.NormalizedValue)).IsTrue();

    /// <summary>Verifies HasValidValue reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasValidValue_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.HasValidValueProperty,
            static owner => owner.HasValidValue)).IsTrue();

    /// <summary>Verifies IsAlarm reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsAlarm_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.IsAlarmProperty,
            static owner => owner.IsAlarm)).IsTrue();

    /// <summary>Verifies Status reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Status_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ProcessValueIndicator(),
            ProcessValueIndicator.StatusProperty,
            static owner => owner.Status)).IsTrue();
}
