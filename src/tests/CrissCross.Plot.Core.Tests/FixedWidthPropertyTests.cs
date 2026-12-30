// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisLimitManagers;
using CrissCross.Tests;
using FixedWidth = CrissCross.Plot.AxisLimitManagers.FixedWidth;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="FixedWidth"/>.</summary>
public sealed partial class FixedWidthPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new FixedWidth(),
                SettingCheck.Of<FixedWidth, double>(
                    nameof(FixedWidth.ExpandFractionY),
                    ValidValues.Number,
                    static (owner, value) => owner.ExpandFractionY = value,
                    static owner => owner.ExpandFractionY)) > 0).IsTrue();

    /// <summary>Checks the extensions on an axis and a limit manager.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisExtensions_ReadAndChangeTheAxis()
    {
        var checks = PropertyCheck.Holds(PartCases.Numbers, static input =>
        {
            var (a, b) = input;
            using var plot = new Plot();
            IAxis axis = plot.Axes.Bottom;
            axis.Min = a + b;
            axis.Max = a;
            var range = axis.ToRange();
            var inverted = axis.IsInverted();
            axis.RemoveTickGenerator();
            var removed = axis.TickGenerator is TickGenerators.EmptyTickGenerator;
            axis.Collapse();
            var ok = range.IsInverted && PartCases.Near(range.Min, a) && PartCases.Near(range.Max, a + b) && inverted && removed && PartCases.Near(axis.MaximumSize, 0);

            AxisLimits view = new(0, a, 0, b);
            AxisLimits data = new(0, a + b, 0, b + a);
            IAxisLimitManager[] managers = [new FixedWidth(), new Full(), new Slide()];
            foreach (var manager in managers)
            {
                var limits = manager.GetAxisLimits(view, data);
                var across = manager.GetRangeX(view.XRange, data.XRange);
                var up = manager.GetRangeY(view.YRange, data.YRange);
                ok &= PartCases.Near(limits.Left, across.Min) && PartCases.Near(limits.Right, across.Max) && PartCases.Near(limits.Bottom, up.Min) && PartCases.Near(limits.Top, up.Max);
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
