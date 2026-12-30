// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks setting a label.</summary>
public sealed partial class PlotTests
{
    /// <summary>Checks the size changes only when one is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetLabel_ChangesTheSizeOnlyWhenGiven()
    {
        const float Size = 33;
        LabelStyle style = new();
        var before = style.FontSize;

        Plot.SetLabel(style, "first", null);
        var kept = style.FontSize;
        Plot.SetLabel(style, "second", Size);

        await Assert.That(kept).IsEqualTo(before);
        await Assert.That(style.FontSize).IsEqualTo(Size);
        await Assert.That(style.Text).IsEqualTo("second");
    }
}
