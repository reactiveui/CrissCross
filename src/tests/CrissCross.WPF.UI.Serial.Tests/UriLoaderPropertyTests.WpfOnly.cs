// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>UriLoader</c> that need WPF.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>Verifies a download removed before it can be opened is reported as missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_WhenTheDownloadVanishes_Throws()
    {
        const int Length = 10;
        using var server = new LoopbackServer(new byte[Length], Length);
        var opened = 0;

        await Assert.That(() => UriLoader.GetStreamFromUriAsync(
                server.Address,
                null,
                new(),
                _ =>
                {
                    opened++;
                    return Task.FromResult<Stream?>(null);
                }))
            .Throws<FileNotFoundException>();
        await Assert.That(opened).IsEqualTo(1 + 1);
    }
}
