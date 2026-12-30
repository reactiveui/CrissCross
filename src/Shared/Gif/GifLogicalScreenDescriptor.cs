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

/// <summary>Describes the GIF canvas and its shared palette.</summary>
internal sealed record GifLogicalScreenDescriptor : IGifRect
{
    /// <summary>The logical screen descriptor byte count.</summary>
    private const int DescriptorByteCount = 7;

    /// <summary>The height offset.</summary>
    private const int HeightOffset = 2;

    /// <summary>The packed fields offset.</summary>
    private const int PackedFieldsOffset = 4;

    /// <summary>The background color index offset.</summary>
    private const int BackgroundColorIndexOffset = 5;

    /// <summary>The pixel aspect ratio offset.</summary>
    private const int PixelAspectRatioOffset = 6;

    /// <summary>The global color table flag mask.</summary>
    private const int GlobalColorTableFlagMask = 0x80;

    /// <summary>The color resolution mask.</summary>
    private const int ColorResolutionMask = 0x70;

    /// <summary>The color resolution shift.</summary>
    private const int ColorResolutionShift = 4;

    /// <summary>The global color table sorted flag mask.</summary>
    private const int GlobalColorTableSortedFlagMask = 0x08;

    /// <summary>The global color table size mask.</summary>
    private const int GlobalColorTableSizeMask = 0x07;

    /// <summary>The color table size exponent offset.</summary>
    private const int ColorTableSizeExponentOffset = 1;

    /// <summary>The GIF pixel aspect ratio offset.</summary>
    private const int PixelAspectRatioValueOffset = 15;

    /// <summary>The GIF pixel aspect ratio divisor.</summary>
    private const double PixelAspectRatioDivisor = 64.0;

    /// <summary>Gets the canvas width in pixels.</summary>
    internal required int Width { get; init; }

    /// <summary>Gets the canvas height in pixels.</summary>
    internal required int Height { get; init; }

    /// <summary>Gets a value indicating whether a shared palette follows this descriptor.</summary>
    internal required bool HasGlobalColorTable { get; init; }

    /// <summary>Gets the original color resolution in bits per color channel.</summary>
    internal required int ColorResolution { get; init; }

    /// <summary>Gets a value indicating whether the file marks the shared palette as sorted.</summary>
    internal required bool IsGlobalColorTableSorted { get; init; }

    /// <summary>Gets the encoded number of palette entries. This value only applies if the file has a shared palette.</summary>
    internal required int GlobalColorTableSize { get; init; }

    /// <summary>Gets the index of the background color in the shared palette, if present.</summary>
    internal required int BackgroundColorIndex { get; init; }

    /// <summary>Gets the ratio of pixel width to pixel height, or zero if the file does not specify a ratio.</summary>
    internal required double PixelAspectRatio { get; init; }

    int IGifRect.Left => 0;

    int IGifRect.Top => 0;

    int IGifRect.Width => Width;

    int IGifRect.Height => Height;

    /// <summary>Reads the logical screen descriptor without reading its shared palette.</summary>
    /// <param name="stream">The GIF stream positioned at the first descriptor byte.</param>
    /// <returns>A task that yields the canvas descriptor and its palette settings.</returns>
    internal static async Task<GifLogicalScreenDescriptor> ReadAsync(Stream stream)
    {
        var bytes = new byte[DescriptorByteCount];
        await stream.ReadAllAsync(bytes, 0, bytes.Length).ConfigureAwait(false);

        var packedFields = bytes[PackedFieldsOffset];
        return new()
        {
            Width = BitConverter.ToUInt16(bytes, 0),
            Height = BitConverter.ToUInt16(bytes, HeightOffset),
            HasGlobalColorTable = (packedFields & GlobalColorTableFlagMask) != 0,
            ColorResolution = ((packedFields & ColorResolutionMask) >> ColorResolutionShift) + ColorTableSizeExponentOffset,
            IsGlobalColorTableSorted = (packedFields & GlobalColorTableSortedFlagMask) != 0,
            GlobalColorTableSize = 1 << ((packedFields & GlobalColorTableSizeMask) + ColorTableSizeExponentOffset),
            BackgroundColorIndex = bytes[BackgroundColorIndexOffset],
            PixelAspectRatio = bytes[PixelAspectRatioOffset] == 0
                ? 0.0
                : (PixelAspectRatioValueOffset + bytes[PixelAspectRatioOffset]) / PixelAspectRatioDivisor,
        };
    }
}
