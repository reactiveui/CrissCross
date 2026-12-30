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

/// <summary>Checks the members of <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherPropertyTests
{
    /// <summary>Verifies SelectedChoice keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedChoice_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ThemeSwitcher(),
            ThemeSwitcher.SelectedChoiceProperty,
            Gen.Enum<ThemeChoice>(),
            static (owner, value) => owner.SelectedChoice = value,
            static owner => owner.SelectedChoice)).IsTrue();

    /// <summary>Verifies SystemChoice keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemChoice_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ThemeSwitcher(),
            ThemeSwitcher.SystemChoiceProperty,
            Gen.Enum<ThemeChoice>(),
            static (owner, value) => owner.SystemChoice = value,
            static owner => owner.SystemChoice)).IsTrue();

    /// <summary>Verifies SupportsHighContrast keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SupportsHighContrast_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ThemeSwitcher(),
            ThemeSwitcher.SupportsHighContrastProperty,
            UiValues.Flag,
            static (owner, value) => owner.SupportsHighContrast = value,
            static owner => owner.SupportsHighContrast)).IsTrue();

    /// <summary>Verifies CurrentState reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentState_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ThemeSwitcher(),
            ThemeSwitcher.CurrentStateProperty,
            static owner => owner.CurrentState)).IsTrue();

    /// <summary>Verifies ThemeService reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeService_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ThemeSwitcher(),
            ThemeSwitcher.ThemeServiceProperty,
            static owner => owner.ThemeService)).IsTrue();

    /// <summary>Verifies ThemeChangedCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeChangedCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ThemeSwitcher(),
            ThemeSwitcher.ThemeChangedCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.ThemeChangedCommand = value,
            static owner => owner.ThemeChangedCommand!)).IsTrue();
}
