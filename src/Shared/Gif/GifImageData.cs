// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Locates the compressed pixels for a GIF frame and records how to start decoding them.</summary>
/// <param name="CompressedDataStartOffset">The byte offset from the start of the stream to the first compressed data block.</param>
/// <param name="LzwMinimumCodeSize">The minimum code size, in bits, for the GIF's Lempel-Ziv-Welch compression.</param>
internal readonly record struct GifImageData(long CompressedDataStartOffset, byte LzwMinimumCodeSize)
{
    /// <summary>Reads the initial decoder setting and skips the frame's compressed data blocks.</summary>
    /// <param name="stream">The seekable GIF stream positioned at the image data's minimum code size byte.</param>
    /// <returns>A task that supplies the minimum code size and compressed data location.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the minimum code size.</exception>
    internal static async Task<GifImageData> ReadAsync(Stream stream)
    {
        var codeSize = stream.ReadByte();
        if (codeSize < 0)
        {
            throw new EndOfStreamException();
        }

        var start = stream.Position;
        await GifHelpers.ConsumeDataBlocksAsync(stream).ConfigureAwait(false);
        return new(start, (byte)codeSize);
    }
}
