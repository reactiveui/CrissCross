// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Rejects zoom fractions that are zero or less.</summary>
internal static class ZoomFractions
{
    /// <summary>The message of the exception for a fraction that cannot be used.</summary>
    internal const string Message = "A zoom fraction must be more than 0.";

    /// <summary>Throws when either fraction is zero or less.</summary>
    /// <param name="horizontal">The horizontal fraction.</param>
    /// <param name="vertical">The vertical fraction.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    internal static void ThrowIfNotPositive(double horizontal, double vertical)
    {
        if (horizontal <= 0 || vertical <= 0)
        {
            throw new ArgumentException(Message);
        }
    }
}
