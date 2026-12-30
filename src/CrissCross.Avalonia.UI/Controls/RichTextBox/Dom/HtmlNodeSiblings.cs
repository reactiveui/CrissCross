// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// The nodes, or the elements, that one node holds. It reads the document as it is walked, and the node it gives may be taken out
/// while it is being looked at.
/// </summary>
/// <param name="First">The first node.</param>
/// <param name="ElementsOnly">Whether to give only elements.</param>
internal readonly record struct HtmlNodeSiblings(HtmlNode? First, bool ElementsOnly) : IReadOnlyCollection<HtmlNode>
{
    /// <summary>Gets the number of nodes. Counting walks them.</summary>
    public int Count
    {
        get
        {
            var count = 0;
            foreach (var unused in this)
            {
                count++;
            }

            return count;
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<HtmlNode> GetEnumerator() => new Enumerator(First, ElementsOnly);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Walks the nodes.</summary>
    /// <param name="first">The first node.</param>
    /// <param name="elementsOnly">Whether to give only elements.</param>
    private sealed class Enumerator(HtmlNode? first, bool elementsOnly) : IEnumerator<HtmlNode>
    {
        /// <summary>The node that is given next.</summary>
        private HtmlNode? _next = first;

        /// <summary>The node that was given.</summary>
        private HtmlNode? _current;

        /// <inheritdoc/>
        public HtmlNode Current => _current!;

        /// <inheritdoc/>
        object IEnumerator.Current => Current;

        /// <inheritdoc/>
        public bool MoveNext()
        {
            while (_next is { } node)
            {
                _next = node.NextSibling;
                if (elementsOnly && !node.IsElement)
                {
                    continue;
                }

                _current = node;
                return true;
            }

            _current = null;
            return false;
        }

        /// <inheritdoc/>
        public void Reset() => throw new NotSupportedException();

        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
