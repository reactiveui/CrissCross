// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Keeps pages by type for reuse on later visits.</summary>
internal sealed class NavigationCache
{
    /// <summary>The kept page of each page type.</summary>
    private readonly Dictionary<Type, object> _entries = [];

    /// <summary>Returns a cached page or creates one using the supplied factory.</summary>
    /// <param name="entryType">The page type used as the key, or null to skip the lookup and factory.</param>
    /// <param name="cacheMode">The caching policy. Disabled mode calls the factory without caching the result.</param>
    /// <param name="generate">The factory invoked when the cache is disabled or has no entry for the type.</param>
    /// <returns>The cached or newly created page. Null means no type was supplied or the factory returned null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal object? Remember(Type? entryType, NavigationCacheMode cacheMode, Func<object?> generate) =>
        NavigationPages.Remember(_entries, entryType, cacheMode != NavigationCacheMode.Disabled, generate);
}
