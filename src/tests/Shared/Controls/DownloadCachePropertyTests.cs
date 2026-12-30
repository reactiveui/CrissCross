// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Windows.Foundation;
using Size = Windows.Foundation.Size;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Windows.Foundation;
using Size = Windows.Foundation.Size;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that downloads and the cache folder stay within their limits.</summary>
public sealed class DownloadCachePropertyTests
{
    /// <summary>The number of generated cases, each using a socket or the disk.</summary>
    private const int Cases = 40;

    /// <summary>The length of a cached file's name.</summary>
    private const int CacheNameLength = 64;

    /// <summary>The client every download uses.</summary>
    private static readonly HttpClient Client = new();

    /// <summary>Only a failure to reach a file is passed over when the cache is tidied.</summary>
    /// <param name="kind">The name of the failure type.</param>
    /// <param name="passedOver">Whether the cache carries on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(nameof(IOException), true)]
    [Arguments(nameof(FileNotFoundException), true)]
    [Arguments(nameof(UnauthorizedAccessException), true)]
    [Arguments(nameof(InvalidOperationException), false)]
    [Arguments(nameof(ArgumentException), false)]
    public async Task IsFileAccessFailure_TakesOnlyFileAccessFailures(string kind, bool passedOver)
    {
        Exception failure = kind switch
        {
            nameof(IOException) => new IOException(),
            nameof(FileNotFoundException) => new FileNotFoundException(),
            nameof(UnauthorizedAccessException) => new UnauthorizedAccessException(),
            nameof(InvalidOperationException) => new InvalidOperationException(),
            _ => new ArgumentException(),
        };

        await Assert.That(DownloadCache.IsFileAccessFailure(failure)).IsEqualTo(passedOver);
    }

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

    /// <summary>A download of unknown length reports that it does not know how far it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DownloadAsync_OfUnknownLength_ReportsNoPercentage()
    {
        List<int> reported = [];
        await using var written = new MemoryStream();

        await DownloadCache.DownloadAsync(UnsizedHandler.Shared, new("http://host/file"), written, long.MaxValue, new ListProgress(reported), CancellationToken.None);

        await Assert.That(reported).Contains(-1);
    }

    /// <summary>A cached file that may not be deleted stays for a later trim.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Trim_KeepsAFileItMayNotDelete()
    {
        var folder = Directory.CreateTempSubdirectory();
        var path = Path.Combine(folder.FullName, new('a', CacheNameLength));
        try
        {
            await File.WriteAllBytesAsync(path, [1, 1]);
            File.SetAttributes(path, FileAttributes.ReadOnly);
            DownloadCache.Trim(folder.FullName, 0, string.Empty);

            await Assert.That(File.Exists(path)).IsTrue();
        }
        finally
        {
            if (File.Exists(path))
            {
                File.SetAttributes(path, FileAttributes.Normal);
            }

            folder.Delete(true);
        }
    }

    /// <summary>Gives a response whose length is not known.</summary>
    private sealed class UnsizedHandler : HttpMessageHandler
    {
        /// <summary>Gets the client that receives responses of unknown length.</summary>
        internal static HttpClient Shared { get; } = new(new UnsizedHandler(), true);

        /// <inheritdoc/>
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult<HttpResponseMessage>(new() { Content = new StreamContent(new ForwardOnlyStream([1, 1])) });
    }

    /// <summary>A stream that does not tell its length.</summary>
    /// <param name="content">The bytes.</param>
    private sealed class ForwardOnlyStream(byte[] content) : MemoryStream(content)
    {
        /// <inheritdoc/>
        public override bool CanSeek => false;
    }

    /// <summary>Records reports as they are made.</summary>
    /// <param name="reported">Receives the reports.</param>
    private sealed class ListProgress(List<int> reported) : IProgress<int>
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Report(int value) => reported.Add(value);
    }
}
