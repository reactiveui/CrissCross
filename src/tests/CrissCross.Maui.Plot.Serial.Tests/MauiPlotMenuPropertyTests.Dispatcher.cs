// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="MauiPlotMenu"/>.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class MauiPlotMenuPropertyTests
{
    /// <summary>Checks saving only asks for a name when there is a page to ask on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartApplicationTestExecutor>]
    public async Task SaveImageDialog_NeedsAPage()
    {
        using var plot = new PlotControl();
        var menu = new MauiPlotMenu(plot);
        Application.Current = null;
        menu.SaveImageDialog(plot.Plot);
        var application = new WindowedApplication();
        Application.Current = application;
        menu.SaveImageDialog(plot.Plot);
        _ = ((IApplication)application).CreateWindow(null!);
        menu.SaveImageDialog(plot.Plot);

        await Assert.That(application.Windows.Count).IsEqualTo(1);
    }

    /// <summary>An application with one window that shows one page.</summary>
    private sealed class WindowedApplication : Application
    {
        /// <inheritdoc />
        protected override Window CreateWindow(IActivationState? activationState) => new(new ContentPage());
    }
}
