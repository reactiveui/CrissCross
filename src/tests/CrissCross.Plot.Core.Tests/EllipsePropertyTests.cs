// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;
using Checker = CrissCross.Plot.Hatches.Checker;
using Ellipse = CrissCross.Plot.Plottables.Ellipse;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Ellipse"/>.</summary>
public sealed partial class EllipsePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Ellipse(),
                SettingCheck.Of<Ellipse, Color>(
                    nameof(Ellipse.FillHatchColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillHatchColor = value,
                    static owner => owner.FillHatchColor),
                SettingCheck.Of<Ellipse, IHatch?>(
                    nameof(Ellipse.FillHatch),
                    Gen.Const(static () => (IHatch)new Checker()).Null(),
                    static (owner, value) => owner.FillHatch = value,
                    static owner => owner.FillHatch)) > 0).IsTrue();

    /// <summary>Checks the drawing steps a derived item can replace are the ones that run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceableSteps_AreRun()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (radius, annulus, donut) = input;
            using var plot = new Plot();
            var inner = annulus ? radius / (double)PlottableMemberCases.Two : 0;
            ExposedEllipse ellipse = new() { Center = default, RadiusX = radius, RadiusY = radius, InnerRadiusX = inner, InnerRadiusY = inner };
            ellipse.FillStyle.Color = Colors.Blue;
            ExposedPie pie = new([new() { Value = radius, FillColor = Colors.Red }]) { DonutFraction = donut ? 1D / PlottableMemberCases.Two : 0 };
            ExposedPolar polar = new();
            polar.SetCircles([radius, radius + radius]);
            polar.FillStyle.Color = Colors.Green;
            ExposedDecorator decorator = new(ellipse);
            plot.PlottableList.Add(decorator);
            plot.PlottableList.Add(pie);
            plot.PlottableList.Add(polar);
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            var ran = (annulus ? ellipse.Annuli : ellipse.Ellipses) > 0 && (annulus ? ellipse.Ellipses : ellipse.Annuli) == 0
                && (donut ? pie.Donuts : pie.Slices_) > 0 && polar.Backgrounds > 0 && decorator.Renders > 0;
            decorator.Dispose();
            return ran && decorator.Disposals == 1 && ellipse.IsAnnulus == annulus && polar.Circles.Count == PlottableMemberCases.Two;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a sector is closed through its center and an arc is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ellipse_SectorReachesItsCenter()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[3, PlottablePlacementCases.Span], Gen.Bool, Drawn.Of), static input =>
        {
            var (radius, sector) = input;
            using var plot = Picture.Blank();
            var arc = plot.Add.Arc(new(0, 0), radius, Angle.FromDegrees(0), Angle.FromDegrees(PlottablePlacementCases.QuarterTurn));
            arc.IsSector = sector;
            arc.LineColor = PlottablePlacementCases.Ink;
            arc.LineWidth = PlottablePlacementCases.Thick;

            // Half way along the straight side that lies on the horizontal axis.
            return Picture.Of(plot).Shows(radius / PlottablePlacementCases.Half, 0, PlottablePlacementCases.Ink) == sector;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
