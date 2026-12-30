// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Extensions;

namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Extensions;

namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Extensions;

namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Reads the parts of a GIF stream: images, extensions and the end marker.</summary>
internal static class GifBlock
{
    /// <summary>Reads the next image, extension, or end marker from its starting byte.</summary>
    /// <param name="stream">The GIF stream at the next block's starting byte.</param>
    /// <param name="controlExtensions">The control blocks waiting to be applied to the next image or plain-text block.</param>
    /// <returns>A task that supplies the parsed block.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the block's starting byte can be read.</exception>
    /// <exception cref="UnknownBlockTypeException">The starting byte does not identify a recognized GIF block.</exception>
    internal static async Task<IGifBlock> ReadAsync(Stream stream, IEnumerable<IGifExtension> controlExtensions)
    {
        var blockId = await stream.ReadByteAsync().ConfigureAwait(false);
        if (blockId < 0)
        {
            throw new EndOfStreamException();
        }

        return blockId switch
        {
            GifExtension.ExtensionIntroducer => await GifExtension
                .ReadAsync(stream, controlExtensions)
                .ConfigureAwait(false),
            GifFrame.ImageSeparator => await GifFrame.ReadAsync(stream, controlExtensions).ConfigureAwait(false),
            GifTrailer.TrailerByte => await GifTrailer.ReadAsync().ConfigureAwait(false),
            _ => throw GifHelpers.UnknownBlockTypeException(blockId),
        };
    }
}
