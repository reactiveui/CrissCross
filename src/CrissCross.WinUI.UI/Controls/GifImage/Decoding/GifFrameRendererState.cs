// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
namespace CrissCross.WinUI.UI.Controls.Decoding;
#endif

/// <summary>The values of a <see cref="GifFrameRenderer"/> that change.</summary>
internal readonly record struct GifFrameRendererState
{
    /// <summary>Gets the compressed data of the frame being decoded.</summary>
    internal byte[] Compressed { get; init; }

    /// <summary>Gets the color indexes of the last decoded frame. They are reused for the next frame.</summary>
    internal byte[] Indexes { get; init; }

    /// <summary>Gets the canvas before a frame that asks for its removal.</summary>
    internal byte[]? SavedPixels { get; init; }

    /// <summary>Gets the frame that the canvas shows, or -1 for an empty canvas.</summary>
    internal int ShownFrame { get; init; }
}
