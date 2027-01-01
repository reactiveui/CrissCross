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
internal readonly record struct HtmlNodeSiblings(HtmlNode? First, bool ElementsOnly) : IReadOnlyCollection<HtmlNode>, IHtmlNodeRun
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
    public Enumerator GetEnumerator() => new(First, ElementsOnly);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator<HtmlNode> IEnumerable<HtmlNode>.GetEnumerator() => GetEnumerator();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => new Enumerator(First, ElementsOnly);

    /// <summary>Walks the nodes. It is a struct, so that a <see langword="foreach"/> over the nodes allocates nothing.</summary>
    internal record struct Enumerator : IEnumerator<HtmlNode>
    {
        /// <summary>Whether to give only elements.</summary>
        private readonly bool _elementsOnly;

        /// <summary>Where the walk is.</summary>
        private Walk _walk;

        /// <summary>Initializes a new instance of the <see cref="Enumerator"/> struct.</summary>
        /// <param name="first">The first node.</param>
        /// <param name="elementsOnly">Whether to give only elements.</param>
        internal Enumerator(HtmlNode? first, bool elementsOnly)
        {
            _elementsOnly = elementsOnly;
            _walk = new(first, null);
        }

        /// <inheritdoc/>
        public readonly HtmlNode Current => _walk.Current!;

        /// <inheritdoc/>
        readonly object IEnumerator.Current => Current;

        /// <inheritdoc/>
        public bool MoveNext()
        {
            // The node after is read before a node is given, so the walk goes on when the node it gave is taken out.
            var next = _walk.Next;
            while (next is { } node)
            {
                next = node.NextSibling;
                if (_elementsOnly && !node.IsElement)
                {
                    continue;
                }

                _walk = new(next, node);
                return true;
            }

            _walk = default;
            return false;
        }

        /// <inheritdoc/>
        public readonly void Reset() => throw new NotSupportedException();

        /// <inheritdoc/>
        public readonly void Dispose()
        {
        }

        /// <summary>The place of a walk.</summary>
        /// <param name="Next">The node that is given next.</param>
        /// <param name="Current">The node that was given.</param>
        private readonly record struct Walk(HtmlNode? Next, HtmlNode? Current);
    }
}
