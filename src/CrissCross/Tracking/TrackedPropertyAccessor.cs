// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Reads and writes a saved property without reflection.</summary>
/// <param name="Name">The property name, which is also its storage name.</param>
/// <param name="Type">The property type.</param>
/// <param name="Getter">Reads the property from the object.</param>
/// <param name="Setter">Writes a value that already has the property's type.</param>
/// <param name="HasDefault">Whether the property declares a default, even if that default is null.</param>
/// <param name="DefaultValue">The declared default.</param>
[System.Diagnostics.DebuggerDisplay("TrackedPropertyAccessor: {Name}")]
public sealed record TrackedPropertyAccessor(
    string Name,
    Type Type,
    Func<object, object?> Getter,
    Action<object, object?> Setter,
    bool HasDefault,
    object? DefaultValue)
{
    /// <summary>Describes a property with typed delegates, for code that configures tracking without reflection.</summary>
    /// <typeparam name="TTarget">The type that declares the property.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The property name, which is also its storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <returns>The accessor, with no default.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or white space.</exception>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static TrackedPropertyAccessor Create<TTarget, TProperty>(string name, Func<TTarget, TProperty> getter, Action<TTarget, TProperty> setter)
        where TTarget : class => Create(name, getter, setter, false, default!);

    /// <summary>Describes a property that has a default, for code that configures tracking without reflection.</summary>
    /// <typeparam name="TTarget">The type that declares the property.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The property name, which is also its storage name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="defaultValue">The default, which may be null.</param>
    /// <returns>The accessor.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or white space.</exception>
    /// <exception cref="ArgumentNullException">The name, getter or setter is <see langword="null"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static TrackedPropertyAccessor Create<TTarget, TProperty>(
        string name,
        Func<TTarget, TProperty> getter,
        Action<TTarget, TProperty> setter,
        TProperty defaultValue)
        where TTarget : class => Create(name, getter, setter, true, defaultValue);

    /// <summary>Wraps typed delegates in the untyped ones the tracker calls.</summary>
    /// <typeparam name="TTarget">The type that declares the property.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The property name.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <param name="hasDefault">Whether there is a default.</param>
    /// <param name="defaultValue">The default.</param>
    /// <returns>The accessor.</returns>
    private static TrackedPropertyAccessor Create<TTarget, TProperty>(
        string name,
        Func<TTarget, TProperty> getter,
        Action<TTarget, TProperty> setter,
        bool hasDefault,
        TProperty defaultValue)
        where TTarget : class
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(name);
        ArgumentExceptionHelper.ThrowIfNull(getter);
        ArgumentExceptionHelper.ThrowIfNull(setter);
        return new(
            name,
            typeof(TProperty),
            target => getter((TTarget)target),
            (target, value) => setter((TTarget)target, (TProperty)value!),
            hasDefault,
            hasDefault ? defaultValue : null);
    }
}
