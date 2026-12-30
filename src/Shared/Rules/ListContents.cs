// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;

namespace CrissCross.ControlRules;

/// <summary>Refills a list from a value bound to a property.</summary>
internal static class ListContents
{
    /// <summary>Replaces the contents of a list.</summary>
    /// <param name="target">The list to refill.</param>
    /// <param name="source">
    /// The new contents. Each item of a sequence is added; a string or any other value is added as one item; <see langword="null"/>
    /// leaves the list empty.
    /// </param>
    internal static void Replace(IList target, object? source)
    {
        target.Clear();
        if (source is IEnumerable items and not string)
        {
            foreach (var item in items)
            {
                _ = target.Add(item);
            }
        }
        else if (source is not null)
        {
            _ = target.Add(source);
        }
    }
}
