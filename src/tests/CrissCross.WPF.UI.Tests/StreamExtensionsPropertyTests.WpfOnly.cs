// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Extensions;
using static CrissCross.Reactive.WPF.UI.Tests.StreamExtensionsPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls.Extensions;
using static CrissCross.WPF.UI.Tests.StreamExtensionsPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Properties of the stream helpers of the GIF control.</summary>
public sealed class StreamExtensionsPropertyTests
{
    /// <summary>The largest generated copy buffer.</summary>
    private const int LargestBuffer = 64;

    /// <summary>Verifies a copy keeps every byte and reports the running total.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CopyToAsync_CopiesAndReportsProgress() =>
        Gen.Select(Gen.Byte.Array[0, LongestData], Gen.Int[1, LargestBuffer], Drawn.Of).SampleAsync(static async (data, size) =>
        {
            await using var source = new MemoryStream(data);
            await using var target = new MemoryStream();
            var progress = new LastValueProgress();
            await source.CopyToAsync(target, progress, size, CancellationToken.None);
            await using var again = new MemoryStream(data);
            await using var silent = new MemoryStream();
            await again.CopyToAsync(silent, null!, size, CancellationToken.None);
            return target.ToArray().AsSpan().SequenceEqual(data)
                && silent.ToArray().AsSpan().SequenceEqual(data)
                && progress.Value == data.Length;
        });

    /// <summary>Verifies a buffered stream is used as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AsBuffered_WrapsOnlyOnce()
    {
        await using var plain = new MemoryStream();
        await using var buffered = plain.AsBuffered();

        await Assert.That(buffered is BufferedStream).IsTrue();
        await Assert.That(ReferenceEquals(buffered.AsBuffered(), buffered)).IsTrue();
    }

    /// <summary>Remembers the last value reported.</summary>
    private sealed class LastValueProgress : IProgress<long>
    {
        /// <summary>Gets the last value reported.</summary>
        internal long Value { get; private set; }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Report(long value) => Value = value;
    }
}
