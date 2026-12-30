// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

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

/// <summary>Property tests of <c>StreamBuffers</c>.</summary>
public sealed class StreamBuffersPropertyTests
{
    /// <summary>Bytes written through one range read back through another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task WriteAsync_ThenReadAsync_GivesTheSameBytes() =>
        Gen.Select(Gen.Byte.Array[1, 200], Gen.Int[0, 16], Drawn.Of).SampleAsync(static async (content, offset) =>
        {
            var source = new byte[offset + content.Length];
            content.CopyTo(source, offset);
            await using var stream = new MemoryStream();
            await StreamBuffers.WriteAsync(stream, source, offset, content.Length, CancellationToken.None);
            stream.Position = 0;
            var read = new byte[content.Length];
            var count = await StreamBuffers.ReadAsync(stream, read, 0, read.Length, CancellationToken.None);
            return count == content.Length && read.AsSpan().SequenceEqual(content);
        });
}
