// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the properties shared by controls and other objects.</summary>
/// <remarks>WPF objects belong to one thread: <see cref="WpfUiTestExecutor"/> runs the test on it, and every sample stays there.</remarks>
internal static class UiProperty
{
    /// <summary>The samples of each property. Building controls is slow, so this is below the default.</summary>
    private const int Iterations = 25;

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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<bool> Agrees<TOwner, TValue>(Func<TOwner> create, DependencyProperty property, Func<TOwner, TValue> get)
        where TOwner : DependencyObject
    {
        var owner = create();
        return Task.FromResult(Equals(get(owner), owner.GetValue(property)));
    }

    /// <summary>Checks a condition for generated values against one object.</summary>
    /// <typeparam name="TOwner">The object type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="values">Generates the values.</param>
    /// <param name="holds">The condition.</param>
    /// <returns>True when the condition holds for every value; a failure throws.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<bool> Sample<TOwner, TValue>(Func<TOwner> create, Gen<TValue> values, Func<TOwner, TValue, bool> holds)
    {
        var owner = create();
        values.Sample(value => holds(owner, value), iter: Iterations, threads: 1);
        return Task.FromResult(true);
    }
}
