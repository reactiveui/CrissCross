// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks a bindable property and its CLR property are two views of one value.</summary>
internal static class BindablePropertyCheck
{
    /// <summary>Checks a new control has the declared default, and a value written either way is read the other way.</summary>
    /// <typeparam name="TControl">The control type.</typeparam>
    /// <typeparam name="TValue">The property type.</typeparam>
    /// <param name="values">The values to write.</param>
    /// <param name="property">The bindable property.</param>
    /// <param name="read">Reads the CLR property.</param>
    /// <param name="write">Writes the CLR property.</param>
    /// <returns>The number of values checked.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long Holds<TControl, TValue>(Gen<TValue> values, BindableProperty property, Func<TControl, TValue> read, Action<TControl, TValue> write)
        where TControl : BindableObject, new() =>
        Holds(values, property, read, write, control =>
        {
            var objects = EqualityComparer<object?>.Default;
            return objects.Equals(read(control), property.DefaultValue) && objects.Equals(control.GetValue(property), property.DefaultValue);
        });

    /// <summary>Checks the same for a property whose control supplies its own starting value.</summary>
    /// <typeparam name="TControl">The control type.</typeparam>
    /// <typeparam name="TValue">The property type.</typeparam>
    /// <param name="values">The values to write.</param>
    /// <param name="property">The bindable property.</param>
    /// <param name="read">Reads the CLR property.</param>
    /// <param name="write">Writes the CLR property.</param>
    /// <param name="startsCorrectly">Checks the value a new control has.</param>
    /// <returns>The number of values checked.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long Holds<TControl, TValue>(
        Gen<TValue> values,
        BindableProperty property,
        Func<TControl, TValue> read,
        Action<TControl, TValue> write,
        Func<TControl, bool> startsCorrectly)
        where TControl : BindableObject, new() =>
        PropertyCheck.Holds(values, value =>
        {
            var bound = new TControl();
            var started = startsCorrectly(bound);
            bound.SetValue(property, value);
            var assigned = new TControl();
            write(assigned, value);
            return started
                && EqualityComparer<TValue>.Default.Equals(read(bound), value)
                && EqualityComparer<object?>.Default.Equals(assigned.GetValue(property), value);
        });
}
