// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps the journal and the breadcrumb paths saved for later visits within a limit.</summary>
internal static class NavigationHistory
{
    /// <summary>Drops the oldest journal entries over a limit, never the current one, and moves the index with them.</summary>
    /// <typeparam name="T">The type of an entry.</typeparam>
    /// <param name="journal">The entries, oldest first.</param>
    /// <param name="currentIndex">The index of the current entry, or -1.</param>
    /// <param name="maxEntries">The most entries to keep. It must be positive.</param>
    internal static void TrimJournal<T>(List<T> journal, ref int currentIndex, int maxEntries)
    {
        var excess = Math.Min(journal.Count - maxEntries, currentIndex);
        if (excess <= 0)
        {
            return;
        }

        journal.RemoveRange(0, excess);
        currentIndex -= excess;
    }

    /// <summary>Drops the entries that lead nowhere, never the current one, and moves the index with them.</summary>
    /// <typeparam name="T">The type of an entry.</typeparam>
    /// <param name="journal">The entries, oldest first.</param>
    /// <param name="currentIndex">The index of the current entry, or -1.</param>
    /// <param name="leadsSomewhere">Whether an entry can still be opened.</param>
    internal static void Prune<T>(List<T> journal, ref int currentIndex, Predicate<T> leadsSomewhere)
    {
        for (var i = journal.Count - 1; i >= 0; i--)
        {
            if (i == currentIndex || leadsSomewhere(journal[i]))
            {
                continue;
            }

            journal.RemoveAt(i);
            if (i < currentIndex)
            {
                currentIndex--;
            }
        }
    }

    /// <summary>Saves a path, dropping the oldest ones when the destination already holds the limit.</summary>
    /// <typeparam name="T">The type of the entries on a path.</typeparam>
    /// <param name="saved">The paths saved for one destination, oldest first.</param>
    /// <param name="path">The path to save.</param>
    /// <param name="maxSaved">The most paths to keep. It must be positive.</param>
    internal static void Save<T>(List<T> saved, T path, int maxSaved)
    {
        if (saved.Count >= maxSaved)
        {
            saved.RemoveRange(0, saved.Count - maxSaved + 1);
        }

        saved.Add(path);
    }
}
