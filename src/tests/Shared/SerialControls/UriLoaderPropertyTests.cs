// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks where <c>UriLoader</c> reads each kind of address from.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>Verifies a cached file is read while another handle, as a rename has, may delete it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OfAFileBeingRenamed_ReadsIt()
    {
        const int Buffer = 4096;
        byte[] content = [1, 2, 3, 4];
        using var server = new LoopbackServer(content, content.Length);
        var address = new Uri($"{server.Address}?{Guid.NewGuid():N}");
        var folder = Path.Combine(Path.GetTempPath(), $"crisscross{Guid.NewGuid():N}");
        var before = UriLoader.DownloadCacheLocation;
        UriLoader.DownloadCacheLocation = folder;
        try
        {
            var first = await Open(address);
            await first.DisposeAsync();
            var cached = Directory.GetFiles(folder)[0];

            // A handle opened to delete on close has the same access a rename does.
            await using var renaming = new FileStream(cached, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, Buffer, FileOptions.DeleteOnClose);
            await using var again = await Open(address);

            await Assert.That(Holds(again, content)).IsTrue();
        }
        finally
        {
            UriLoader.DownloadCacheLocation = before;
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }
    }
}
