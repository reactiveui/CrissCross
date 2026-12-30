// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ThemePreferenceState"/>.</summary>
public sealed partial class ThemePreferenceStateTests
{
    /// <summary>Provides the number of non-high-contrast theme choices.</summary>
    private const int StandardThemeChoiceCount = 3;

    /// <summary>Verifies concrete, system, and unsupported high-contrast preferences.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ThemePreference_ResolvesEverySupportedAndFallbackChoice()
    {
        var system = new ThemePreferenceState(ThemeChoice.System, ThemeChoice.Dark, true);
        var highContrast = new ThemePreferenceState(ThemeChoice.HighContrast, ThemeChoice.Light, true);
        var fallback = new ThemePreferenceState(ThemeChoice.HighContrast, ThemeChoice.Dark, false);
        var normalized = new ThemePreferenceState(ThemeChoice.Dark, ThemeChoice.System, false);

        await Assert.That(system.EffectiveChoice).IsEqualTo(ThemeChoice.Dark);
        await Assert.That(system.DisplayText).IsEqualTo("System (Dark)");
        await Assert.That(highContrast.IsHighContrastEffective).IsTrue();
        await Assert.That(highContrast.DisplayText).IsEqualTo("High contrast");
        await Assert.That(fallback.EffectiveChoice).IsEqualTo(ThemeChoice.Dark);
        await Assert.That(fallback.DisplayText).IsEqualTo("High contrast (using Dark)");
        await Assert.That(fallback.SupportsChoice(ThemeChoice.HighContrast)).IsFalse();
        await Assert.That(fallback.AvailableChoices).Count().IsEqualTo(StandardThemeChoiceCount);
        await Assert.That(normalized.SystemChoice).IsEqualTo(ThemeChoice.Light);
    }
}
