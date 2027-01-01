// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Compares floating point values where no tolerance is wanted.</summary>
internal static class ExactComparison
{
    /// <summary>Tells whether two numbers are equal as <c>==</c> says: a value that is not a number equals nothing.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether the numbers are equal. Positive and negative zero are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool AreEqual(double first, double second) => first <= second && first >= second;

    /// <summary>Tells whether two numbers hold the same value as <c>Equals</c> says, so that a value always matches itself.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether the values match. Two values that are not numbers match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool AreSameValue(double first, double second) => AreEqual(first, second) || (double.IsNaN(first) && double.IsNaN(second));
}
