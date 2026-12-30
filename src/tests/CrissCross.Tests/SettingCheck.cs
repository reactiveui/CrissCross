// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks that the settings of an object keep their values and leave each other alone.</summary>
internal static class SettingCheck
{
    /// <summary>The inputs to draw. Each one builds an object, which is slow for controls.</summary>
    private const int DefaultIterations = 200;

    /// <summary>Describes a setting that is written on the object itself.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <typeparam name="TValue">The type of the setting.</typeparam>
    /// <param name="name">The name of the setting, shown when a check fails.</param>
    /// <param name="values">The valid values.</param>
    /// <param name="write">Writes the setting.</param>
    /// <param name="read">Reads the setting.</param>
    /// <returns>The setting with a generated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<Setting<T>> Of<T, TValue>(string name, Gen<TValue> values, Action<T, TValue> write, Func<T, TValue> read) =>
        With(
            name,
            values,
            (owner, value) =>
            {
                write(owner, value);
                return owner;
            },
            read);

    /// <summary>Describes a setting that is written by making a changed copy.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <typeparam name="TValue">The type of the setting.</typeparam>
    /// <param name="name">The name of the setting, shown when a check fails.</param>
    /// <param name="values">The valid values.</param>
    /// <param name="write">Makes the copy.</param>
    /// <param name="read">Reads the setting.</param>
    /// <returns>The setting with a generated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<Setting<T>> With<T, TValue>(string name, Gen<TValue> values, Func<T, TValue, T> write, Func<T, TValue> read) =>
        values.Select(value => new Setting<T>(
            name,
            $"{value}",
            owner => write(owner, value),
            owner => EqualityComparer<TValue>.Default.Equals(read(owner), value)));

    /// <summary>Writes two settings to a new object and checks that both keep their values.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="settings">The settings.</param>
    /// <returns>The number of inputs checked, so a test can assert that the rule ran.</returns>
    internal static long Holds<T>(Func<T> create, params Gen<Setting<T>>[] settings)
    {
        long count = 0;
        var setting = Gen.OneOf(settings);
        Gen.Select(setting, setting, Drawn.Of).Sample(
            pair =>
            {
                count++;
                var (first, second) = pair;
                var owner = second.Write(first.Write(create()));
                return second.Holds(owner) && (first.Name == second.Name || first.Holds(owner));
            },
            iter: Math.Max(DefaultIterations, settings.Length * settings.Length),
            threads: 1);
        return count;
    }

    /// <summary>Checks that each value is refused as out of range.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <typeparam name="TValue">The type of the setting.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="values">Values outside the valid range.</param>
    /// <param name="write">Writes the setting.</param>
    /// <returns>The number of inputs checked.</returns>
    internal static long Refuses<T, TValue>(Func<T> create, Gen<TValue> values, Action<T, TValue> write)
    {
        long count = 0;
        values.Sample(
            value =>
            {
                count++;
                try
                {
                    write(create(), value);
                    return false;
                }
                catch (ArgumentException)
                {
                    return true;
                }
            },
            iter: DefaultIterations,
            threads: 1);
        return count;
    }

    /// <summary>Checks that any value is brought to the nearest valid one.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <typeparam name="TValue">The type of the setting.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="values">Values inside and outside the valid range.</param>
    /// <param name="write">Writes the setting.</param>
    /// <param name="read">Reads the setting.</param>
    /// <param name="nearest">Gives the nearest valid value.</param>
    /// <returns>The number of inputs checked.</returns>
    internal static long Clamps<T, TValue>(Func<T> create, Gen<TValue> values, Action<T, TValue> write, Func<T, TValue> read, Func<TValue, TValue> nearest)
    {
        long count = 0;
        values.Sample(
            value =>
            {
                count++;
                var owner = create();
                write(owner, value);
                return EqualityComparer<TValue>.Default.Equals(read(owner), nearest(value));
            },
            iter: DefaultIterations,
            threads: 1);
        return count;
    }

    /// <summary>One setting with the value to write.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="Name">The name of the setting.</param>
    /// <param name="Value">The value as text, for a failure message.</param>
    /// <param name="Write">Writes the value and returns the object to go on with.</param>
    /// <param name="Holds">Whether an object has the value.</param>
    internal sealed record Setting<T>(string Name, string Value, Func<T, T> Write, Func<T, bool> Holds)
    {
        /// <inheritdoc/>
        public override string ToString() => $"{Name} = {Value}";
    }
}
