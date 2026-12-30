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

/// <summary>Stores the timing, transparency, and disposal settings from GIF extension label 0xF9.</summary>
internal sealed record GifGraphicControlExtension : IGifExtension
{
    /// <summary>The GIF label for graphic control information.</summary>
    internal const int ExtensionLabel = 0xF9;

    /// <summary>The graphic control extension block size.</summary>
    private const int GraphicControlBlockSize = 4;

    /// <summary>The full graphic control extension byte count.</summary>
    private const int GraphicControlByteCount = GraphicControlBlockSize + 2;

    /// <summary>The packed fields offset.</summary>
    private const int PackedFieldsOffset = 1;

    /// <summary>The disposal method mask.</summary>
    private const int DisposalMethodMask = 0x1C;

    /// <summary>The disposal method shift.</summary>
    private const int DisposalMethodShift = 2;

    /// <summary>The user input flag mask.</summary>
    private const int UserInputFlagMask = 0x02;

    /// <summary>The transparency flag mask.</summary>
    private const int TransparencyFlagMask = 0x01;

    /// <summary>The delay offset.</summary>
    private const int DelayOffset = 2;

    /// <summary>The GIF delay unit in milliseconds.</summary>
    private const int DelayUnitMilliseconds = 10;

    /// <summary>The transparency index offset.</summary>
    private const int TransparencyIndexOffset = 4;

    /// <inheritdoc/>
    public GifBlockKind Kind => GifBlockKind.Control;

    /// <summary>Gets the declared number of control bytes. A valid block declares four.</summary>
    internal required int BlockSize { get; init; }

    /// <summary>Gets the rule for what remains on the canvas after this frame finishes.</summary>
    internal required GifFrameDisposalMethod DisposalMethod { get; init; }

    /// <summary>Gets a value indicating whether the GIF requests user input before playback advances.</summary>
    internal required bool UserInput { get; init; }

    /// <summary>Gets a value indicating whether the frame reserves a palette index for transparency.</summary>
    internal required bool HasTransparency { get; init; }

    /// <summary>Gets how many milliseconds to show the frame. Zero means the GIF does not specify a delay.</summary>
    internal required int Delay { get; init; }

    /// <summary>Gets the palette index left undrawn when the frame declares transparency.</summary>
    internal required int TransparencyIndex { get; init; }

    /// <summary>Reads frame control information after its extension label.</summary>
    /// <param name="stream">The GIF stream positioned at the extension's size byte.</param>
    /// <returns>A task that supplies the parsed frame control settings.</returns>
    /// <exception cref="InvalidBlockSizeException">The extension does not declare four control bytes.</exception>
    internal static async Task<GifGraphicControlExtension> ReadAsync(Stream stream)
    {
        // Note: at this point, the label (0xF9) has already been read
        var bytes = new byte[GraphicControlByteCount];
        await stream.ReadAllAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
        int blockSize = bytes[0]; // should always be 4
        if (blockSize != GraphicControlBlockSize)
        {
            throw GifHelpers.InvalidBlockSizeException("Graphic Control Extension", GraphicControlBlockSize, blockSize);
        }

        var packedFields = bytes[PackedFieldsOffset];
        return new()
        {
            BlockSize = blockSize,
            DisposalMethod = (GifFrameDisposalMethod)((packedFields & DisposalMethodMask) >> DisposalMethodShift),
            UserInput = (packedFields & UserInputFlagMask) != 0,
            HasTransparency = (packedFields & TransparencyFlagMask) != 0,
            Delay = BitConverter.ToUInt16(bytes, DelayOffset) * DelayUnitMilliseconds,
            TransparencyIndex = bytes[TransparencyIndexOffset],
        };
    }
}
