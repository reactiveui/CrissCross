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

/// <summary>Holds text stored in an optional GIF comment extension. It does not draw text into a frame.</summary>
/// <param name="Text">The comment text decoded as UTF-8.</param>
internal sealed record GifCommentExtension(string Text) : IGifExtension
{
    /// <summary>The GIF label for a comment extension.</summary>
    internal const int ExtensionLabel = 0xFE;

    /// <inheritdoc/>
    public GifBlockKind Kind
    {
        get => GifBlockKind.SpecialPurpose;
    }

    /// <summary>Reads the comment data blocks after the extension label.</summary>
    /// <param name="stream">The GIF stream at the first comment data block.</param>
    /// <returns>A task that supplies the extension with its decoded text.</returns>
    internal static async Task<GifCommentExtension> ReadAsync(Stream stream)
    {
        // Note: at this point, the label (0xFE) has already been read
        var bytes = await GifHelpers.ReadDataBlocksAsync(stream).ConfigureAwait(false);
        return new(GifHelpers.GetString(bytes));
    }
}
