// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the theme switcher offers and selects only supported themes.</summary>
public sealed class ThemeSwitcherPropertyTests
{
    /// <summary>How much more often a state is generated than no state.</summary>
    private const int StateWeight = 5;

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool, static (selected, system, contrast) => new ThemePreferenceState(selected, system, contrast)));
        var checks = BindablePropertyCheck.Holds(states, ThemeSwitcher.ThemeStateProperty, static (ThemeSwitcher c) => c.ThemeState, static (c, v) => c.ThemeState = v)
            + BindablePropertyCheck.Holds(Commands, ThemeSwitcher.ChangeThemeCommandProperty, static (ThemeSwitcher c) => c.ChangeThemeCommand, static (c, v) => c.ChangeThemeCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks there is a button for each choice and selection follows support and command availability.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectTheme_RunsOnlySupportedChoices()
    {
        var states = Gen.Int[0, StateWeight].SelectMany(static pick =>
            pick < 1
                ? Gen.Const((ThemePreferenceState?)null)
                : Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool, static (selected, system, contrast) =>
                (ThemePreferenceState?)new ThemePreferenceState(selected, system, contrast)));
        var checks = PropertyCheck.Holds(Gen.Select(states, Gen.Enum<ThemeChoice>(), Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (state, choice, hasCommand, allowed) = input;
            var command = hasCommand ? new RecordingCommand { Allowed = allowed } : null;
            var switcher = new ThemeSwitcher { ThemeState = state, ChangeThemeCommand = command };
            var effective = state ?? new ThemePreferenceState(ThemeChoice.System, ThemeChoice.Light, true);
            var buttons = Find<Button>(switcher);
            var expected = effective.SupportsChoice(choice) && hasCommand && allowed;
            var selected = switcher.SelectTheme(choice);
            return selected == expected
                && (command?.Executed.Count ?? 0) == (expected ? 1 : 0)
                && ReferenceEquals(switcher.ThemeState, state)
                && ReferenceEquals(switcher.ChangeThemeCommand, command)
                && SameItems(buttons.ConvertAll(static b => b.Text), OfKind<ThemeChoice>(effective.AvailableChoices).ConvertAll(ThemeSwitcher.GetChoiceText))
                && buttons.TrueForAll(b => b.IsEnabled == (hasCommand && allowed))
                && Find<Label>(switcher)[0].Text == effective.DisplayText;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each choice has its own name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetChoiceText_NamesEveryChoice()
    {
        var checks = PropertyCheck.Holds(Gen.Enum<ThemeChoice>(), static choice =>
            ThemeSwitcher.GetChoiceText(choice) == (choice == ThemeChoice.HighContrast ? "High contrast" : choice.ToString()));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
