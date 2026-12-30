// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Maui.UI.Gallery;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiGalleryCommandFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>ThemeSwitcher</c>.</summary>
[TUnit.Core.Executors.TestExecutor<MauiApplicationTestExecutor>]
public sealed class ThemeSwitcherTests
{
    /// <summary>Verifies explicit theme transitions update the gallery state and resources.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task ThemeCommand_CyclesBetweenHighContrastLightAndDark()
    {
        Application.SetCurrentApplication(new());

        using var gallery = new GalleryViewModel();
        foreach (var choice in ThemeChoices)
        {
            gallery.SetThemeCommand.Execute(choice);
            await Assert.That(gallery.ThemeState.SelectedChoice).IsEqualTo(choice);
            await Assert.That(gallery.ThemeDescription).IsEqualTo(gallery.ThemeState.DisplayText);
        }
    }
}
