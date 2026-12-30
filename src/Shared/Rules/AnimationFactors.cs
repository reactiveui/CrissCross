// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Works out how far an animation has got from its whole distance and the share of it that is done.</summary>
internal static class AnimationFactors
{
    /// <summary>Multiplies the whole distance by the share that is done.</summary>
    /// <param name="values">The whole distance followed by the share.</param>
    /// <param name="parameter">The text <c>negative</c> turns the result around.</param>
    /// <returns>The distance covered, or zero when either value is not a number of this kind.</returns>
    internal static double Scale(object?[] values, object? parameter)
    {
        if (values[0] is not double completeValue || values[1] is not double factor)
        {
            return 0D;
        }

        return parameter is "negative" ? -factor * completeValue : factor * completeValue;
    }
}
