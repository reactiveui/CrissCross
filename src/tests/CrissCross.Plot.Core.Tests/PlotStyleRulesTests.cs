// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests applying and comparing plot styles.</summary>
public sealed class PlotStyleRulesTests
{
    /// <summary>Verifies only the colors that a style names are applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_OneColor_ChangesOnlyThatColor()
    {
        using var plot = new Plot();
        var data = plot.DataBackground.Color;

        PlotStyleRules.Apply(new PlotStyle { FigureBackgroundColor = Colors.Red }, plot);

        using (Assert.Multiple())
        {
            await Assert.That(plot.FigureBackground.Color).IsEqualTo(Colors.Red);
            await Assert.That(plot.DataBackground.Color).IsEqualTo(data);
        }
    }

    /// <summary>Verifies a style compared with itself names nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhereDifferent_SameStyle_NamesNothing()
    {
        PlotStyle style = new() { AxisColor = Colors.Red };

        var changed = PlotStyleRules.WhereDifferent(style, style);

        using (Assert.Multiple())
        {
            await Assert.That(changed.AxisColor).IsNull();
            await Assert.That(changed.Palette).IsNull();
        }
    }

    /// <summary>Verifies absent arguments are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentArguments_Throw()
    {
        using var plot = new Plot();
        var target = plot;

        using (Assert.Multiple())
        {
            await Assert.That(() => PlotStyleRules.Apply(null!, target)).Throws<ArgumentNullException>();
            await Assert.That(static () => PlotStyleRules.Apply(new PlotStyle(), null!)).Throws<ArgumentNullException>();
            await Assert.That(static () => PlotStyleRules.WhereDifferent(null!, new PlotStyle())).Throws<ArgumentNullException>();
            await Assert.That(static () => PlotStyleRules.WhereDifferent(new PlotStyle(), null!)).Throws<ArgumentNullException>();
        }
    }
}
