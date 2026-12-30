// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the GIF decoder.</summary>
public sealed class GifDataStreamPropertyTests
{
    /// <summary>The extension introducer.</summary>
    private const byte Introducer = 0x21;

    /// <summary>The image separator.</summary>
    private const byte Separator = 0x2C;

    /// <summary>The file terminator.</summary>
    private const byte Trailer = 0x3B;

    /// <summary>The graphic control extension label.</summary>
    private const byte ControlLabel = 0xF9;

    /// <summary>The comment extension label.</summary>
    private const byte CommentLabel = 0xFE;

    /// <summary>The plain text extension label.</summary>
    private const byte PlainTextLabel = 0x01;

    /// <summary>The application extension label.</summary>
    private const byte ApplicationLabel = 0xFF;

    /// <summary>The flag that says a color table follows.</summary>
    private const int ColorTableFlag = 0x80;

    /// <summary>The flag that says a frame is interlaced.</summary>
    private const int InterlaceFlag = 0x40;

    /// <summary>The flag that says a local color table is sorted.</summary>
    private const int LocalSortFlag = 0x20;

    /// <summary>The flag that says the global color table is sorted.</summary>
    private const int GlobalSortFlag = 0x08;

    /// <summary>The mask of the color table size bits.</summary>
    private const int SizeMask = 0x07;

    /// <summary>The shift of the color resolution bits.</summary>
    private const int ResolutionShift = 4;

    /// <summary>The shift of the disposal method bits.</summary>
    private const int DisposalShift = 2;

    /// <summary>The user input flag.</summary>
    private const int UserInputFlag = 0x02;

    /// <summary>The number of milliseconds in one delay unit.</summary>
    private const int DelayUnit = 10;

    /// <summary>The length of the graphic control block.</summary>
    private const byte ControlLength = 4;

    /// <summary>The length of the application identifier block.</summary>
    private const byte ApplicationLength = 11;

    /// <summary>The length of the plain text block.</summary>
    private const byte PlainTextLength = 12;

    /// <summary>The minimum code size of the test frames.</summary>
    private const byte CodeSize = 2;

    /// <summary>The most frames a test file holds.</summary>
    private const int MostFrames = 3;

    /// <summary>The longest generated data.</summary>
    private const int LongestData = 600;

    /// <summary>The offset added to the aspect ratio byte.</summary>
    private const double AspectOffset = 15;

    /// <summary>The divisor of the aspect ratio byte.</summary>
    private const double AspectDivisor = 64;

    /// <summary>The colors of the table in the truncation test.</summary>
    private const int TableColors = 2;

    /// <summary>The identifier of the looping extension.</summary>
    private const string Looping = "NETSCAPE2.0";

    /// <summary>Some block data.</summary>
    private static readonly byte[] SampleData = [1, 2];

    /// <summary>Verifies the screen description and global color table are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadAsync_Header_ReadsTheScreen() =>
        Gen.Select(Gen.UShort, Gen.UShort, Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).SampleAsync(static async (width, height, packed, background, aspect) =>
        {
            var tableSize = 1 << ((packed & SizeMask) + 1);
            var hasTable = (packed & ColorTableFlag) != 0;
            var builder = new GifBuilder().Header(width, height, packed, background, aspect);
            _ = hasTable ? builder.ColorTable(tableSize) : builder;
            var data = await GifDataStream.ReadAsync(builder.Bytes(Trailer).ToStream());
            var screen = data.Header.LogicalScreenDescriptor;
            var rectangle = (IGifRect)screen;
            var ratio = aspect == 0 ? 0 : (AspectOffset + aspect) / AspectDivisor;
            return data.Header.Signature == "GIF"
                && data.Header.Version == "89a"
                && data.Header.Kind == GifBlockKind.Other
                && screen.Width == width && screen.Height == height
                && rectangle.Left == 0 && rectangle.Top == 0 && rectangle.Width == width && rectangle.Height == height
                && screen.HasGlobalColorTable == hasTable
                && screen.GlobalColorTableSize == tableSize
                && screen.ColorResolution == ((packed >> ResolutionShift) & SizeMask) + 1
                && screen.IsGlobalColorTableSorted == ((packed & GlobalSortFlag) != 0)
                && screen.BackgroundColorIndex == background
                && DoubleComparison.AreClose(screen.PixelAspectRatio, ratio)
                && (hasTable ? data.GlobalColorTable!.Length == tableSize : data.GlobalColorTable is null)
                && data.Frames!.Count == 0 && data.Extensions!.Count == 0 && data.RepeatCount == 1;
        });

