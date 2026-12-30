// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextImageFiles</c>.</summary>
public sealed class RichTextImageFilesPropertyTests
{
    /// <summary>Checks a picture is measured only when it starts with the whole of a known signature.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Pictures_NeedAWholeSignature()
    {
        byte[][] signatures = [[0x89, (byte)'P', (byte)'N', (byte)'G'], "GIF"u8.ToArray(), "BM"u8.ToArray(), "RIFF"u8.ToArray(), [0xFF, 0xD8]];

        Gen.Select(Gen.Int[0, signatures.Length - 1], Gen.Int[0, 3], Drawn.Of).Sample(
            (index, kept) =>
            {
                var signature = signatures[index];
                var broken = signature[..Math.Min(kept, signature.Length - 1)];
                return !RichTextImageFiles.TryReadSize([.. broken, 0, 0, 0, 0], out var width, out var height) && width == 0 && height == 0;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextImageFiles.TryReadSize([], out _, out _)).IsFalse();
    }
}
