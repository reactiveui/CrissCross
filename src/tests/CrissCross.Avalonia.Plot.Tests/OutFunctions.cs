// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Gets the values the numeric conversions hand out, so a test can use them in one expression.</summary>
internal static class OutFunctions
{
    /// <summary>Gets the function that adds.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function.</returns>
    internal static Func<T, T, T> Add<T>()
    {
        NumericConversion.CreateAddFunction(out Func<T, T, T> function);
        return function;
    }

    /// <summary>Gets the function that multiplies.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function.</returns>
    internal static Func<T, T, T> Mult<T>()
    {
        NumericConversion.CreateMultFunction(out Func<T, T, T> function);
        return function;
    }

    /// <summary>Gets the function that subtracts.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function.</returns>
    internal static Func<T, T, T> Subtract<T>()
    {
        NumericConversion.CreateSubtractFunction(out Func<T, T, T> function);
        return function;
    }

    /// <summary>Gets the function that compares.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The function.</returns>
    internal static Func<T, T, bool> LessThanOrEqual<T>()
    {
        NumericConversion.CreateLessThanOrEqualFunction(out Func<T, T, bool> function);
        return function;
    }

    /// <summary>Gets a number as another type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The number.</param>
    /// <returns>The converted value.</returns>
    internal static T Typed<T>(double value)
    {
        NumericConversion.DoubleToGeneric(value, out T converted);
        return converted;
    }
}
