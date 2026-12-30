// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="RichTextImageFiles"/>.</summary>
public sealed class RichTextImageFilesTests
{
    /// <summary>The width written in the test header.</summary>
    private const int Width = 3;

    /// <summary>The height written in the test header.</summary>
    private const int Height = 2;

    /// <summary>Checks the errors of a file that cannot be opened or read are told from a fault in the program.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsReadFailure_NamesOnlyTheErrorsOfAFile()
    {
        await Assert.That(RichTextImageFiles.IsReadFailure(new IOException())).IsTrue();
        await Assert.That(RichTextImageFiles.IsReadFailure(new FileNotFoundException())).IsTrue();
        await Assert.That(RichTextImageFiles.IsReadFailure(new UnauthorizedAccessException())).IsTrue();
        await Assert.That(RichTextImageFiles.IsReadFailure(new ArgumentException("path"))).IsTrue();
        await Assert.That(RichTextImageFiles.IsReadFailure(new NotSupportedException())).IsTrue();
        await Assert.That(RichTextImageFiles.IsReadFailure(new InvalidOperationException())).IsFalse();
    }

    /// <summary>Checks the size of a picture is read from its header, and too many pixels are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanDecode_ReadsTheHeader()
    {
        byte[] gif = [.. "GIF89a"u8, Width, 0, Height, 0];

        await Assert.That(RichTextImageFiles.TryReadSize(gif, out var width, out var height)).IsTrue();
        await Assert.That(width).IsEqualTo((long)Width);
        await Assert.That(height).IsEqualTo((long)Height);
        await Assert.That(RichTextImageFiles.CanDecode(gif, Width * Height)).IsTrue();
        await Assert.That(RichTextImageFiles.CanDecode(gif, (Width * Height) - 1)).IsFalse();
        await Assert.That(RichTextImageFiles.CanDecode("text"u8, long.MaxValue)).IsFalse();
    }

    /// <summary>Checks a file that only starts like a picture has no size.</summary>
    /// <param name="header">The first bytes, one for each character.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("\u0089")]
    [Arguments("\u0089xxx")]
    [Arguments("\u0089Pxx")]
    [Arguments("\u0089PNx")]
    [Arguments("Gxx")]
    [Arguments("GIx")]
    [Arguments("Bx")]
    [Arguments("Rxxx")]
    [Arguments("RIxx")]
    [Arguments("RIFx")]
    [Arguments("\u00FFx")]
    [Arguments("G")]
    [Arguments("GI")]
    [Arguments("R")]
    [Arguments("RI")]
    [Arguments("RIF")]
    [Arguments("B")]
    [Arguments("\u00FF")]
    [Arguments("\u0089P")]
    [Arguments("\u0089PN")]
    [Arguments("xxxx")]
    public async Task TryReadSize_RefusesAnotherSignature(string header)
    {
        var data = Array.ConvertAll(header.ToCharArray(), static character => (byte)character);

        await Assert.That(RichTextImageFiles.TryReadSize(data, out _, out _)).IsFalse();
    }

    /// <summary>Checks a stream longer than the limit is not read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_RefusesMoreThanTheLimit()
    {
        byte[] content = [1, 2, Width];
        await using MemoryStream whole = new(content);
        await using MemoryStream tooLong = new(content);

        await Assert.That(await RichTextImageFiles.ReadAsync(whole, content.Length, CancellationToken.None)).IsEquivalentTo(content);
        await Assert.That(await RichTextImageFiles.ReadAsync(tooLong, content.Length - 1, CancellationToken.None)).IsNull();
    }

    /// <summary>Checks links that lead to each other name no file, rather than failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_OfLinksThatLeadToEachOther_IsNull()
    {
        var folder = Directory.CreateTempSubdirectory("crisscross-image-").FullName;
        try
        {
            var first = Path.Combine(folder, "first");
            var second = Path.Combine(folder, "second");
            _ = File.CreateSymbolicLink(first, second);
            _ = File.CreateSymbolicLink(second, first);

            await Assert.That(RichTextImageFiles.IsRegularFile(first)).IsFalse();
            await Assert.That(RichTextImageFiles.Read(first, long.MaxValue)).IsNull();
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    /// <summary>Checks a file that may not be opened is not read, rather than failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [RunOn(TUnit.Core.Enums.OS.Linux | TUnit.Core.Enums.OS.MacOS)]
    public async Task Read_OfAFileThatMayNotBeOpened_IsNull()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            await File.WriteAllBytesAsync(path, [Width]);
            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(path, UnixFileMode.None);
            }

            await Assert.That(RichTextImageFiles.Read(path, long.MaxValue)).IsNull();
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks a file that another reader holds for itself is not read, rather than failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_OfAFileHeldByAnotherReader_IsNull()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            await File.WriteAllBytesAsync(path, [Width]);
            byte[]? whileHeld;
            await using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                whileHeld = RichTextImageFiles.Read(path, long.MaxValue);
            }

            await Assert.That(whileHeld).IsNull();
            await Assert.That(RichTextImageFiles.Read(path, long.MaxValue)).IsNotNull();
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks a missing file is not read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_OfAMissingFile_IsNull() =>
        await Assert.That(RichTextImageFiles.Read(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), long.MaxValue)).IsNull();
}
