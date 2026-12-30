// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if PLOT_MAUI
namespace CrissCross.Maui.Plot.Tests;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks the loading of a chart object's settings into the panel.</summary>
#if PLOT_MAUI
public sealed partial class RightPropertiesViewModelPropertyTests
#else
public sealed class RightPropertiesViewModelPropertyTests
#endif
{
    /// <summary>The longest object name tried.</summary>
    private const int LongestShownName = 8;

    /// <summary>The widest shown line tried.</summary>
    private const int WidestShownLine = 10;

    /// <summary>Verifies that loading and saving without an edit leaves the object as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowSettings_ThenSaving_ChangesNothing()
    {
        Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, LongestShownName], Gen.OneOf("Red", "Blue", "#102030"), Gen.Int[0, WidestShownLine], Drawn.Of).Sample(static (name, color, width) =>
        {
            using var editor = new RightPropertiesViewModel();
            using var settings = new ChartObjects(name, color);
            settings.LineWidth = width;
            var before = new ShowSettingsThenSavingChangesNothingObservation(settings.ItemName, settings.Color, settings.LineWidth, settings.Visibility);

            RightPropertiesViewModel.ShowSettings(editor, settings);
            using var saved = editor.SaveConfiguration.Execute().Subscribe();

            return before == new ShowSettingsThenSavingChangesNothingObservation(settings.ItemName, settings.Color, settings.LineWidth, settings.Visibility);
        });
        await Assert.That(typeof(RightPropertiesViewModel).IsPublic).IsTrue();
    }
}
