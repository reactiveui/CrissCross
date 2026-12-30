// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Hatches;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using static CrissCross.Plot.Core.Tests.SharedUtilityMemberCases;
using Grid = CrissCross.Plot.Hatches.Grid;
using HatchesGrid = CrissCross.Plot.Hatches.Grid;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Grid"/>.</summary>
public sealed partial class GridPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Grid(),
                SettingCheck.Of<Grid, bool>(nameof(Grid.Rotate), Gen.Bool, static (owner, value) => owner.Rotate = value, static owner => owner.Rotate)) > 0).IsTrue();

    /// <summary>Checks every named plot style and hatch can be made and used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedStyles_ChangeThePlot()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static crossed =>
        {
            using var plot = new Plot();
            new PlotStyles.Dark().Apply(plot);
            var dark = plot.FigureBackground.Color;
            new PlotStyles.Light().Apply(plot);
            Hatches.Grid hatch = crossed ? new(true) : new();
            using var shader = hatch.GetShader(Colors.Red, Colors.Blue, new(0, SharedLibraryContractCases.Side, SharedLibraryContractCases.Side, 0));
            return dark.Luminance < plot.FigureBackground.Color.Luminance && shader is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks grid lines are drawn only for the ticks inside the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grid_IgnoresTicksOutOfView()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedUtilityMemberCases.Most], static beyond =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(0, SharedUtilityMemberCases.Most, 0, SharedUtilityMemberCases.Most);
            plot.Axes.Bottom.TickGenerator = new FixedTicks([new(SharedUtilityMemberCases.Half * SharedUtilityMemberCases.Most, "in", true)]);
            var inside = DataArea(plot);
            plot.Axes.Bottom.TickGenerator = new FixedTicks([new(SharedUtilityMemberCases.Half * SharedUtilityMemberCases.Most, "in", true), new(
                SharedUtilityMemberCases.Most + beyond,
                "out",
                true)]);
            var extra = DataArea(plot);
            return inside.Count > 0 && SharedUtilityMemberCases.Same(inside, extra);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<HatchesGrid>(HatchesGridCases.ApplySettings)).IsGreaterThan(0);
}
