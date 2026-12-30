// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks how a plot takes touch, mouse and gesture input, and what its menu does.</summary>
public sealed partial class MauiPlotTests
{
    /// <summary>Checks a typed name keeps its dots, and gets the chosen extension once.</summary>
    /// <param name="typed">The name the user typed.</param>
    /// <param name="expected">The file name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "Default.png")]
    [Arguments(" ", "Default.png")]
    [Arguments("chart", PictureName)]
    [Arguments("chart.PNG", PictureName)]
    [Arguments("chart.jpg", PictureName)]
    [Arguments("Results 1.5", "Results 1.5.png")]
    public async Task FileName_KeepsWhatWasTyped(string? typed, string expected) =>
        await Assert.That(MauiPlotMenu.GetFileName(typed, "Default", ".png")).IsEqualTo(expected);
}
