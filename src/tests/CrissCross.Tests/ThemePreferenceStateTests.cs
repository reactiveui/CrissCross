// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>ThemePreferenceState</c>.</summary>
public sealed partial class ThemePreferenceStateTests
{
    /// <summary>Provides an undefined enum value used by fallback formatting tests.</summary>
    private const int UndefinedEnumValue = 999;

    /// <summary>Provides an undefined preset for fallback-label behavior.</summary>
    private const int UndefinedPresetValue = 999;

    /// <summary>Checks an unsupported high contrast choice and an undefined choice fall back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsupportedAndUnknownChoices_FallBack()
    {
        var unsupportedHighContrast = new ThemePreferenceState(ThemeChoice.HighContrast, ThemeChoice.Dark, false);
        var unknownTheme = new ThemePreferenceState((ThemeChoice)UndefinedEnumValue, (ThemeChoice)UndefinedEnumValue, false);
        await Assert.That(unsupportedHighContrast.SupportsChoice(ThemeChoice.HighContrast)).IsFalse();
        await Assert.That(unsupportedHighContrast.DisplayText).IsEqualTo("High contrast (using Dark)");
        await Assert.That(unknownTheme.EffectiveChoice).IsEqualTo(ThemeChoice.Light);
        await Assert.That(unknownTheme.DisplayText).IsEqualTo("System");
    }

    /// <summary>Checks the display text with and without high contrast support.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HighContrast_DependsOnSupport()
    {
        var unavailableHighContrast = new ThemePreferenceState(ThemeChoice.HighContrast, ThemeChoice.Dark, false);
        var system = new ThemePreferenceState(ThemeChoice.System, ThemeChoice.HighContrast, true);
        await Assert.That(unavailableHighContrast.DisplayText).IsEqualTo("High contrast (using Dark)");
        await Assert.That(unavailableHighContrast.SupportsChoice(ThemeChoice.HighContrast)).IsFalse();
        await Assert.That(system.DisplayText).IsEqualTo("System (High contrast)");
    }

    /// <summary>Checks an undefined choice is shown as the system choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UndefinedChoice_ShowsAsSystem()
    {
        var theme = new ThemePreferenceState((ThemeChoice)UndefinedPresetValue, ThemeChoice.Light);
        await Assert.That(theme.DisplayText).IsEqualTo("System");
    }

    /// <summary>Checks supported high contrast is effective.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SupportedHighContrast_IsEffective()
    {
        var highContrast = new ThemePreferenceState(ThemeChoice.HighContrast, ThemeChoice.Dark, true);
        await Assert.That(highContrast.IsHighContrastEffective).IsTrue();
        await Assert.That(highContrast.SupportsChoice(ThemeChoice.HighContrast)).IsTrue();
    }
}
