// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The part of a document that one presenter lays out, made of whole paragraphs.</summary>
/// <param name="First">The index of the first segment.</param>
/// <param name="Count">The number of segments.</param>
/// <param name="Start">The document offset where the window starts.</param>
/// <param name="End">The document offset where the next paragraph after the window starts, or <see cref="int.MaxValue"/> for the end of the document.</param>
/// <param name="Top">The height of everything above the window when the whole document is laid out.</param>
/// <param name="SeparateParagraphs">Whether the whole document mixes alignments, so that each paragraph is laid out on its own.</param>
internal readonly record struct SegmentWindow(int First, int Count, int Start, int End, double Top, bool SeparateParagraphs)
{
    /// <summary>Determines whether a document offset is laid out in this window.</summary>
    /// <param name="offset">The document offset.</param>
    /// <returns>Whether the offset is in the window.</returns>
    internal bool Covers(int offset) => offset >= Start && offset < End;
}
