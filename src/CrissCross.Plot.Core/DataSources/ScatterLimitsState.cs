// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>The limits of a scatter source that have been worked out so far.</summary>
/// <param name="X">The horizontal range, or <see cref="CoordinateRange.NotSet"/> before it is read.</param>
/// <param name="Y">The vertical range, or <see cref="CoordinateRange.NotSet"/> before it is read.</param>
/// <param name="Both">Both ranges, or nothing before they are read together.</param>
internal readonly record struct ScatterLimitsState(CoordinateRange X, CoordinateRange Y, AxisLimits? Both)
{
    /// <summary>Gets the state with nothing worked out.</summary>
    internal static ScatterLimitsState Empty => new(CoordinateRange.NotSet, CoordinateRange.NotSet, null);
}
