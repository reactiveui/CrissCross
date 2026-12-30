// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Turns the bottom or left axis so that its values go up or down.</summary>
internal static class AxisDirection
{
    /// <summary>Sets the direction of one axis, keeping its two limits. It autoscales first if the limits have not been set.</summary>
    /// <param name="axes">The axes to change.</param>
    /// <param name="plot">The plot whose lock drawing takes.</param>
    /// <param name="vertical">Whether to change the left axis instead of the bottom axis.</param>
    /// <param name="descending">Whether values go down, so that the first limit is the larger one.</param>
    internal static void Set(AxisManager axes, Plot plot, bool vertical, bool descending)
    {
        using (plot.EnterSync())
        {
            if (!axes.LimitsHaveBeenSet)
            {
                axes.AutoScale();
            }

            var limits = axes.GetLimits();
            var one = vertical ? limits.Bottom : limits.Left;
            var other = vertical ? limits.Top : limits.Right;
            var low = Math.Min(one, other);
            var high = Math.Max(one, other);
            var first = descending ? high : low;
            var second = descending ? low : high;

            if (vertical)
            {
                axes.SetLimitsY(first, second);
                return;
            }

            axes.SetLimitsX(first, second);
        }
    }
}
