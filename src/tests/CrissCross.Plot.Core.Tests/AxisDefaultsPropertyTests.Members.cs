// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisDefaults</c>.</summary>
public sealed partial class AxisDefaultsPropertyTests
{
    /// <summary>Checks each made style is its own, major marks are longer than minor ones, side titles read in opposite directions, and an axis without data takes the default room.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateTickStylesAndPaddings_ShapeADefaultAxis()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Reach], static input =>
        {
            var major = AxisDefaults.CreateMajorTickStyle();
            var other = AxisDefaults.CreateMajorTickStyle();
            var minor = AxisDefaults.CreateMinorTickStyle();
            major.Length += input;
            var left = new LeftAxis();
            var right = new RightAxis();
            using var paint = Paint.NewDisposablePaint();
            return !ReferenceEquals(major, other) && Exactly.Same(major.Length, other.Length + input) && other.Length > minor.Length && minor.Length > 0
                && Exactly.Same(AxisDefaults.LeftLabelRotation, -AxisDefaults.RightLabelRotation)
                && Exactly.Same(left.LabelRotation, AxisDefaults.LeftLabelRotation) && Exactly.Same(right.LabelRotation, AxisDefaults.RightLabelRotation)
                && Exactly.Same(StandardAxisRules.MeasureVertical(left, paint), AxisDefaults.SizeWhenNoData)
                && left.EmptyLabelPadding.Equals(AxisDefaults.EmptyLabelPadding)
                && left.PaddingBetweenTickAndAxisLabels.Equals(AxisDefaults.PaddingBetweenTickAndAxisLabels)
                && left.PaddingOutsideAxisLabels.Equals(AxisDefaults.PaddingOutsideAxisLabels);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
