// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net.Http;
using System.Threading;
using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
#else
using CrissCross.WinUI.UI.Controls;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that downloads and the cache folder stay within their limits.</summary>
public sealed class DownloadCachePropertyTests
{
    /// <summary>The number of generated cases, each using a socket or the disk.</summary>
    private const int Cases = 40;

    /// <summary>The client every download uses.</summary>
    private static readonly HttpClient Client = new();

    /// <summary>Verifies a body within the limit arrives whole, and a larger one is refused at the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public Task DownloadAsync_NeverWritesMoreThanTheLimit()
    {
        const int Largest = 300_000;
        return Gen.Select(Gen.Int[0, Largest], Gen.Int[1, Largest], Gen.Bool, Drawn.Of).SampleAsync(
            static async (size, limit, claims) =>
            {
                var body = new byte[size];
                using var server = new LoopbackServer(body, claims ? size : null);
                await using var written = new MemoryStream();
                try
                {
                    await DownloadCache.DownloadAsync(Client, server.Address, written, limit, null, CancellationToken.None);
                    return size <= limit && written.Length == size;
                }
                catch (InvalidDataException)
                {
                    return size > limit && written.Length <= limit;
                }
            },
            iter: Cases,
            threads: 1);
    }

    /// <summary>Verifies a server claiming a small length cannot send more than it claimed or than the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DownloadAsync_DoesNotTrustTheClaimedLength()
    {
        const int Size = 1_000_000;
        const int Claimed = 10;
        const int Limit = 1000;
        using var server = new LoopbackServer(new byte[Size], Claimed);
        await using var written = new MemoryStream();

        await DownloadCache.DownloadAsync(Client, server.Address, written, Limit, null, CancellationToken.None);

        await Assert.That(written.Length).IsEqualTo(Claimed);
    }

    /// <summary>Verifies an endless body without a length is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DownloadAsync_OfAnUnannouncedLargeBody_IsRefused()
    {
        const int Size = 4_000_000;
        const int Limit = 100_000;
        using var server = new LoopbackServer(new byte[Size], null);
        await using var written = new MemoryStream();

        await Assert.That(
                () => DownloadCache.DownloadAsync(Client, server.Address, written, Limit, null, CancellationToken.None))
            .Throws<InvalidDataException>();
        await Assert.That(written.Length).IsLessThanOrEqualTo(Limit);
    }

    /// <summary>Verifies trimming brings the cached downloads within the limit and leaves other files alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Trim_KeepsTheCacheWithinTheLimit()
    {
        const int LargestFile = 1000;
        const string Other = "unrelated.tmp";
        const int SeveralFiles = 4;
        Gen.Select(Gen.Int[0, LargestFile].Array[1, 6], Gen.Int[0, LargestFile * SeveralFiles], Drawn.Of).Sample(
            static (sizes, limit) =>
            {
                var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
                try
                {
                    var newest = string.Empty;
                    for (var i = 0; i < sizes.Length; i++)
                    {
                        newest = i.ToString("X", System.Globalization.CultureInfo.InvariantCulture)
                            .PadLeft(DownloadCache.FileNameLength, '0');
                        var path = Path.Combine(folder.FullName, newest);
                        File.WriteAllBytes(path, new byte[sizes[i]]);
                        File.SetLastWriteTimeUtc(path, new(2000, 1, 1, 0, 0, i, DateTimeKind.Utc));
                    }

                    File.WriteAllBytes(Path.Combine(folder.FullName, Other), new byte[LargestFile]);
                    DownloadCache.Trim(folder.FullName, limit, newest);
                    var total = 0L;
                    foreach (var file in folder.EnumerateFiles())
                    {
                        total += file.Name == Other ? 0 : file.Length;
                    }

                    return File.Exists(Path.Combine(folder.FullName, Other))
                        && File.Exists(Path.Combine(folder.FullName, newest))
                        && total <= Math.Max(limit, sizes[^1]);
                }
                finally
                {
                    folder.Delete(true);
                }
            },
            iter: Cases,
            threads: 1);
        await Assert.That(DownloadCache.IsCacheFileName(Other)).IsFalse();
        await Assert.That(DownloadCache.IsCacheFileName(new('G', DownloadCache.FileNameLength))).IsFalse();
    }

    /// <summary>Verifies a file another reader holds open is left for a later trim, where Windows refuses the delete.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Trim_LeavesAFileThatIsInUse()
    {
        if (Environment.OSVersion.Platform != PlatformID.Win32NT)
        {
            return;
        }

        var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
        try
        {
            var path = Path.Combine(folder.FullName, new('A', DownloadCache.FileNameLength));
            File.WriteAllBytes(path, [1, 1]);
            await using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                DownloadCache.Trim(folder.FullName, 0, string.Empty);
            }

            await Assert.That(File.Exists(path)).IsTrue();
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
