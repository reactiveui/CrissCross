// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows.Resources;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using static CrissCross.Reactive.WPF.UI.Tests.UriLoaderPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using static CrissCross.WPF.UI.Tests.UriLoaderPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>UriLoader</c> keeps downloads in its cache.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>A cached file larger than the limit is downloaded again.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_DownloadsAgainWhatIsOverTheLimit()
    {
        byte[] content = [1, 2, 3, 4];
        using var server = new LoopbackServer(content, content.Length);
        await using var large = new MemoryStream(new byte[Limit + 1]);
        var opened = 0;

        await using var stream = await UriLoader.GetStreamFromUriAsync(
            new($"{server.Address}?{Guid.NewGuid():N}"),
            null,
            new() { MaximumDownloadBytes = Limit },
            _ =>
            {
                opened++;
                return Task.FromResult<Stream?>(opened == 1 ? large : new MemoryStream(content));
            });

        await Assert.That(Holds(stream, content) && !large.CanRead && server.Requests == 1).IsTrue();
    }
}
