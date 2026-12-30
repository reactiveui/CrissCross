// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.PlotImageCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>SavedImageInfo</c>.</summary>
public sealed class SavedImageInfoTests
{
    /// <summary>Checks a saved file holds a picture of the right size, whether its format is named or comes from its extension.</summary>
    /// <param name="extension">The file extension.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(PlotImageCases), nameof(PlotImageCases.GetExtensions))]
    public async Task SavedFile_HoldsThePicture(string extension)
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            using var plot = new Plot();
            _ = plot.Add.Marker(1, 1);
            var named = Saves[extension](plot, Path.Combine(folder.FullName, $"named{extension}"));
            var guessed = plot.Save(Path.Combine(folder.FullName, $"guessed{extension}"), PlotImageCases.Width, PlotImageCases.Height);

            foreach (var saved in new[] { named, guessed })
            {
                await Assert.That((long)saved.FileSize).IsEqualTo(new FileInfo(saved.Path).Length);
                await Assert.That(await ReadSize(saved.Path)).IsEqualTo(Drawn.Of(PlotImageCases.Width, PlotImageCases.Height));
            }
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
