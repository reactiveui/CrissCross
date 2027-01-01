// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Walks the entries of a menu and its footer menu, each with its descendants.</summary>
internal static class MenuTree
{
    /// <summary>Lists every entry of the wanted type, each before its descendants, with the main menu first.</summary>
    /// <typeparam name="T">The entry type. Other values are skipped with anything below them.</typeparam>
    /// <param name="menu">The main menu, or <see langword="null"/> for none.</param>
    /// <param name="footer">The footer menu, or <see langword="null"/> for none.</param>
    /// <param name="childrenOf">Gets the entries below an entry, or <see langword="null"/> for none.</param>
    /// <returns>The entries.</returns>
    internal static IEnumerable<T> Walk<T>(IEnumerable? menu, IEnumerable? footer, Func<T, IEnumerable?> childrenOf)
        where T : class
    {
        foreach (var item in WalkOne(menu, childrenOf))
        {
            yield return item;
        }

        foreach (var item in WalkOne(footer, childrenOf))
        {
            yield return item;
        }
    }

    /// <summary>Lists the entries of one menu and their descendants.</summary>
    /// <typeparam name="T">The entry type.</typeparam>
    /// <param name="menu">The menu, or <see langword="null"/> for none.</param>
    /// <param name="childrenOf">Gets the entries below an entry.</param>
    /// <returns>The entries. Most entries have nothing below them, and an empty menu costs no iterator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IEnumerable<T> WalkOne<T>(IEnumerable? menu, Func<T, IEnumerable?> childrenOf)
        where T : class =>
        menu is null or ICollection { Count: 0 } ? [] : WalkEntries(menu, childrenOf);

    /// <summary>Lists the entries of a menu that may have some, and their descendants.</summary>
    /// <typeparam name="T">The entry type.</typeparam>
    /// <param name="menu">The menu.</param>
    /// <param name="childrenOf">Gets the entries below an entry.</param>
    /// <returns>The entries.</returns>
    private static IEnumerable<T> WalkEntries<T>(IEnumerable menu, Func<T, IEnumerable?> childrenOf)
        where T : class
    {
        foreach (var candidate in menu)
        {
            if (candidate is not T item)
            {
                continue;
            }

            yield return item;
            foreach (var descendant in WalkOne(childrenOf(item), childrenOf))
            {
                yield return descendant;
            }
        }
    }
}