    /// <summary>Verifies each frame keeps its rectangle, color table, control extension and data position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadAsync_Frames_ReadsEachFrame() =>
        Gen.Select(Gen.Int[1, MostFrames], Gen.UShort, Gen.Byte, Gen.Byte, Gen.UShort, Drawn.Of).SampleAsync(static async (frames, left, packed, control, delay) =>
        {
            var tableSize = 1 << ((packed & SizeMask) + 1);
            var hasTable = (packed & ColorTableFlag) != 0;
            var builder = new GifBuilder().Header(1, 1, 0);
            var offsets = new long[frames];
            for (var i = 0; i < frames; i++)
            {
                _ = builder.Bytes(Introducer, ControlLabel, ControlLength, control).Number(delay).Bytes((byte)i, 0)
                    .Bytes(Separator).Number(left).Number((ushort)i).Number(1).Number(1).Bytes(packed);
                _ = hasTable ? builder.ColorTable(tableSize) : builder;
                _ = builder.Bytes(CodeSize);
                offsets[i] = builder.Length;
                _ = builder.DataBlocks(SampleData);
            }

            var data = await GifDataStream.ReadAsync(builder.Bytes(Trailer).ToStream());
            var result = data.Frames!.Count == frames;
            for (var i = 0; i < frames; i++)
            {
                var frame = data.Frames[i];
                var descriptor = frame.Descriptor!;
                var rectangle = (IGifRect)descriptor;
                var graphic = frame.GraphicControl!;
                result &= frame.Kind == GifBlockKind.GraphicRendering
                    && rectangle.Left == left && rectangle.Top == i && rectangle.Width == 1 && rectangle.Height == 1
                    && descriptor.HasLocalColorTable == hasTable
                    && descriptor.LocalColorTableSize == tableSize
                    && descriptor.Interlace == ((packed & InterlaceFlag) != 0)
                    && descriptor.IsLocalColorTableSorted == ((packed & LocalSortFlag) != 0)
                    && (hasTable ? frame.LocalColorTable!.Length == tableSize : frame.LocalColorTable is null)
                    && frame.ImageData.LzwMinimumCodeSize == CodeSize
                    && frame.ImageData.CompressedDataStartOffset == offsets[i]
                    && frame.Extensions!.Count == 1
                    && graphic.Kind == GifBlockKind.Control
                    && graphic.BlockSize == ControlLength
                    && graphic.DisposalMethod == (GifFrameDisposalMethod)((control >> DisposalShift) & SizeMask)
                    && graphic.UserInput == ((control & UserInputFlag) != 0)
                    && graphic.HasTransparency == ((control & 1) != 0)
                    && graphic.Delay == delay * DelayUnit
                    && graphic.TransparencyIndex == i;
            }

            return result;
        });

