// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Finds the primary axis on an edge of a plot.</summary>
internal static class EdgeAxes
{
    /// <summary>Gets the first axis on an edge.</summary>
    /// <typeparam name="TAxis">The type of the axes.</typeparam>
    /// <param name="axes">The axes to search, in the order they were added.</param>
    /// <param name="edge">The side of the plot.</param>
    /// <param name="missing">The message of the exception when no axis is on the edge.</param>
    /// <returns>The first axis on the edge.</returns>
    /// <exception cref="InvalidOperationException">No axis is on the edge.</exception>
    internal static TAxis First<TAxis>(List<TAxis> axes, Edge edge, string missing)
        where TAxis : class, IAxis
    {
        foreach (var axis in axes)
        {
            if (axis.Edge == edge)
            {
                return axis;
            }
        }

        throw new InvalidOperationException(missing);
    }
}
