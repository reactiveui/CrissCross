// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiNativeControlCompositionFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherTests
{
    /// <summary>Verifies ThemeSwitcher renders allowed choices and emits ThemeChoice command parameters.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ThemeSwitcher_RendersChoicesAndInvokesThemeChoiceCommand()
    {
        var command = new CaptureCommand();
        var switcher = new ThemeSwitcher { ThemeState = new(ThemeChoice.System, ThemeChoice.Dark, supportsHighContrast: true), ChangeThemeCommand = command };

        var buttons = FindDescendants<Button>(switcher);
        var description = GetSingle(FindDescendants<Label>(switcher));
        var highContrastButton = FindButton(buttons, "High contrast");
        highContrastButton.Command?.Execute(highContrastButton.CommandParameter);

        await Assert.That(GetButtonTexts(buttons)).IsEquivalentTo(["System", "Light", "Dark", "High contrast"]);
        await Assert.That(AllButtonsUseCommand(buttons, command)).IsTrue();
        await Assert.That(buttons.Count).IsEqualTo(ThemeButtonCount);
        await Assert.That(description.Text).IsEqualTo("System (Dark)");
        await Assert.That(command.LastParameter).IsEqualTo(ThemeChoice.HighContrast);
    }
}
