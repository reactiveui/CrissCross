// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ThemePreferenceState"/>.</summary>
public partial class ThemePreferenceStateTests
{
    /// <summary>Provides the expected theme choice count.</summary>
    private const int ExpectedThemeChoiceCount = 3;

    /// <summary>Verifies that choosing the system theme uses the theme reported by the system.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ThemePreferenceState_SystemPreference_UsesSystemChoiceAsEffectiveTheme()
    {
        var state = new ThemePreferenceState(ThemeChoice.System, ThemeChoice.Dark, supportsHighContrast: false);

        await Assert.That(state.SelectedChoice).IsEqualTo(ThemeChoice.System);
        await Assert.That(state.SystemChoice).IsEqualTo(ThemeChoice.Dark);
        await Assert.That(state.EffectiveChoice).IsEqualTo(ThemeChoice.Dark);
        await Assert.That(state.IsSystemSelected).IsTrue();
        await Assert.That(state.SupportsChoice(ThemeChoice.HighContrast)).IsFalse();
        await Assert.That(state.AvailableChoices).Count().IsEqualTo(ExpectedThemeChoiceCount);
        await Assert.That(state.DisplayText).IsEqualTo("System (Dark)");
    }

    /// <summary>Verifies that requesting unsupported high contrast falls back to the system theme.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ThemePreferenceState_UnsupportedHighContrast_FallsBackToSystemChoice()
    {
        var state = new ThemePreferenceState(ThemeChoice.HighContrast, ThemeChoice.Light, supportsHighContrast: false);

        await Assert.That(state.SelectedChoice).IsEqualTo(ThemeChoice.HighContrast);
        await Assert.That(state.EffectiveChoice).IsEqualTo(ThemeChoice.Light);
        await Assert.That(state.IsHighContrastEffective).IsFalse();
        await Assert.That(state.DisplayText).IsEqualTo("High contrast (using Light)");
    }
}
