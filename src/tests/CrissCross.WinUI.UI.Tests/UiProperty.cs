// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Runs the properties shared by controls and other objects on the WinUI application thread.</summary>
/// <remarks>WinUI objects belong to one thread, so every sample runs on the application thread.</remarks>
internal static class UiProperty
{
    /// <summary>The samples of each property. Building controls is slow, so this is below the default.</summary>
    private const int Iterations = 25;

    /// <summary>The number of values for a property that creates a window each time.</summary>
    private const int WindowIterations = 3;

    /// <summary>Checks every written value is read back through the property and its dependency property.</summary>
    /// <typeparam name="TOwner">The type that declares the property.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="property">The dependency property.</param>
    /// <param name="values">Generates the values to write.</param>
    /// <param name="set">Writes the property.</param>
    /// <param name="get">Reads the property.</param>
    /// <returns>True when the property holds; a failure throws.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<bool> RoundTrips<TOwner, TValue>(
        Func<TOwner> create,
        DependencyProperty property,
        Gen<TValue> values,
        Action<TOwner, TValue> set,
        Func<TOwner, TValue> get)
        where TOwner : DependencyObject =>
        Sample(create, values, (owner, value) =>
        {
            set(owner, value);
            return EqualityComparer<TValue>.Default.Equals(get(owner), value) && Equals(owner.GetValue(property), (object?)value);
        });

    /// <summary>Checks every written value is read back.</summary>
    /// <typeparam name="TOwner">The type that declares the property.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="values">Generates the values to write.</param>
    /// <param name="set">Writes the property.</param>
    /// <param name="get">Reads the property.</param>
    /// <returns>True when the property holds; a failure throws.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<bool> Keeps<TOwner, TValue>(
        Func<TOwner> create,
        Gen<TValue> values,
        Action<TOwner, TValue> set,
        Func<TOwner, TValue> get) =>
        Sample(create, values, (owner, value) =>
        {
            set(owner, value);
            return EqualityComparer<TValue>.Default.Equals(get(owner), value);
        });

    /// <summary>Checks a property of a new object reads the same as its dependency property.</summary>
    /// <typeparam name="TOwner">The type that declares the property.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="property">The dependency property.</param>
    /// <param name="get">Reads the property.</param>
    /// <returns>True when both readings match.</returns>
    internal static Task<bool> Agrees<TOwner, TValue>(Func<TOwner> create, DependencyProperty property, Func<TOwner, TValue> get)
        where TOwner : DependencyObject
    {
        var owner = create();
        try
    {
            return Task.FromResult(Equals(get(owner), owner.GetValue(property)));
        }
        finally
    {
            Release(owner);
        }
        }

    /// <summary>Checks a condition for generated values against one object.</summary>
    /// <typeparam name="TOwner">The object type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="values">Generates the values.</param>
    /// <param name="holds">The condition.</param>
    /// <returns>True when the condition holds for every value; a failure throws.</returns>
    internal static Task<bool> Sample<TOwner, TValue>(Func<TOwner> create, Gen<TValue> values, Func<TOwner, TValue, bool> holds)
    {
        var owner = create();
        try
    {
            values.Sample(value => holds(owner, value), iter: Iterations, threads: 1);
            return Task.FromResult(true);
        }
        finally
    {
            Release(owner);
        }
        }

    /// <summary>Checks a property that creates a window for every value, over few values.</summary>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    /// <param name="values">Draws the values.</param>
    /// <param name="holds">Whether the property holds for a value.</param>
    /// <returns>True once every value holds.</returns>
    /// <remarks>WinUI keeps GDI objects for every window that drew over its title bar, even after it closes, and a
    /// process that reaches the limit of Windows dies.</remarks>
    internal static Task<bool> SampleWindows<TValue>(Gen<TValue> values, Func<TValue, bool> holds)
    {
        values.Sample(holds, iter: WindowIterations, threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Checks an asynchronous condition for generated values, one after another on the calling thread.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="values">Generates the values.</param>
    /// <param name="iterations">How many values to draw.</param>
    /// <param name="holds">The condition.</param>
    /// <returns>True when the condition holds for every value.</returns>
    /// <exception cref="InvalidOperationException">The condition does not hold for a value.</exception>
    /// <remarks><c>Gen.SampleAsync</c> calls its condition on the thread pool, which cannot touch WinUI objects.</remarks>
    internal static async Task<bool> EachAsync<TValue>(Gen<TValue> values, int iterations, Func<TValue, Task<bool>> holds)
    {
        List<TValue> drawn = [];
        values.Sample(drawn.Add, iter: iterations, threads: 1);
        foreach (var value in drawn)
        {
            if (!await holds(value))
            {
                throw new InvalidOperationException($"The property does not hold for {value}.");
            }
        }

        return true;
    }

    /// <summary>Closes an owner that is a window. An open window keeps its native handles until the run ends.</summary>
    /// <param name="owner">The object a test made.</param>
    private static void Release(object? owner)
    {
        if (owner is not Window window)
        {
            return;
        }

        window.Close();
    }
}
