// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>GifBlock</c>.</summary>
public sealed class GifBlockTests
{
    /// <summary>The trailer byte reads as the trailer, and nothing left is an unexpected end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_ReadsTheTrailerAndRefusesTheEnd()
    {
        await using var trailer = new MemoryStream([0x3B]);
        await using var empty = new MemoryStream();

        await Assert.That(await GifBlock.ReadAsync(trailer, [])).IsTypeOf<GifTrailer>();
        await Assert.That(async () => await GifBlock.ReadAsync(empty, [])).Throws<EndOfStreamException>();
    }
}
