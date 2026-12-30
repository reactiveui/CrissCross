// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="PolarAxisCircle"/>.</summary>
public sealed partial class PolarAxisCirclePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new PolarAxisCircle(1),
                SettingCheck.Of<PolarAxisCircle, double>(nameof(PolarAxisCircle.Radius), ValidValues.Length, static (owner, value) => owner.Radius = value, static owner => owner.Radius),
                SettingCheck.Of<PolarAxisCircle, Coordinates>(
                    nameof(PolarAxisCircle.Origin),
                    Gen.OneOf(Coordinates.NaN, Coordinates.Zero, Coordinates.Origin, Coordinates.Infinity),
                    static (owner, value) => owner.Origin = value,
                    static owner => owner.Origin)) > 0).IsTrue();

    /// <summary>Checks the records the polar, triangular, pie and radar drawings keep.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChartParts_KeepWhatTheyAreGiven()
    {
        var checks = PropertyCheck.Holds(PartCases.Numbers, static input =>
        {
            var (a, b) = input;
            PolarAxisCircle circle = new(a) { StartAngle = Angle.FromDegrees(b), SweepAngle = Angle.FromDegrees(a), LabelText = "ring", LabelAngle = Angle.FromDegrees(b) };
            LabelStyle ring = new();
            circle.LabelStyle = ring;
            PolarAxisSpoke spoke = new(Angle.FromDegrees(b), a) { Length = b, LabelPaddingFraction = a };
            TriangularAxisCornerLabel corner = new(new(0, 0), "corner") { Position = new(a, b), LabelText = "moved" };
            var edge = TriangularAxisEdge.Left();
            edge.TickOffset = new(a, b);
            PieSlice slice = new() { Fill = new(Colors.Red), LabelStyle = ring };
            RadarSeries series = new() { Values = [a, b] };
            AxisGradientColorPosition stop = new(Colors.Red, a);
            ContourLine contour = new(CoordinatePath.Open([new Coordinates(a, b)]), b);
            return PartCases.Near(circle.StartAngle.Degrees, b) && PartCases.Near(circle.SweepAngle.Degrees, a) && circle.LabelText == "ring" && PartCases.Near(circle.LabelAngle.Degrees, b)
                && ReferenceEquals(circle.LabelStyle, ring) && PartCases.Near(spoke.Length, b) && PartCases.Near(spoke.LabelPaddingFraction, a) && spoke.LabelStyle is not null
                && corner.Position.Equals(new(a, b)) && corner.LabelText == "moved" && corner.LabelStyle is not null && edge.TickOffset.Equals(new(a, b))
                && slice.Fill.Color.Equals(Colors.Red) && ReferenceEquals(slice.LabelStyle, ring) && series.Values.Count == 1 + 1
                && stop.Color.Equals(Colors.Red) && PartCases.Near(stop.Position, a) && PartCases.Near(contour.Z, b);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
