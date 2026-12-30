// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The simplest journal there is: a list and a position, forgetting the oldest entry over a limit.</summary>
/// <param name="limit">The most entries kept.</param>
[DebuggerDisplay("ForgetfulJournal: {Position} of {Count}")]
internal sealed class ForgetfulJournal(int limit)
{
    /// <summary>The visited pages, oldest first.</summary>
    private readonly List<int> _pages = [];

    /// <summary>Gets the index of the current entry, or -1.</summary>
    internal int Position { get; private set; } = -1;

    /// <summary>Gets the number of entries.</summary>
    internal int Count => _pages.Count;

    /// <summary>Gets the current page.</summary>
    internal int Current => _pages[Position];

    /// <summary>Gets a value indicating whether there is an earlier entry.</summary>
    internal bool CanGoBack => Position > 0;

    /// <summary>Gets a value indicating whether there is a later entry.</summary>
    internal bool CanGoForward => Position >= 0 && Position < _pages.Count - 1;

    /// <summary>Records a visit, dropping what was ahead.</summary>
    /// <param name="page">The page.</param>
    internal void Visit(int page)
    {
        _pages.RemoveRange(Position + 1, _pages.Count - Position - 1);
        _pages.Add(page);
        _pages.RemoveRange(0, Math.Max(_pages.Count - limit, 0));
        Position = _pages.Count - 1;
    }

    /// <summary>Moves to the earlier entry.</summary>
    /// <returns>False when there is none.</returns>
    internal bool Back()
    {
        if (!CanGoBack)
        {
            return false;
        }

        Position--;
        return true;
    }

    /// <summary>Moves to the later entry.</summary>
    /// <returns>False when there is none.</returns>
    internal bool Forward()
    {
        if (!CanGoForward)
        {
            return false;
        }

        Position++;
        return true;
    }

    /// <summary>Forgets everything.</summary>
    internal void Clear()
    {
        _pages.Clear();
        Position = -1;
    }
}
