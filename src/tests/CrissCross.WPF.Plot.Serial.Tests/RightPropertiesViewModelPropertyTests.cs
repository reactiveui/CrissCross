// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the line panel view model over generated input.</summary>
public sealed class RightPropertiesViewModelPropertyTests
{
    /// <summary>The widest generated line.</summary>
    private const double Widest = 20;

    /// <summary>The number of colors that the line panel offers.</summary>
    private const int LineColors = 9;

    /// <summary>The number of visibility choices that the line panel offers.</summary>
    private const int Visibilities = 2;

    /// <summary>Text that may be missing or empty.</summary>
    private static readonly Gen<string?> Text = Gen.OneOf(
        Gen.Const((string?)null),
        Gen.Const((string?)string.Empty),
        ChartGen.Name.Select(static value => (string?)value));

    /// <summary>Checks every member gives back what it is set to, and the choices are fixed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_KeepTheirValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Text, Gen.Double[0, Widest], Text, Text, Drawn.Of),
            static input =>
            {
                var (name, width, color, visibility) = input;
                using var setting = new ChartObjects();
                using var panel = new RightPropertiesViewModel { SelectedSetting = setting };
                panel.ItemName = name;
                panel.LineWidth = width;
                panel.LineColor = color;
                panel.ItemVisibility = visibility;
                return ReferenceEquals(panel.SelectedSetting, setting) && panel.ItemName == name
                    && panel.LineWidth.CompareTo(width) == 0 && panel.LineColor == color && panel.ItemVisibility == visibility
                    && panel.LineColors.Count == LineColors && panel.Visibilities.Count == Visibilities;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks saving copies the filled-in values, leaves the others alone and does nothing with no series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveConfiguration_CopiesTheFilledValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Text, Gen.Double[0, Widest], Text, Text, Drawn.Of),
            static input =>
            {
                var (name, width, color, visibility) = input;
                using var setting = new ChartObjects("before", "Red");
                using var panel = new RightPropertiesViewModel();
                using var none = panel.SaveConfiguration.Execute().Subscribe();
                panel.SelectedSetting = setting;
                panel.ItemName = name;
                panel.LineWidth = width;
                panel.LineColor = color;
                panel.ItemVisibility = visibility;
                using var run = panel.SaveConfiguration.Execute().Subscribe();
                return setting.ItemName == (string.IsNullOrEmpty(name) ? "before" : name)
                    && setting.LineWidth.CompareTo(width) == 0
                    && setting.Color == (string.IsNullOrEmpty(color) ? "Red" : color)
                    && setting.Visibility == (string.IsNullOrEmpty(visibility) ? "Visible" : visibility);
            });

        await Assert.That(done).IsTrue();
    }
}
