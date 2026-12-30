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

/// <summary>Describes a GIF plain text grid and the text to draw in it.</summary>
internal sealed record GifPlainTextExtension : IGifExtension
{
    /// <summary>The extension label that marks a GIF plain text block.</summary>
    internal const int ExtensionLabel = 0x01;

    /// <summary>The plain text extension block size.</summary>
    private const int PlainTextBlockSize = 12;

    /// <summary>The full plain text extension byte count.</summary>
    private const int PlainTextByteCount = PlainTextBlockSize + 1;

    /// <summary>The left offset.</summary>
    private const int LeftOffset = 1;

    /// <summary>The top offset.</summary>
    private const int TopOffset = 3;

    /// <summary>The width offset.</summary>
    private const int WidthOffset = 5;

    /// <summary>The height offset.</summary>
    private const int HeightOffset = 7;

    /// <summary>The cell width offset.</summary>
    private const int CellWidthOffset = 9;

    /// <summary>The cell height offset.</summary>
    private const int CellHeightOffset = 10;

    /// <summary>The foreground color index offset.</summary>
    private const int ForegroundColorIndexOffset = 11;

    /// <summary>The background color index offset.</summary>
    private const int BackgroundColorIndexOffset = 12;

    /// <inheritdoc/>
    public GifBlockKind Kind => GifBlockKind.GraphicRendering;

    /// <summary>Gets the size of the fixed fields, which must be 12 bytes.</summary>
    internal required int BlockSize { get; init; }

    /// <summary>Gets the left edge of the text grid in pixels from the left edge of the canvas.</summary>
    internal required int Left { get; init; }

    /// <summary>Gets the top edge of the text grid in pixels from the top of the canvas.</summary>
    internal required int Top { get; init; }

    /// <summary>Gets the width of the text grid in pixels.</summary>
    internal required int Width { get; init; }

    /// <summary>Gets the height of the text grid in pixels.</summary>
    internal required int Height { get; init; }

    /// <summary>Gets the width of one character cell in pixels.</summary>
    internal required int CellWidth { get; init; }

    /// <summary>Gets the height of one character cell in pixels.</summary>
    internal required int CellHeight { get; init; }

    /// <summary>Gets the shared palette index of the text color.</summary>
    internal required int ForegroundColorIndex { get; init; }

    /// <summary>Gets the shared palette index of the text grid's background color.</summary>
    internal required int BackgroundColorIndex { get; init; }

    /// <summary>Gets the decoded text.</summary>
    internal required string Text { get; init; }

    /// <summary>Gets a read-only copy of the control extensions that apply to the text.</summary>
    internal required IList<IGifExtension> Extensions { get; init; }

    /// <summary>Reads the grid, text and control settings for a plain text extension.</summary>
    /// <param name="stream">The GIF stream positioned just after the plain text extension label.</param>
    /// <param name="controlExtensions">The control extensions collected for this rendering block.</param>
    /// <returns>A task that yields the decoded text extension.</returns>
    /// <exception cref="InvalidBlockSizeException">The extension's fixed fields do not occupy 12 bytes.</exception>
    internal static async Task<GifPlainTextExtension> ReadAsync(
        Stream stream,
        IEnumerable<IGifExtension> controlExtensions)
    {
        // Note: at this point, the label (0x01) has already been read
        var bytes = new byte[PlainTextByteCount];
        await stream.ReadAllAsync(bytes, 0, bytes.Length).ConfigureAwait(false);

        int blockSize = bytes[0];
        if (blockSize != PlainTextBlockSize)
        {
            throw GifHelpers.InvalidBlockSizeException("Plain Text Extension", PlainTextBlockSize, blockSize);
        }

        var dataBytes = await GifHelpers.ReadDataBlocksAsync(stream).ConfigureAwait(false);
        return new()
        {
            BlockSize = blockSize,
            Left = BitConverter.ToUInt16(bytes, LeftOffset),
            Top = BitConverter.ToUInt16(bytes, TopOffset),
            Width = BitConverter.ToUInt16(bytes, WidthOffset),
            Height = BitConverter.ToUInt16(bytes, HeightOffset),
            CellWidth = bytes[CellWidthOffset],
            CellHeight = bytes[CellHeightOffset],
            ForegroundColorIndex = bytes[ForegroundColorIndexOffset],
            BackgroundColorIndex = bytes[BackgroundColorIndexOffset],
            Text = GifHelpers.GetString(dataBytes),
            Extensions = new List<IGifExtension>(controlExtensions).AsReadOnly(),
        };
    }
}
