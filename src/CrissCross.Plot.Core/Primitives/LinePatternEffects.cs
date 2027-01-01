// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The path effects of the built-in line patterns, made once because every line asks for one.</summary>
internal static class LinePatternEffects
{
    /// <summary>The effect of a line without gaps, which is no effect at all.</summary>
    internal static readonly SKPathEffect None = LinePattern.Solid.GetPathEffect();

    /// <summary>The effect of <see cref="LinePattern.Dashed"/>.</summary>
    private static readonly SKPathEffect _dashed = LinePattern.Dashed.GetPathEffect();

    /// <summary>The effect of <see cref="LinePattern.DenselyDashed"/>.</summary>
    private static readonly SKPathEffect _denselyDashed = LinePattern.DenselyDashed.GetPathEffect();

    /// <summary>The effect of <see cref="LinePattern.Dotted"/>.</summary>
    private static readonly SKPathEffect _dotted = LinePattern.Dotted.GetPathEffect();

    /// <summary>Gets the effect that draws a pattern. It can be shared, so it must not be disposed.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns>The effect. A pattern that is not built in gets a new one.</returns>
    internal static SKPathEffect Of(LinePattern pattern)
    {
        if (pattern.Intervals is null || pattern == LinePattern.Solid)
        {
            return None;
        }

        if (pattern == LinePattern.Dashed)
        {
            return _dashed;
        }

        if (pattern == LinePattern.DenselyDashed)
        {
            return _denselyDashed;
        }

        return pattern == LinePattern.Dotted ? _dotted : pattern.GetPathEffect();
    }
}
