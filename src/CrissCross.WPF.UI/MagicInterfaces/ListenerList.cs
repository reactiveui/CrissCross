// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The handlers of the things that listen, in the order they started to. The oldest one answers.</summary>
/// <typeparam name="T">The type of handler.</typeparam>
internal sealed class ListenerList<T>
    where T : class
{
    /// <summary>The handlers with what registered each, oldest first.</summary>
    private readonly List<ListenerEntry<T>> _entries = [];

    /// <summary>Gets the handler that answers, or <see langword="null"/> if nothing listens.</summary>
    internal T? Current => _entries.Count == 0 ? null : _entries[0].Handler;

    /// <summary>Adds a handler, unless its owner already has one.</summary>
    /// <param name="owner">What registers the handler.</param>
    /// <param name="handler">The handler.</param>
    /// <returns>True if the handler was added.</returns>
    internal bool Add(object owner, T handler)
    {
        if (Find(owner) >= 0)
        {
            return false;
        }

        _entries.Add(new(owner, handler));
        return true;
    }

    /// <summary>Removes the handler of an owner, if it has one.</summary>
    /// <param name="owner">What registered the handler.</param>
    internal void Remove(object owner)
    {
        var index = Find(owner);
        if (index < 0)
        {
            return;
        }

        _entries.RemoveAt(index);
    }

    /// <summary>Finds the handler of an owner.</summary>
    /// <param name="owner">What registered the handler.</param>
    /// <returns>Its position, or -1.</returns>
    private int Find(object owner)
    {
        for (var index = 0; index < _entries.Count; index++)
        {
            if (ReferenceEquals(_entries[index].Owner, owner))
            {
                return index;
            }
        }

        return -1;
    }
}
