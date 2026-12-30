// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Holds the accessors that the CrissCross source generator registers when an assembly loads.</summary>
/// <remarks>The settings tracker saves nothing by attribute for a type that neither is registered here nor derives from one that is.</remarks>
public static class TrackedTypeRegistry
{
    /// <summary>Guards the registered types.</summary>
    private static readonly Lock _gate = new();

    /// <summary>The accessors by type.</summary>
    private static readonly Dictionary<Type, TrackedTypeAccessors> _accessors = [];

    /// <summary>Registers a type's accessors, replacing any it already has.</summary>
    /// <param name="type">The type they apply to, which derived types without accessors of their own also use.</param>
    /// <param name="accessors">The accessors.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static void Register(Type type, TrackedTypeAccessors accessors)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);
        ArgumentExceptionHelper.ThrowIfNull(accessors);
        lock (_gate)
        {
            _accessors[type] = accessors;
        }
    }

    /// <summary>Finds a type's accessors.</summary>
    /// <param name="type">The exact type.</param>
    /// <param name="accessors">The accessors, if the type is registered.</param>
    /// <returns>Whether the type is registered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    public static bool TryGet(Type type, [NotNullWhen(true)] out TrackedTypeAccessors? accessors)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);
        lock (_gate)
        {
            return _accessors.TryGetValue(type, out accessors);
        }
    }

    /// <summary>Finds the accessors of a type, or of its closest base type that has some.</summary>
    /// <param name="type">The type to look for first.</param>
    /// <param name="inheritedFrom">A base type whose accessors the caller already has, so the search stops before it, or <see langword="null"/>.</param>
    /// <param name="accessors">The accessors, if a type searched is registered.</param>
    /// <returns>Whether any were found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    public static bool TryGetNearest(Type type, Type? inheritedFrom, [NotNullWhen(true)] out TrackedTypeAccessors? accessors)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);
        lock (_gate)
        {
            for (var current = type; current is not null && current != inheritedFrom; current = current.BaseType)
            {
                if (_accessors.TryGetValue(current, out accessors))
                {
                    return true;
                }
            }
        }

        accessors = null;
        return false;
    }
}
