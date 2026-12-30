// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net.Http;
using System.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>DownloadCache</c>.</summary>
public sealed class DownloadCachePropertyTests
{
    /// <summary>The bytes the server sends.</summary>
    private const int BranchBodyLength = 16;

    /// <summary>The report for a finished download.</summary>
    private const int Finished = 100;

    /// <summary>The client the downloads share.</summary>
    private static readonly HttpClient BranchClient = new();

    /// <summary>Progress is a percentage when the size is known, and minus one when it is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DownloadAsync_ReportsWhatIsKnownOfTheSize()
    {
        var known = await LastReport(BranchBodyLength);
        var unknown = await LastReport(null);

        await Assert.That(known).IsEqualTo(Finished);
        await Assert.That(unknown).IsEqualTo(-1);
    }

    /// <summary>Downloads a body and gives the last progress report.</summary>
    /// <param name="claimed">The length the server claims.</param>
    /// <returns>The report.</returns>
    private static async Task<int> LastReport(long? claimed)
    {
        using LoopbackServer server = new(new byte[BranchBodyLength], claimed);
        await using MemoryStream written = new();
        LastProgress progress = new();
        await DownloadCache.DownloadAsync(BranchClient, server.Address, written, BranchBodyLength, progress, CancellationToken.None);
        return progress.Value;
    }

    /// <summary>Keeps the latest report as it is made.</summary>
    private sealed class LastProgress : IProgress<int>
    {
        /// <summary>Gets the latest report.</summary>
        internal int Value { get; private set; }

        /// <inheritdoc/>
        public void Report(int value) => Value = value;
    }
}
