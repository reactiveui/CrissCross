// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="RightPropertiesViewModel"/>.</summary>
public sealed class RightPropertiesViewModelTests
{
    /// <summary>The series name.</summary>
    private const string SeriesName = "Speed";

    /// <summary>A line width that is not the default.</summary>
    private const double Width = 3;

    /// <summary>Verifies that every edited value and the object itself are loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowSettings_LoadsEveryEditedValue()
    {
        using var editor = new RightPropertiesViewModel();
        using var settings = new ChartObjects(SeriesName, "Red");
        settings.LineWidth = Width;

        RightPropertiesViewModel.ShowSettings(editor, settings);

        await Assert.That(editor.ItemName).IsEqualTo(SeriesName);
        await Assert.That(editor.LineWidth).IsEqualTo(Width);
        await Assert.That(editor.LineColor).IsEqualTo(settings.Color);
        await Assert.That(editor.ItemVisibility).IsEqualTo(settings.Visibility);
        await Assert.That(ReferenceEquals(editor.SelectedSetting, settings)).IsTrue();
    }
}
