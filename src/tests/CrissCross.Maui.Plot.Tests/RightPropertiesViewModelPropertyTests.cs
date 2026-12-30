// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="RightPropertiesViewModel"/>.</summary>
public sealed partial class RightPropertiesViewModelPropertyTests
{
    /// <summary>The name of the item before saving.</summary>
    private const string Name = "Speed";

    /// <summary>The largest line width.</summary>
    private const int Widest = 9;

    /// <summary>Checks saving copies what is filled in to the selected item, and leaves the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveConfiguration_CopiesWhatIsFilledIn()
    {
        var text = Gen.OneOf(null, string.Empty, "Red", "Invisible", "Flow");

        Gen.Select(Gen.Bool, text, text, text, Gen.Int[0, Widest], Drawn.Of).Sample(
            static (isSelected, name, colorText, visibility, width) =>
            {
                using var model = new RightPropertiesViewModel();
                using var item = new ChartObjects(Name, Color);
                model.SelectedSetting = isSelected ? item : null;
                model.ItemName = name;
                model.LineColor = colorText;
                model.ItemVisibility = visibility;
                model.LineWidth = width;
                _ = model.SaveConfiguration.Execute().Subscribe();
                return !isSelected
                    ? item.ItemName == Name && item.Color == Color
                    : item.ItemName == Saved(name, Name) && item.Color == Saved(colorText, Color)
                        && item.Visibility == Saved(visibility, "Visible") && PlotGenerators.IsNear(item.LineWidth, width);
            },
            threads: 1);

        using var choices = new RightPropertiesViewModel();
        var done = choices.LineColors.Contains("Blue") && choices.Visibilities.Contains("Invisible");

        await Assert.That(done).IsTrue();
    }

    /// <summary>Gets the value that an item has after saving.</summary>
    /// <param name="typed">The filled in value.</param>
    /// <param name="previous">The value before saving.</param>
    /// <returns>The value after saving.</returns>
    private static string Saved(string? typed, string previous) => string.IsNullOrEmpty(typed) ? previous : typed;
}
