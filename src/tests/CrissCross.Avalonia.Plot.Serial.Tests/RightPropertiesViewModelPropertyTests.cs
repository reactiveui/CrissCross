// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the series properties editor model.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class RightPropertiesViewModelPropertyTests
{
    /// <summary>The number of random runs.</summary>
    private const int Iterations = 60;

    /// <summary>The widest line tried.</summary>
    private const int WidestLine = 20;

    /// <summary>The number of visibility choices.</summary>
    private const int VisibilityChoices = 2;

    /// <summary>A name or other text, often missing or empty.</summary>
    private static readonly Gen<string?> Text = Gen.OneOf((string?)null, string.Empty, "Red", "Invisible");

    /// <summary>Verifies saving copies the width and every value that was given, and keeps the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveConfiguration_AppliesWhatIsGiven() =>
        await Assert.That(static () => Gen.Select(Text, Text, Text, Gen.Int[0, WidestLine], Drawn.Of).Sample(
            static (name, color, visibility, width) =>
            {
                using var editor = new RightPropertiesViewModel();
                using var settings = new ChartObjects("Before", "Green");
                editor.SelectedSetting = settings;
                editor.ItemName = name;
                editor.LineColor = color;
                editor.ItemVisibility = visibility;
                editor.LineWidth = width;
                using var run = editor.SaveConfiguration.Execute().Subscribe();
                return QueuedWork.Run(string.Equals(settings.ItemName, Given(name, "Before"), StringComparison.Ordinal)
                    && string.Equals(settings.Color, Given(color, "Green"), StringComparison.Ordinal)
                    && string.Equals(settings.Visibility, Given(visibility, "Visible"), StringComparison.Ordinal)
                    && settings.LineWidth.CompareTo(width) == 0
                    && ReferenceEquals(editor.SelectedSetting, settings));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies saving with no series selected does nothing, and the choices are offered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveConfiguration_WithoutASeries_DoesNothing()
    {
        using var editor = new RightPropertiesViewModel();
        using var run = editor.SaveConfiguration.Execute().Subscribe();
        var colorsShow = true;
        foreach (var color in editor.LineColors)
        {
            colorsShow &= ColorNames.Resolve(color).A == byte.MaxValue;
        }

        var observed = new ColorsShowAndCount(colorsShow, editor.Visibilities.Count);

        await Assert.That(observed).IsEqualTo(new(true, VisibilityChoices));
    }

    /// <summary>Gets the value kept after saving.</summary>
    /// <param name="value">The value in the editor.</param>
    /// <param name="before">The value of the series.</param>
    /// <returns>The editor value when it holds text, otherwise the series value.</returns>
    private static string Given(string? value, string before) => string.IsNullOrEmpty(value) ? before : value;
}
