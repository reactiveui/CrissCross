// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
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

/// <summary>Checks <c>StreamBuffers</c>.</summary>
public sealed class StreamBuffersTests
{
    /// <summary>The bytes of a source.</summary>
    private static readonly byte[] _source = [1, 2, 3, 4];

    /// <summary>A range of two bytes read into the middle of an array.</summary>
    private static readonly byte[] _readIntoMiddle = [0, 1, 2, 0, 0];

    /// <summary>The second and third bytes of the source.</summary>
    private static readonly byte[] _middle = [2, 3];

    /// <summary>A read fills only the part of the array asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadAsync_FillsTheRangeAsked()
    {
        await using var stream = new MemoryStream(_source);
        var buffer = new byte[_readIntoMiddle.Length];

        var read = await StreamBuffers.ReadAsync(stream, buffer, 1, _middle.Length, CancellationToken.None);

        await Assert.That(read).IsEqualTo(_middle.Length);
        await Assert.That(buffer).IsEquivalentTo(_readIntoMiddle);
    }

    /// <summary>A write sends only the part of the array asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteAsync_WritesTheRangeAsked()
    {
        await using var stream = new MemoryStream();

        await StreamBuffers.WriteAsync(stream, _source, 1, _middle.Length, CancellationToken.None);

        await Assert.That(stream.ToArray()).IsEquivalentTo(_middle);
    }

    /// <summary>The body of a response opens with its bytes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenBodyAsync_GivesTheBytesOfTheBody()
    {
        using var content = new ByteArrayContent(_source);
        await using var body = new MemoryStream();

        var opened = await StreamBuffers.OpenBodyAsync(content, CancellationToken.None);
        await opened.CopyToAsync(body);

        await Assert.That(body.ToArray()).IsEquivalentTo(_source);
    }
}
