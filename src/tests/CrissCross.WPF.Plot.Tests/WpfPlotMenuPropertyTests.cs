// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the plot context menu over generated input.</summary>
public sealed class WpfPlotMenuPropertyTests
{
    /// <summary>Checks only a file or format that cannot be written is reported to the user.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSaveFailure_IsAboutTheFileOrTheFormat()
    {
        using (Assert.Multiple())
        {
            await Assert.That(PlotMenuOperations.IsSaveFailure(new IOException())).IsTrue();
            await Assert.That(PlotMenuOperations.IsSaveFailure(new UnauthorizedAccessException())).IsTrue();
            await Assert.That(PlotMenuOperations.IsSaveFailure(new NotSupportedException())).IsTrue();
            await Assert.That(PlotMenuOperations.IsSaveFailure(new InvalidOperationException())).IsFalse();
        }
    }

    /// <summary>Checks a path is chosen only when the dialog is accepted with a name.</summary>
    /// <param name="result">The dialog result.</param>
    /// <param name="fileName">The dialog's file name.</param>
    /// <param name="expected">The chosen path.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, "plot.png", "plot.png")]
    [Arguments(true, "", null)]
    [Arguments(false, "plot.png", null)]
    [Arguments(null, "plot.png", null)]
    public async Task ChosenPath_NeedsAnAcceptedName(bool? result, string fileName, string? expected) =>
        await Assert.That(WpfPlotMenu.ChosenPath(result, fileName)).IsEqualTo(expected);
}
