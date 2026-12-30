// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>
/// Operators of the number types that need no expression compiled at run time. Each result wraps around on
/// overflow, as the compiled expression does. Types with no operator in expressions, such as <see cref="sbyte"/>
/// arithmetic and <see cref="nint"/>, are left to the expression, which rejects them.
/// </summary>
internal static class BuiltInArithmetic
{
    /// <summary>Gets the addition of a type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, T>? Add<T>()
    {
        if (HalfArithmetic.Add<T>() is { } halfOperator)
        {
            return halfOperator;
        }

        if (typeof(T) == typeof(long))
        {
            return (Func<T, T, T>)(object)(Func<long, long, long>)(static (a, b) => unchecked(a + b));
        }

        if (typeof(T) == typeof(short))
        {
            return (Func<T, T, T>)(object)(Func<short, short, short>)(static (a, b) => unchecked((short)(a + b)));
        }

        if (typeof(T) == typeof(ushort))
        {
            return (Func<T, T, T>)(object)(Func<ushort, ushort, ushort>)(static (a, b) => unchecked((ushort)(a + b)));
        }

        if (typeof(T) == typeof(uint))
        {
            return (Func<T, T, T>)(object)(Func<uint, uint, uint>)(static (a, b) => unchecked(a + b));
        }

        return typeof(T) == typeof(ulong)
            ? (Func<T, T, T>)(object)(Func<ulong, ulong, ulong>)(static (a, b) => unchecked(a + b))
            : null;
    }

    /// <summary>Gets the multiplication of a type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, T>? Multiply<T>()
    {
        if (HalfArithmetic.Multiply<T>() is { } halfOperator)
        {
            return halfOperator;
        }

        if (typeof(T) == typeof(long))
        {
            return (Func<T, T, T>)(object)(Func<long, long, long>)(static (a, b) => unchecked(a * b));
        }

        if (typeof(T) == typeof(short))
        {
            return (Func<T, T, T>)(object)(Func<short, short, short>)(static (a, b) => unchecked((short)(a * b)));
        }

        if (typeof(T) == typeof(ushort))
        {
            return (Func<T, T, T>)(object)(Func<ushort, ushort, ushort>)(static (a, b) => unchecked((ushort)(a * b)));
        }

        if (typeof(T) == typeof(uint))
        {
            return (Func<T, T, T>)(object)(Func<uint, uint, uint>)(static (a, b) => unchecked(a * b));
        }

        return typeof(T) == typeof(ulong)
            ? (Func<T, T, T>)(object)(Func<ulong, ulong, ulong>)(static (a, b) => unchecked(a * b))
            : null;
    }

    /// <summary>Gets the subtraction of a type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, T>? Subtract<T>()
    {
        if (HalfArithmetic.Subtract<T>() is { } halfOperator)
        {
            return halfOperator;
        }

        if (typeof(T) == typeof(long))
        {
            return (Func<T, T, T>)(object)(Func<long, long, long>)(static (a, b) => unchecked(a - b));
        }

        if (typeof(T) == typeof(short))
        {
            return (Func<T, T, T>)(object)(Func<short, short, short>)(static (a, b) => unchecked((short)(a - b)));
        }

        if (typeof(T) == typeof(ushort))
        {
            return (Func<T, T, T>)(object)(Func<ushort, ushort, ushort>)(static (a, b) => unchecked((ushort)(a - b)));
        }

        if (typeof(T) == typeof(uint))
        {
            return (Func<T, T, T>)(object)(Func<uint, uint, uint>)(static (a, b) => unchecked(a - b));
        }

        return typeof(T) == typeof(ulong)
            ? (Func<T, T, T>)(object)(Func<ulong, ulong, ulong>)(static (a, b) => unchecked(a - b))
            : null;
    }

    /// <summary>Gets the less than or equal comparison of a type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function, or null for other types.</returns>
    internal static Func<T, T, bool>? LessThanOrEqual<T>()
    {
        if (HalfArithmetic.LessThanOrEqual<T>() is { } halfComparison)
        {
            return halfComparison;
        }

        if (typeof(T) == typeof(long))
        {
            return (Func<T, T, bool>)(object)(Func<long, long, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(short))
        {
            return (Func<T, T, bool>)(object)(Func<short, short, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(sbyte))
        {
            return (Func<T, T, bool>)(object)(Func<sbyte, sbyte, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(ushort))
        {
            return (Func<T, T, bool>)(object)(Func<ushort, ushort, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(uint))
        {
            return (Func<T, T, bool>)(object)(Func<uint, uint, bool>)(static (a, b) => a <= b);
        }

        return typeof(T) == typeof(ulong)
            ? (Func<T, T, bool>)(object)(Func<ulong, ulong, bool>)(static (a, b) => a <= b)
            : null;
    }
}
