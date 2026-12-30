// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Changes the frame line of every axis that draws one.</summary>
internal static class AxisFrames
{
    /// <summary>Applies one value to the frame line of each axis that has a frame.</summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="axes">The axes. Those without a frame line are skipped.</param>
    /// <param name="value">The value to apply.</param>
    /// <param name="set">Puts the value on a frame line.</param>
    internal static void Apply<TValue>(IEnumerable<IAxis> axes, TValue value, Action<LineStyle, TValue> set)
    {
        foreach (var candidate in axes)
        {
            if (candidate is IStandardAxis axis)
            {
                set(axis.FrameLineStyle, value);
            }
        }
    }
}
