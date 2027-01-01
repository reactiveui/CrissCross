// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for reading a document from a stream.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>The path of the fixture saved by Microsoft Word.</summary>
    private static readonly string FixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "WordNativeSample.docx");

    /// <summary>Checks a document is read from where its stream is, whether or not the stream can seek.</summary>
    /// <param name="canSeek">Whether the stream can seek.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ToHtml_Stream_ReadsWhatIsLeft(bool canSeek)
    {
        var package = await File.ReadAllBytesAsync(FixturePath);
        await using var stream = OpenPackage(package, canSeek);

        await Assert.That(DocxDocumentConverter.ToHtml(stream)).IsEqualTo(DocxDocumentConverter.ToHtml(package));
    }

    /// <summary>Checks a stream with more bytes than the limit is refused, whether or not it can seek.</summary>
    /// <param name="canSeek">Whether the stream can seek.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ToHtml_StreamOverTheLimit_IsRefused(bool canSeek)
    {
        var package = await File.ReadAllBytesAsync(FixturePath);
        await using var stream = OpenPackage(package, canSeek);
        var limits = ControlResourceLimits.Default with { MaximumPackageBytes = package.Length - 1 };

        await Assert.That(() => DocxDocumentConverter.ToHtml(stream, limits)).Throws<InvalidDataException>();
    }

    /// <summary>Checks a stream with nothing left to read is refused.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ToHtml_EmptyStream_IsRefused() =>
        await Assert.That(static () => DocxDocumentConverter.ToHtml(Stream.Null)).Throws<InvalidDataException>();

    /// <summary>Opens a package that has one byte before it, which has been read.</summary>
    /// <param name="package">The package.</param>
    /// <param name="canSeek">Whether the stream can seek.</param>
    /// <returns>The stream.</returns>
    private static Stream OpenPackage(byte[] package, bool canSeek)
    {
        byte[] padded = [0, .. package];
        Stream stream = new MemoryStream(padded);
        if (!canSeek)
        {
            var packed = new MemoryStream();
            using (var writer = new DeflateStream(packed, CompressionLevel.Fastest, true))
            {
                writer.Write(padded);
            }

            packed.Position = 0;
            stream = new DeflateStream(packed, CompressionMode.Decompress);
        }

        _ = stream.ReadByte();
        return stream;
    }
}
