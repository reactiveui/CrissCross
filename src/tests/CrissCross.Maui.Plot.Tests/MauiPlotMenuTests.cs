// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks the dialogs that saving a picture goes through.</summary>
public sealed class MauiPlotMenuTests
{
    /// <summary>The side of a drawn plot.</summary>
    private const int Side = 100;

    /// <summary>The offered default name.</summary>
    private const string DefaultName = "Plot";

    /// <summary>Checks closing the format list asks nothing more.</summary>
    /// <param name="chosen">What the format list gives.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("  ")]
    public async Task SaveThroughDialogsAsync_NoFormat_AsksNothingMore(string? chosen)
    {
        var asked = 0;
        var reported = 0;
        using PlotModel plot = new();

        await MauiPlotMenu.SaveThroughDialogsAsync(
            plot,
            new(
                _ => Task.FromResult(chosen),
                _ =>
                {
                    asked++;
                    return Task.FromResult<string?>("chart");
                },
                _ =>
                {
                    reported++;
                    return Task.CompletedTask;
                }),
            Path.GetTempPath(),
            DefaultName);

        await Assert.That(asked).IsEqualTo(0);
        await Assert.That(reported).IsEqualTo(0);
    }

    /// <summary>Checks cancelling the name prompt saves and reports nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveThroughDialogsAsync_CancelledName_ReportsNothing()
    {
        var reported = 0;
        string? offered = null;
        using PlotModel plot = new();

        await MauiPlotMenu.SaveThroughDialogsAsync(
            plot,
            new(
                static formats => Task.FromResult<string?>(formats[0]),
                name =>
                {
                    offered = name;
                    return Task.FromResult<string?>(null);
                },
                _ =>
                {
                    reported++;
                    return Task.CompletedTask;
                }),
            Path.GetTempPath(),
            DefaultName);

        await Assert.That(offered).IsEqualTo(DefaultName);
        await Assert.That(reported).IsEqualTo(0);
    }

    /// <summary>Checks the picture is saved in the chosen format under the typed name and the result is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveThroughDialogsAsync_FormatAndName_SavesAndReports()
    {
        var folder = Directory.CreateTempSubdirectory().FullName;
        try
        {
            List<string> reports = [];
            using PlotModel plot = new();
            using var image = plot.GetImage(Side, Side);

            await MauiPlotMenu.SaveThroughDialogsAsync(
                plot,
                new(
                    static _ => Task.FromResult<string?>("PNG Files .png"),
                    static _ => Task.FromResult<string?>("chart"),
                    message =>
                    {
                        reports.Add(message.Title);
                        return Task.CompletedTask;
                    }),
                folder,
                DefaultName);

            await Assert.That(reports).IsEquivalentTo(["Success"]);
            await Assert.That(File.Exists(Path.Combine(folder, "chart.png"))).IsTrue();
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
