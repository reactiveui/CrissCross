// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Adds to a queue of waiting messages that keeps only the newest ones.</summary>
internal static class BoundedQueue
{
    /// <summary>Adds an item, first dropping the oldest ones so that no more than the maximum wait.</summary>
    /// <typeparam name="T">The type of the items.</typeparam>
    /// <param name="queue">The waiting items.</param>
    /// <param name="item">The new item.</param>
    /// <param name="maximum">The most items that may wait, at least one.</param>
    internal static void Enqueue<T>(Queue<T> queue, T item, int maximum)
    {
        while (queue.Count >= maximum)
        {
            _ = queue.Dequeue();
        }

        queue.Enqueue(item);
    }
}
