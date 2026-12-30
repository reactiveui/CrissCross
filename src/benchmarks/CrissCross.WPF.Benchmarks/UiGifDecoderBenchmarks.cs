// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Animation;
using BenchmarkDotNet.Attributes;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;
using CrissCross.WPF.UI.Controls.Decompression;
using CrissCross.WPF.UI.Tests;

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures opening a GIF file, decoding one of its frames and stepping through its animation.</summary>
[System.Diagnostics.DebuggerDisplay("UiGifDecoderBenchmarks: {_file.Length} bytes")]
[MemoryDiagnoser]
public class UiGifDecoderBenchmarks
{
    /// <summary>The number of frames of the file.</summary>
    private const int Frames = 20;

    /// <summary>The pixels of each frame, written as one row.</summary>
    private const int Pixels = 4096;

    /// <summary>The number of colors of the file.</summary>
    private const int Colors = 4;

    /// <summary>The flags of a screen with a table of four colors.</summary>
    private const byte FourColorTable = 0x81;

    /// <summary>The bits of each starting code.</summary>
    private const int CodeSize = 2;

    /// <summary>The times the animation plays.</summary>
    private const int Loops = 2;

    /// <summary>The bytes of the file.</summary>
    private byte[] _file = [];

    /// <summary>The compressed data of one frame, without its block lengths.</summary>
    private byte[] _compressed = [];

    /// <summary>Receives the decoded indexes.</summary>
    private byte[] _indexes = [];

    /// <summary>Builds the file.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var pixels = new byte[Pixels];
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] = (byte)((i ^ (i >> 3) ^ (i >> 7)) % Colors);
        }

        var builder = new GifBuilder().Header(Pixels, 1, FourColorTable).ColorTable(Colors);
        for (var i = 0; i < Frames; i++)
        {
            _ = builder.Frame(GifFrameDisposalMethod.None, 0, pixels);
        }

        _ = builder.Bytes(0x3B);
        using var stream = builder.ToStream();
        _file = stream.ToArray();
        _compressed = GifCompressor.Compress(pixels, CodeSize);
        _indexes = new byte[Pixels];
    }

    /// <summary>Reads every block of the file.</summary>
    /// <returns>The number of frames.</returns>
    [Benchmark]
    public async Task<int> Open()
    {
        await using var stream = new MemoryStream(_file, false);
        var metadata = await GifDataStream.ReadAsync(stream);
        return metadata.Frames!.Count;
    }

    /// <summary>Decompresses the pixels of one frame.</summary>
    /// <returns>The number of pixels.</returns>
    [Benchmark]
    public int DecodeFrame()
    {
        using var stream = new LzwDecompressStream(_compressed, CodeSize);
        var total = 0;
        int read;
        while ((read = stream.Read(_indexes, total, _indexes.Length - total)) > 0)
        {
            total += read;
        }

        return total;
    }

    /// <summary>Steps through two loops of an animation whose frames have no delay.</summary>
    /// <returns>The number of steps.</returns>
    [Benchmark]
    public async Task<int> Animate()
    {
        var timing = new TimingManager(new RepeatBehavior(Loops));
        for (var i = 0; i < Frames; i++)
        {
            timing.Add(TimeSpan.Zero);
        }

        var steps = 1;
        while (await timing.NextAsync(CancellationToken.None))
        {
            steps++;
        }

        return steps;
    }
}
