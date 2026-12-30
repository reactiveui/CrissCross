// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net;
using System.Net.Http;
#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <content>Publishing a finished download and reporting progress.</content>
public sealed partial class DownloadCacheTests
{
    /// <summary>The size of the downloads.</summary>
    private const int Size = 4;

    /// <summary>A limit no download reaches.</summary>
    private const int Roomy = 100;

    /// <summary>The progress of a finished download.</summary>
    private const int Finished = 100;

    /// <summary>The progress of a download of unknown size.</summary>
    private const int Unknown = -1;

    /// <summary>The address asked for; the handlers answer without a network.</summary>
    private static readonly Uri Address = new("http://localhost/file");

    /// <summary>Checks a move that fails keeps a file within the limit that another download saved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Publish_WhenTheMoveFails_KeepsASavedFileWithinTheLimit()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var target = Path.Combine(folder.FullName, "target");
            await File.WriteAllBytesAsync(target, new byte[Size]);

            DownloadCache.Publish(Path.Combine(folder.FullName, "missing"), target, Size);

            await Assert.That(new FileInfo(target).Length).IsEqualTo(Size);
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Checks a move that fails is reported when the saved file is too large or absent.</summary>
    /// <param name="saved">Whether another download saved a file.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Publish_WhenTheMoveFails_WithoutAUsableFile_Throws(bool saved)
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var target = Path.Combine(folder.FullName, "target");
            if (saved)
            {
                await File.WriteAllBytesAsync(target, new byte[Size]);
            }

            await Assert.That(() => DownloadCache.Publish(Path.Combine(folder.FullName, "missing"), target, Size - 1))
                .Throws<FileNotFoundException>();
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Checks the percentage is reported for a size the server tells, and unknown otherwise.</summary>
    /// <param name="announced">Whether the server tells the size.</param>
    /// <param name="percentage">The progress expected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, Finished)]
    [Arguments(false, Unknown)]
    public async Task DownloadAsync_ReportsProgress(bool announced, int percentage)
    {
        using var client = CreateClient(announced);
        await using var destination = new MemoryStream();
        var progress = new LastProgress();

        await DownloadCache.DownloadAsync(client, Address, destination, Roomy, progress, CancellationToken.None);

        await Assert.That(progress.Value).IsEqualTo(percentage);
        await Assert.That(destination.Length).IsEqualTo(Size);
    }

    /// <summary>Checks a download without a progress receiver arrives whole.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DownloadAsync_WithoutProgress_ArrivesWhole()
    {
        using var client = CreateClient(true);
        await using var destination = new MemoryStream();

        await DownloadCache.DownloadAsync(client, Address, destination, Roomy, null, CancellationToken.None);

        await Assert.That(destination.Length).IsEqualTo(Size);
    }

    /// <summary>Creates a client that answers without a network.</summary>
    /// <param name="announced">Whether its server tells the size of the body.</param>
    /// <returns>The client.</returns>
    private static HttpClient CreateClient(bool announced) => new(new BytesHandler(announced));

    /// <summary>Keeps the last progress reported.</summary>
    private sealed class LastProgress : IProgress<int>
    {
        /// <summary>Gets the last value.</summary>
        internal int Value { get; private set; }

        /// <inheritdoc/>
        public void Report(int value) => Value = value;
    }

    /// <summary>Answers every request with a few bytes, without a network.</summary>
    /// <param name="announced">Whether the answer tells its size.</param>
    private sealed class BytesHandler(bool announced) : HttpMessageHandler
    {
        /// <inheritdoc/>
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = announced ? new ByteArrayContent(new byte[Size]) : new UnannouncedContent() });
    }

    /// <summary>A body whose size is not told.</summary>
    private sealed class UnannouncedContent : HttpContent
    {
        /// <inheritdoc/>
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            stream.WriteAsync(new byte[Size], 0, Size);

        /// <inheritdoc/>
        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}
