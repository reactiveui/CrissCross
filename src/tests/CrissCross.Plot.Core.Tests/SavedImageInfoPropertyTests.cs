// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SavedImageInfo</c>.</summary>
public sealed class SavedImageInfoPropertyTests
{
    /// <summary>Checks a saved image describes itself and writes a page that shows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SavedImages_DescribeThemselves()
    {
        var folder = Directory.CreateTempSubdirectory();
        var path = Path.Combine(folder.FullName, "saved.png");
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, PartCases.Most], size =>
        {
            using var plot = new Plot();
            plot.RenderInMemory(PartCases.Side, PartCases.Side);
            SavedImageInfo made = new(path, size);
            var info = made.WithRenderDetails(plot.RenderManager.LastRender);
            var page = SavedImageInfo.WriteViewer(info.Path, plot.RenderManager.LastRender.FigureRect, size);
            return ReferenceEquals(info, made) && info.Path == path && info.FileSize == size && info.ToString().Contains($"{PartCases.Side}x{PartCases.Side}", StringComparison.Ordinal)
                && File.ReadAllText(page).Contains("saved.png", StringComparison.Ordinal);
        });
        folder.Delete(true);

        await Assert.That(checks).IsGreaterThan(0);
    }
}
