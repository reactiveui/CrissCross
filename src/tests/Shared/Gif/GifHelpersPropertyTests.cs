// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text;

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

/// <summary>Checks <c>GifHelpers</c>.</summary>
public sealed class GifHelpersPropertyTests
{
    /// <summary>No bytes have no text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetString_WithoutBytes_IsEmpty() => await Assert.That(GifHelpers.GetString(null).Length).IsEqualTo(0);

    /// <summary>Data blocks are joined, a small array grows, and the rest of the array is cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadDataBlocks_JoinsTheBlocksAndClearsTheRest()
    {
        var buffer = "z"u8.ToArray();

        // Each block is its length and then that many bytes. A length of zero ends the blocks.
        var count = Read("\u0002ab\u0003cde\0"u8.ToArray(), ref buffer);
        var grown = Encoding.ASCII.GetString(buffer).TrimEnd('\0');
        var again = Read("\u0001f\0"u8.ToArray(), ref buffer);

        await Assert.That($"{count} {grown}").IsEqualTo("5 abcde");
        await Assert.That($"{again} {Encoding.ASCII.GetString(buffer).TrimEnd('\0')}").IsEqualTo("1 f");
    }

    /// <summary>A file that ends inside a block is rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadDataBlocks_OfACutOffBlock_Throws() =>
        await Assert.That(static () =>
        {
            var buffer = "z"u8.ToArray();
            _ = Read("\u0003a"u8.ToArray(), ref buffer);
        }).Throws<EndOfStreamException>();

    /// <summary>Reads the data blocks of some bytes.</summary>
    /// <param name="file">The bytes.</param>
    /// <param name="buffer">The array that receives the payloads.</param>
    /// <returns>The number of payload bytes.</returns>
    private static int Read(byte[] file, ref byte[] buffer)
    {
        var stream = new MemoryStream(file);
        return GifHelpers.ReadDataBlocks(stream, ref buffer);
    }
}
