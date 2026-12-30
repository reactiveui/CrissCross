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

/// <summary>Describes an image frame's position, palette, compressed data, and playback settings.</summary>
internal sealed record GifFrame : IGifBlock
{
    /// <summary>The GIF byte that marks the start of an image frame.</summary>
    internal const int ImageSeparator = 0x2C;

    /// <inheritdoc/>
    public GifBlockKind Kind => GifBlockKind.GraphicRendering;

    /// <summary>Gets the frame position, dimensions, and flags from the image descriptor.</summary>
    internal required GifImageDescriptor Descriptor { get; init; }

    /// <summary>Gets the palette for this frame, or null when it uses the global palette.</summary>
    internal GifColor[]? LocalColorTable { get; init; }

    /// <summary>Gets the read-only list of control extensions attached to this frame.</summary>
    internal required IList<IGifExtension> Extensions { get; init; }

    /// <summary>Gets the location and decoder settings for this frame's compressed pixels.</summary>
    internal required GifImageData ImageData { get; init; }

    /// <summary>Gets the control extension for timing, transparency, and what remains after playback moves on.</summary>
    /// <value>The last applicable graphic control extension, or null if the frame has none.</value>
    internal GifGraphicControlExtension? GraphicControl { get; init; }

    /// <summary>Reads one image frame without decoding its compressed pixel data.</summary>
    /// <param name="stream">The GIF stream positioned just after the image separator.</param>
    /// <param name="controlExtensions">The pending control extensions to attach to this image.</param>
    /// <returns>A task that supplies the frame descriptor, palette information, data offset, and controls.</returns>
    /// <remarks>The last graphic control extension takes precedence.</remarks>
    internal static async Task<GifFrame> ReadAsync(Stream stream, IEnumerable<IGifExtension> controlExtensions)
    {
        var descriptor = await GifImageDescriptor.ReadAsync(stream).ConfigureAwait(false);
        var localColorTable = descriptor.HasLocalColorTable
            ? await GifHelpers.ReadColorTableAsync(stream, descriptor.LocalColorTableSize).ConfigureAwait(false)
            : null;
        var imageData = await GifImageData.ReadAsync(stream).ConfigureAwait(false);

        List<IGifExtension> extensions = [];
        GifGraphicControlExtension? graphicControl = null;
        foreach (var extension in controlExtensions)
        {
            extensions.Add(extension);
            if (extension is GifGraphicControlExtension candidate)
            {
                graphicControl = candidate;
            }
        }

        return new() { Descriptor = descriptor, LocalColorTable = localColorTable, Extensions = extensions.AsReadOnly(), ImageData = imageData, GraphicControl = graphicControl };
    }
}
