// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ThemeChoices"/>.</summary>
public sealed class ThemeChoicesPropertyTests
{
    /// <summary>A dark or high contrast choice reads back from its theme.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ToThemeReadsBack() =>
        await Assert.That(static () => Gen.OneOf(ThemeChoice.Light, ThemeChoice.Dark, ThemeChoice.HighContrast).Sample(static choice =>
            ThemeChoices.FromTheme(
                ThemeChoices.ToTheme(choice, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Friday),
                DayOfWeek.Tuesday,
                DayOfWeek.Friday) == choice)).ThrowsNothing();

    /// <summary>Only the two named themes give a choice other than light.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task FromThemeIsLightForOtherThemes() =>
        await Assert.That(static () => Gen.Int[0, 6].Sample(static day =>
            ThemeChoices.FromTheme((DayOfWeek)day, DayOfWeek.Tuesday, DayOfWeek.Friday) == ThemeChoice.Light
                == ((DayOfWeek)day is not (DayOfWeek.Tuesday or DayOfWeek.Friday)))).ThrowsNothing();
}
