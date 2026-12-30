// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Changes a color component by a percentage of its full range.</summary>
internal static class PercentChange
{
    /// <summary>The largest change in either direction.</summary>
    private const float MaximumChange = 100F;

    /// <summary>The percentage that spans a whole component.</summary>
    private const double FullPercent = 100;

    /// <summary>Checks a change is between minus and plus one hundred percent.</summary>
    /// <param name="factor">The change.</param>
    /// <param name="parameterName">The name of the argument.</param>
    /// <exception cref="ArgumentOutOfRangeException">The change is out of range.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Require(float factor, [CallerArgumentExpression(nameof(factor))] string? parameterName = null)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(factor, MaximumChange, parameterName);
        ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(factor, -MaximumChange, parameterName);
    }

    /// <summary>Adds a percentage to a component that runs from zero to one, staying inside that range.</summary>
    /// <param name="component">The component.</param>
    /// <param name="factor">The change.</param>
    /// <returns>The changed component.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The change is out of range.</exception>
    internal static double ApplyToUnit(double component, float factor)
    {
        Require(factor);
        return Math.Min(1, Math.Max(0, component + (factor / FullPercent)));
    }
}
