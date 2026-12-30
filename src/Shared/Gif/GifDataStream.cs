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

/// <summary>Stores the metadata and frame positions needed to replay a GIF.</summary>
internal readonly record struct GifDataStream
{
    /// <summary>Gets the file version and canvas dimensions from the GIF header.</summary>
    internal required GifHeader Header { get; init; }

    /// <summary>Gets the shared palette, or null if the GIF has no global palette.</summary>
    internal GifColor[]? GlobalColorTable { get; init; }

    /// <summary>Gets the read-only list of image frames in their order in the file.</summary>
    internal required IList<GifFrame> Frames { get; init; }

    /// <summary>Gets the read-only list of file-level extensions, such as comments and application metadata.</summary>
    internal required IList<IGifExtension> Extensions { get; init; }

    /// <summary>Gets the loop count. Zero means repeat indefinitely and the fallback count is one.</summary>
    internal required ushort RepeatCount { get; init; }

    /// <summary>Reads the GIF header, palettes, extensions, and frame locations without decoding the pixels.</summary>
    /// <param name="stream">The readable, seekable stream positioned at the GIF signature.</param>
    /// <returns>A task that supplies the GIF metadata used for playback.</returns>
    /// <remarks>If an unknown block appears after at least one frame, the decoder treats it as the end of the GIF.</remarks>
    internal static async Task<GifDataStream> ReadAsync(Stream stream)
    {
        var header = await GifHeader.ReadAsync(stream).ConfigureAwait(false);
        var screen = header.LogicalScreenDescriptor;
        var globalColorTable = screen.HasGlobalColorTable
            ? await GifHelpers.ReadColorTableAsync(stream, screen.GlobalColorTableSize).ConfigureAwait(false)
            : null;

        var frames = new List<GifFrame>();
        var controlExtensions = new List<IGifExtension>();
        var specialExtensions = new List<IGifExtension>();
        var isEnded = false;
        while (!isEnded)
        {
            try
            {
                var block = await GifBlock.ReadAsync(stream, controlExtensions).ConfigureAwait(false);

                if (block.Kind == GifBlockKind.GraphicRendering)
                {
                    controlExtensions = [];
                }

                if (block is GifFrame frame)
                {
                    frames.Add(frame);
                }
                else if (block is IGifExtension { Kind: GifBlockKind.Control } control)
                {
                    controlExtensions.Add(control);
                }
                else if (block is IGifExtension { Kind: GifBlockKind.SpecialPurpose } special)
                {
                    specialExtensions.Add(special);
                }
                else
                {
                    isEnded = block is GifTrailer;
                }
            }
            catch (Exception exception) when (frames.Count > 0 && IsRecoverable(exception))
            {
                // Follow the same approach as Firefox:
                // if the file ends early or extraneous data appears between blocks, treat the stream as terminated.
                // https://dxr.mozilla.org/firefox/source/modules/libpr0n/decoders/gif/nsGIFDecoder2.cpp#894-909
                isEnded = true;
            }
        }

        return new()
        {
            Header = header,
            GlobalColorTable = globalColorTable,
            Frames = frames.AsReadOnly(),
            Extensions = specialExtensions.AsReadOnly(),
            RepeatCount = FindRepeatCount(specialExtensions),
        };
    }

    /// <summary>Checks whether a failure after the first frame only ends the animation early.</summary>
    /// <param name="exception">The failure.</param>
    /// <returns><see langword="true"/> for unknown data between blocks and for a file that ends early.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool IsRecoverable(Exception exception) =>
        exception is UnknownBlockTypeException or UnknownExtensionTypeException or EndOfStreamException;

    /// <summary>Reads the loop count from the first Netscape application extension.</summary>
    /// <param name="extensions">The file-level extensions.</param>
    /// <returns>The loop count, or one when the file has no Netscape extension.</returns>
    private static ushort FindRepeatCount(List<IGifExtension> extensions)
    {
        foreach (var extension in extensions)
        {
            if (extension is GifApplicationExtension candidate && GifHelpers.IsNetscapeExtension(candidate))
            {
                return GifHelpers.GetRepeatCount(candidate);
            }
        }

        return 1;
    }
}