    /// <summary>Verifies comments, plain text and the looping extension are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadAsync_Extensions_ReadsTheText() =>
        Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, LongestData], Gen.UShort, Gen.Byte, Drawn.Of).SampleAsync(static async (text, repeat, cell) =>
        {
            var content = Encoding.ASCII.GetBytes(text);
            var builder = new GifBuilder().Header(1, 1, 0)
                .Bytes(Introducer, ApplicationLabel, ApplicationLength).Text(Looping).DataBlocks([1, (byte)repeat, (byte)(repeat >> 8)])
                .Bytes(Introducer, CommentLabel).DataBlocks(content)
                .Bytes(Introducer, ControlLabel, ControlLength, 0, 0, 0, 0, 0)
                .Bytes(Introducer, PlainTextLabel, PlainTextLength).Number(repeat).Number(1).Number(1).Number(1)
                .Bytes(cell, cell, cell, cell).DataBlocks(content)
                .Bytes(Trailer);
            var data = await GifDataStream.ReadAsync(builder.ToStream());
            var application = (GifApplicationExtension)data.Extensions![0];
            var comment = (GifCommentExtension)data.Extensions[1];
            return data.Extensions.Count == 2
                && data.RepeatCount == repeat
                && application.Kind == GifBlockKind.SpecialPurpose
                && application.BlockSize == ApplicationLength
                && application.ApplicationIdentifier == "NETSCAPE"
                && GifHelpers.GetString(application.AuthenticationCode) == "2.0"
                && comment.Kind == GifBlockKind.SpecialPurpose
                && comment.Text == text;
        });

    /// <summary>Verifies the plain text block keeps its grid and the extensions before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadAsync_PlainText_ReadsTheGrid() =>
        Gen.Select(Gen.UShort, Gen.UShort, Gen.Byte, Gen.String[Gen.Char.AlphaNumeric, 0, LongestData], Drawn.Of).SampleAsync(static async (left, size, cell, text) =>
        {
            var builder = new GifBuilder().Bytes(PlainTextLength).Number(left).Number(size).Number(size).Number(left)
                .Bytes(cell, cell, cell, cell).DataBlocks(Encoding.ASCII.GetBytes(text));
            var block = await GifPlainTextExtension.ReadAsync(builder.ToStream(), []);
            return block.Kind == GifBlockKind.GraphicRendering
                && block.BlockSize == PlainTextLength
                && block.Left == left && block.Top == size && block.Width == size && block.Height == left
                && block.CellWidth == cell && block.CellHeight == cell
                && block.ForegroundColorIndex == cell && block.BackgroundColorIndex == cell
                && block.Text == text && block.Extensions!.Count == 0;
        });

    /// <summary>Verifies a file whose application extension is not the looping one plays once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadAsync_OtherApplication_PlaysOnce() =>
        Gen.OneOf(Gen.Const("NETSCAPE1.0"), Gen.Const("XMP DataXMP")).SampleAsync(static async name =>
        {
            var builder = new GifBuilder().Header(1, 1, 0)
                .Bytes(Introducer, ApplicationLabel, ApplicationLength).Text(name).DataBlocks([1, 0, 0])
                .Bytes(Trailer);
            var data = await GifDataStream.ReadAsync(builder.ToStream());
            return data.RepeatCount == 1;
        });

    /// <summary>Verifies a looping extension without a count plays once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_ShortRepeatData_PlaysOnce()
    {
        var builder = new GifBuilder().Header(1, 1, 0)
            .Bytes(Introducer, ApplicationLabel, ApplicationLength).Text(Looping).DataBlocks([1])
            .Bytes(Trailer);
        var data = await GifDataStream.ReadAsync(builder.ToStream());

        await Assert.That(data.RepeatCount).IsEqualTo((ushort)1);
    }

    /// <summary>Verifies unknown data after a frame ends the file, as browsers do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadAsync_UnknownBlockAfterAFrame_Stops() =>
        Gen.Byte.Where(static value => value is not Introducer and not Separator and not Trailer).SampleAsync(static async unknown =>
        {
            var builder = new GifBuilder().Header(1, 1, 0)
                .Bytes(Separator).Number(0).Number(0).Number(1).Number(1).Bytes(0, CodeSize).DataBlocks([1])
                .Bytes(unknown);
            var data = await GifDataStream.ReadAsync(builder.ToStream());
            return data.Frames!.Count == 1 && data.Frames[0].GraphicControl is null;
        });

    /// <summary>Verifies damaged files are rejected with the matching error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_DamagedFile_Throws()
    {
        await Assert.That(static () => Read(new GifBuilder().Text("BMP89a"))).Throws<InvalidSignatureException>();
        await Assert.That(static () => Read(new GifBuilder().Text("GIF90a"))).Throws<UnsupportedGifVersionException>();
        await Assert.That(static () => Read(new GifBuilder().Text("GIF87a").Bytes(1, 0, 1, 0, 0, 0, 0))).Throws<EndOfStreamException>();
        await Assert.That(static () => Read(new GifBuilder().Header(1, 1, 0).Bytes(0))).Throws<UnknownBlockTypeException>();
        await Assert.That(static () => Read(new GifBuilder().Header(1, 1, 0).Bytes(Introducer))).Throws<EndOfStreamException>();
        await Assert.That(static () => Read(new GifBuilder().Header(1, 1, 0).Bytes(Introducer, 0))).Throws<UnknownExtensionTypeException>();
        await Assert.That(static () => Read(new GifBuilder().Header(1, 1, 0).Bytes(Introducer, ControlLabel, 1, 0, 0, 0, 0, 0)))
            .Throws<InvalidBlockSizeException>();
        await Assert.That(static () => Read(new GifBuilder().Header(1, 1, 0).Bytes(Introducer, ApplicationLabel, 1).Text(Looping)))
            .Throws<InvalidBlockSizeException>();
        await Assert.That(static () => Read(new GifBuilder().Header(1, 1, 0).Bytes(Introducer, PlainTextLabel, 1).Text("abcdefghijkl")))
            .Throws<InvalidBlockSizeException>();
        await Assert.That(static () => Read(new GifBuilder().Header(1, 1, 0).Bytes(Separator).Number(0).Number(0).Number(1).Number(1).Bytes(0)))
            .Throws<EndOfStreamException>();
    }

    /// <summary>Verifies a file cut anywhere either reads or fails with a decoding error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_TruncatedFile_FailsCleanly()
    {
        var whole = new GifBuilder().Header(1, 1, ColorTableFlag).ColorTable(TableColors)
            .Bytes(Introducer, CommentLabel).DataBlocks(SampleData)
            .Bytes(Separator).Number(0).Number(0).Number(1).Number(1).Bytes(0, CodeSize).DataBlocks([1])
            .Bytes(Trailer).ToStream().ToArray();

        await Gen.Int[0, whole.Length].SampleAsync(async length =>
        {
            try
            {
                await using var stream = new MemoryStream(whole, 0, length);
                var data = await GifDataStream.ReadAsync(stream);
                return data.Header.Signature == "GIF";
            }
            catch (EndOfStreamException)
            {
                return true;
            }
            catch (Exception exception) when (exception is IGifDecoderException)
            {
                return true;
            }
        });
    }

    /// <summary>Reads a damaged file.</summary>
    /// <param name="builder">The file.</param>
    /// <returns>The decoded data.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Task<GifDataStream> Read(GifBuilder builder) => GifDataStream.ReadAsync(builder.ToStream());
}
