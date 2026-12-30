// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ThemeChoices"/>.</summary>
public sealed class ThemeChoicesTests
{
    /// <summary>A theme enum like the ones of the controls libraries.</summary>
    private enum Theme
    {
        /// <summary>No theme.</summary>
        Unknown = 0,

        /// <summary>The light theme.</summary>
        Light = 1,

        /// <summary>The dark theme.</summary>
        Dark = 2,

        /// <summary>The high contrast theme.</summary>
        HighContrast = 3,
    }

    /// <summary>Checks each choice gives its theme, and no other choice gives the light one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToTheme_GivesTheThemeOfTheChoice()
    {
        await Assert.That(ThemeChoices.ToTheme(ThemeChoice.Dark, Theme.Light, Theme.Dark, Theme.HighContrast)).IsEqualTo(Theme.Dark);
        await Assert.That(ThemeChoices.ToTheme(ThemeChoice.HighContrast, Theme.Light, Theme.Dark, Theme.HighContrast)).IsEqualTo(Theme.HighContrast);
        await Assert.That(ThemeChoices.ToTheme(ThemeChoice.System, Theme.Light, Theme.Dark, Theme.HighContrast)).IsEqualTo(Theme.Light);
    }

    /// <summary>Checks each theme gives its choice, and any other theme is light.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromTheme_GivesTheChoiceOfTheTheme()
    {
        await Assert.That(ThemeChoices.FromTheme(Theme.Dark, Theme.Dark, Theme.HighContrast)).IsEqualTo(ThemeChoice.Dark);
        await Assert.That(ThemeChoices.FromTheme(Theme.HighContrast, Theme.Dark, Theme.HighContrast)).IsEqualTo(ThemeChoice.HighContrast);
        await Assert.That(ThemeChoices.FromTheme(Theme.Unknown, Theme.Dark, Theme.HighContrast)).IsEqualTo(ThemeChoice.Light);
    }
}
