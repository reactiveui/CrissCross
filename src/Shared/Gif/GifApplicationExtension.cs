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

/// <summary>Holds application-specific metadata from GIF extension label 0xFF, such as a loop count.</summary>
internal sealed record GifApplicationExtension : IGifExtension
{
    /// <summary>The GIF label for an application extension.</summary>
    internal const int ExtensionLabel = 0xFF;

    /// <summary>The application extension block size.</summary>
    private const int ApplicationBlockSize = 11;

    /// <summary>The full application extension header byte count.</summary>
    private const int ApplicationHeaderByteCount = ApplicationBlockSize + 1;

    /// <summary>The application identifier offset.</summary>
    private const int ApplicationIdentifierOffset = 1;

    /// <summary>The application identifier byte count.</summary>
    private const int ApplicationIdentifierByteCount = 8;

    /// <summary>The authentication code offset.</summary>
    private const int AuthenticationCodeOffset = 9;

    /// <summary>The authentication code byte count.</summary>
    private const int AuthenticationCodeByteCount = 3;

    /// <inheritdoc/>
    public GifBlockKind Kind => GifBlockKind.SpecialPurpose;

    /// <summary>Gets the declared size of the application header. A valid header declares 11 bytes.</summary>
    internal required int BlockSize { get; init; }

    /// <summary>Gets the name decoded from the eight-byte application identifier.</summary>
    internal required string ApplicationIdentifier { get; init; }

    /// <summary>Gets the three authentication bytes that distinguish versions of the application extension.</summary>
    internal required byte[] AuthenticationCode { get; init; }

    /// <summary>Gets the application payload after joining the data blocks and removing their length bytes.</summary>
    internal required byte[] Data { get; init; }

    /// <summary>Reads an application extension after its label.</summary>
    /// <param name="stream">The GIF stream positioned at the application header's size byte.</param>
    /// <returns>A task that supplies the decoded application information and payload.</returns>
    /// <exception cref="InvalidBlockSizeException">The application header does not declare a size of 11 bytes.</exception>
    internal static async Task<GifApplicationExtension> ReadAsync(Stream stream)
    {
        // Note: at this point, the label (0xFF) has already been read
        var bytes = new byte[ApplicationHeaderByteCount];
        await stream.ReadAllAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
        int blockSize = bytes[0]; // should always be 11
        if (blockSize != ApplicationBlockSize)
        {
            throw GifHelpers.InvalidBlockSizeException("Application Extension", ApplicationBlockSize, blockSize);
        }

        var authCode = new byte[AuthenticationCodeByteCount];
        Array.Copy(bytes, AuthenticationCodeOffset, authCode, 0, AuthenticationCodeByteCount);
        return new()
        {
            BlockSize = blockSize,
            ApplicationIdentifier = GifHelpers.GetString(bytes, ApplicationIdentifierOffset, ApplicationIdentifierByteCount),
            AuthenticationCode = authCode,
            Data = await GifHelpers.ReadDataBlocksAsync(stream).ConfigureAwait(false),
        };
    }
}
