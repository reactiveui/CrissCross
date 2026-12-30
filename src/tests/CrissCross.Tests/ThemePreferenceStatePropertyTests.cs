// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks every combination of chosen theme, system theme and contrast support.</summary>
public sealed class ThemePreferenceStatePropertyTests
{
    /// <summary>The names of the themes, in the order of the enum values.</summary>
    private static readonly string[] ThemeNames = ["System", "Light", "Dark", "High contrast"];

    /// <summary>Checks the effective theme is always one the app can show, and follows the choice when it can.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EffectiveChoice_IsAlwaysSupported()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool, Drawn.Of), static input =>
        {
            var (selected, system, contrast) = input;
            var state = new ThemePreferenceState(selected, system, contrast);
            ThemeChoice[] available = [.. state.AvailableChoices];
            var systemIsConcrete = system != ThemeChoice.System && Array.Exists(available, choice => choice == system);
            var followsSelection = selected != ThemeChoice.System && Array.Exists(available, choice => choice == selected);
            return state.EffectiveChoice != ThemeChoice.System
                && Array.Exists(available, choice => choice == state.EffectiveChoice)
                && state.SystemChoice == (systemIsConcrete ? system : ThemeChoice.Light)
                && state.EffectiveChoice == (followsSelection ? selected : state.SystemChoice)
                && state.SupportsChoice(selected) == Array.Exists(available, choice => choice == selected)
                && state.IsHighContrastEffective == (state.EffectiveChoice == ThemeChoice.HighContrast);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a theme state describes its selection and lists what can be selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Theme_DescribesTheSelection()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool, Drawn.Of), static input =>
        {
            var (selected, system, contrast) = input;
            var state = new ThemePreferenceState(selected, system, contrast);
            var effective = ThemeNames[(int)state.EffectiveChoice];
            var text = selected switch
            {
                ThemeChoice.System => $"System ({effective})",
                ThemeChoice.HighContrast when !contrast => $"High contrast (using {effective})",
                _ => ThemeNames[(int)selected],
            };
            var first = new ThemePreferenceState(selected);
            var second = new ThemePreferenceState(selected, system);
            return state.SelectedChoice == selected
                && state.SupportsHighContrast == contrast
                && state.IsSystemSelected == (selected == ThemeChoice.System)
                && state.DisplayText == text
                && state.AvailableChoices.Count == (contrast ? ThemeNames.Length : ThemeNames.Length - 1)
                && first is { SupportsHighContrast: true, SystemChoice: ThemeChoice.Light }
                && first.SelectedChoice == selected
                && second.SupportsHighContrast
                && second.SystemChoice == (system == ThemeChoice.System ? ThemeChoice.Light : system);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
