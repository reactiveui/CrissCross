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

/// <summary>Stores the GIF signature, format version, and shared canvas information.</summary>
/// <param name="Signature">The three-character file signature, which must be <c>GIF</c>.</param>
/// <param name="Version">The GIF format version, either <c>87a</c> or <c>89a</c>.</param>
/// <param name="LogicalScreenDescriptor">The descriptor for the overall canvas and its optional global palette.</param>
internal readonly record struct GifHeader(string Signature, string Version, GifLogicalScreenDescriptor LogicalScreenDescriptor) : IGifBlock
{
    /// <summary>The GIF signature byte count.</summary>
    private const int SignatureByteCount = 3;

    /// <summary>The GIF version byte count.</summary>
    private const int VersionByteCount = 3;

    /// <inheritdoc/>
    public GifBlockKind Kind => GifBlockKind.Other;

    /// <summary>Reads and validates the GIF header before the decoder reads any image frames.</summary>
    /// <param name="stream">The stream positioned at the start of the GIF signature.</param>
    /// <returns>A task that supplies the parsed header and canvas descriptor.</returns>
    /// <exception cref="InvalidSignatureException">The file does not begin with the GIF signature.</exception>
    /// <exception cref="UnsupportedGifVersionException">The GIF version is not 87a or 89a.</exception>
    internal static async Task<GifHeader> ReadAsync(Stream stream)
    {
        var signature = await GifHelpers.ReadStringAsync(stream, SignatureByteCount).ConfigureAwait(false);
        if (signature != "GIF")
        {
            throw GifHelpers.InvalidSignatureException(signature);
        }

        var version = await GifHelpers.ReadStringAsync(stream, VersionByteCount).ConfigureAwait(false);
        if (version != "87a" && version != "89a")
        {
            throw GifHelpers.UnsupportedVersionException(version);
        }

        var screen = await GifLogicalScreenDescriptor.ReadAsync(stream).ConfigureAwait(false);
        return new(signature, version, screen);
    }
}
