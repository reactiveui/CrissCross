// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
namespace CrissCross.Plot;

/// <summary>Operators of <see cref="Half"/> that need no expression compiled at run time.</summary>
internal static class HalfArithmetic
{
    /// <summary>Gets the addition} of <see cref="Half"/>.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, T>? Add<T>() =>
        typeof(T) == typeof(Half)
            ? (Func<T, T, T>)(object)(Func<Half, Half, Half>)(static (a, b) => a + b)
            : null;

    /// <summary>Gets the multiplication} of <see cref="Half"/>.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, T>? Multiply<T>() =>
        typeof(T) == typeof(Half)
            ? (Func<T, T, T>)(object)(Func<Half, Half, Half>)(static (a, b) => a * b)
            : null;

    /// <summary>Gets the subtraction} of <see cref="Half"/>.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, T>? Subtract<T>() =>
        typeof(T) == typeof(Half)
            ? (Func<T, T, T>)(object)(Func<Half, Half, Half>)(static (a, b) => a - b)
            : null;

    /// <summary>Gets the less than or equal comparison} of <see cref="Half"/>.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, bool>? LessThanOrEqual<T>() =>
        typeof(T) == typeof(Half)
            ? (Func<T, T, bool>)(object)(Func<Half, Half, bool>)(static (a, b) => a <= b)
            : null;
}
#endif
