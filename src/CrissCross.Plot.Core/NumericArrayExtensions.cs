// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Converts arrays of doubles to other number types.</summary>
public static class NumericArrayExtensions
{
    /// <summary>Converts the values of an array.</summary>
    /// <param name="input">The values to convert.</param>
    extension(double[] input)
    {
        /// <summary>Writes each value, converted, to the same place in another array.</summary>
        /// <typeparam name="T">The type to convert to.</typeparam>
        /// <param name="destination">Receives the values. It must be at least as long as the input.</param>
        /// <exception cref="ArgumentOutOfRangeException">The destination is too short.</exception>
        public void ConvertTo<T>(T[] destination)
        {
            ArgumentExceptionHelper.ThrowIfNull(destination);
            ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(destination.Length, input.Length);
            for (var i = 0; i < input.Length; i++)
            {
                NumericConversion.DoubleToGeneric(input[i], out destination[i]);
            }
        }
    }
}
