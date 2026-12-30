// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A fixed group of element names, tested without a search.</summary>
internal readonly record struct HtmlTagSet
{
    /// <summary>A bit for each name in the group.</summary>
    private readonly UInt128 _bits;

    /// <summary>Initializes a new instance of the <see cref="HtmlTagSet"/> struct.</summary>
    /// <param name="tags">The names.</param>
    internal HtmlTagSet(params ReadOnlySpan<HtmlTag> tags)
    {
        foreach (var tag in tags)
        {
            _bits |= UInt128.One << (int)tag;
        }
    }

    /// <summary>Determines whether a name is in the group.</summary>
    /// <param name="tag">The name.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal bool Contains(HtmlTag tag) => (_bits & (UInt128.One << (int)tag)) != UInt128.Zero;
}
