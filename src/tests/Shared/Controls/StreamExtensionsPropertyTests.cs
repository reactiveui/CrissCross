// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Extensions;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the stream helpers of the GIF control.</summary>
public sealed class StreamExtensionsPropertyTests
{
    /// <summary>The longest generated data.</summary>
    internal const int LongestData = 200;

    /// <summary>Verifies an exact read returns the bytes or reports the end of the stream.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadAllAsync_ReadsExactlyTheCount() =>
        Gen.Select(Gen.Byte.Array[0, LongestData], Gen.Int[0, LongestData], Drawn.Of).SampleAsync(static async (data, count) =>
        {
            await using var stream = new MemoryStream(data);
            var buffer = new byte[count + 1];
            try
            {
                await stream.ReadAllAsync(buffer, 1, count);
            }
            catch (EndOfStreamException)
            {
                return count > data.Length;
            }

            return count <= data.Length && buffer.AsSpan(1).SequenceEqual(data.AsSpan(0, count));
        });

    /// <summary>Verifies single bytes are read until the end is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadByteAsync_ReturnsEachByteThenTheEnd() =>
        Gen.Byte.Array[0, LongestData].SampleAsync(static async data =>
        {
            await using var stream = new MemoryStream(data);
            foreach (var expected in data)
            {
                if (await stream.ReadByteAsync(CancellationToken.None) != expected)
                {
                    return false;
                }
            }

            return await stream.ReadByteAsync(CancellationToken.None) == -1;
        });

    /// <summary>Verifies bytes read into one kept array match the source until the end is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadByteAsync_IntoAKeptArray_ReturnsEachByteThenTheEnd() =>
        Gen.Byte.Array[0, LongestData].SampleAsync(static async data =>
        {
            await using var stream = new MemoryStream(data);
            var kept = new byte[1];
            foreach (var expected in data)
            {
                if (await stream.ReadByteAsync(kept, CancellationToken.None) != expected || kept[0] != expected)
                {
                    return false;
                }
            }

            return await stream.ReadByteAsync(kept, CancellationToken.None) == -1;
        });
}
