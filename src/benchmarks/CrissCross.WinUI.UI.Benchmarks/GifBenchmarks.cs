// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;
using CrissCross.WinUI.UI.Controls.Decompression;
using CrissCross.WinUI.UI.Tests;

namespace CrissCross.WinUI.UI.Benchmarks;

/// <summary>Measures reading, decoding and timing an animated image.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("GifBenchmarks")]
public class GifBenchmarks : IDisposable
{
    /// <summary>The pixels of each frame, written as one row.</summary>
    private const int Pixels = 16_384;

    /// <summary>The flags of a screen with a table of four colors.</summary>
    private const byte FourColorTable = 0x81;

    /// <summary>The byte that ends the file.</summary>
    private const byte Trailer = 0x3B;

    /// <summary>The number of frames.</summary>
    private const int Frames = 8;

    /// <summary>The number of colors that the frames use.</summary>
    private const int Colors = 4;

    /// <summary>The starting code size of the compressed data.</summary>
    private const int CodeSize = 2;

    /// <summary>The number of frame delays that the clock works through.</summary>
    private const int Steps = 256;

    /// <summary>The image file.</summary>
    private byte[] _file = [];

    /// <summary>The compressed pixels of one frame.</summary>
    private byte[] _compressed = [];

    /// <summary>Receives the decompressed pixels.</summary>
    private byte[] _pixels = [];

    /// <summary>The image file in a stream.</summary>
    private MemoryStream _source = new();

    /// <summary>The parsed image.</summary>
    private GifDataStream _metadata;

    /// <summary>The clock of the animation.</summary>
    private TimingManager _timing = null!;

    /// <summary>Writes the image.</summary>
    /// <returns>A task that completes when the image is ready.</returns>
    [GlobalSetup]
    public async Task Setup()
    {
        var indexes = new byte[Pixels];
        for (var i = 0; i < indexes.Length; i++)
        {
            indexes[i] = (byte)(i % Colors);
        }

        var builder = new GifBuilder().Header(Pixels, 1, FourColorTable).ColorTable(Colors);
        for (var frame = 0; frame < Frames; frame++)
        {
            _ = builder.Frame(GifFrameDisposalMethod.None, 0, indexes);
        }

        _ = builder.Bytes(Trailer);
        await using (var stream = builder.ToStream())
        {
            _file = stream.ToArray();
        }

        _source = new(_file);
        _metadata = await GifDataStream.ReadAsync(_source);
        _timing = new(TimingManager.GetDelays(_metadata.Frames!), new(null, null));
        _pixels = new byte[Pixels];
        _compressed = GifCompressor.Compress(indexes, CodeSize);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Reads the frames and blocks of the file.</summary>
    /// <returns>A task that supplies the parsed image.</returns>
    [Benchmark]
    public async Task<int> Parse()
    {
        _source.Position = 0;
        var metadata = await GifDataStream.ReadAsync(_source);
        return metadata.Frames!.Count;
    }

    /// <summary>Decompresses and draws every frame.</summary>
    /// <returns>The number of rows that changed.</returns>
    [Benchmark]
    public int Render()
    {
        var renderer = new GifFrameRenderer(_metadata, _source, false);
        var rows = 0;
        for (var frame = 0; frame < Frames; frame++)
        {
            rows += renderer.Render(frame).Height;
        }

        return rows;
    }

    /// <summary>Decompresses the pixels of one frame.</summary>
    /// <returns>The number of bytes read.</returns>
    [Benchmark]
    public int Decompress()
    {
        using var stream = new LzwDecompressStream(_compressed, CodeSize);
        return stream.Read(_pixels, 0, _pixels.Length);
    }

    /// <summary>Moves the clock through many frames.</summary>
    /// <returns>The number of frames that did not end the animation.</returns>
    [Benchmark]
    public int Timing()
    {
        _timing.Reset();
        var played = 0;
        for (var step = 0; step < Steps; step++)
        {
            played += _timing.Advance(_timing.GetCurrentDelay()) ? 1 : 0;
        }

        return played;
    }

    /// <summary>Releases the image file.</summary>
    /// <param name="disposing">True when the caller releases the object.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _source.Dispose();
    }
}
