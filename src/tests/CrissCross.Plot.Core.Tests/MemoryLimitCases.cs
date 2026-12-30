// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers.Binary;
using System.IO.Compression;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that sizes taken from data cannot ask for unbounded memory.</summary>
internal static class MemoryLimitCases
{
    /// <summary>The largest power of ten that generated numbers reach.</summary>
    internal const int Exponents = 300;

    /// <summary>The base of the generated powers.</summary>
    internal const double Ten = 10;

    /// <summary>A side long enough that two of them hold too many pixels.</summary>
    internal const int HugeSide = 20_000;

    /// <summary>A side short enough to draw many times.</summary>
    internal const int SmallSide = 32;

    /// <summary>An outlier far enough from zero to need far too many bins of size one.</summary>
    internal const double Outlier = 1e10;

    /// <summary>A contour spacing far too fine.</summary>
    internal const double FineSpacing = 1e-9;

    /// <summary>The smallest power of ten whose range is slow to build but allowed.</summary>
    internal const int SlowFrom = 4;

    /// <summary>The largest power of ten whose range is slow to build but allowed.</summary>
    internal const int SlowTo = 7;

    /// <summary>The number of lines in the oversized legend.</summary>
    internal const int LegendLines = 100_000;

    /// <summary>The number of characters in the widest line of the oversized legend.</summary>
    internal const int LegendColumns = 1000;

    /// <summary>The limits as they ship.</summary>
    internal static readonly PlotResourceLimits SampleDefaults = new();

    /// <summary>Makes a positive number of any size, and sometimes a small one.</summary>
    internal static readonly Gen<double> Size = Gen.OneOf(
        Gen.Int[1, 1000].Select(static value => (double)value),
        Gen.Int[-Exponents, Exponents].Select(static power => Math.Pow(Ten, power)));

    /// <summary>Backs <see cref="Signature"/>.</summary>
    private static readonly byte[] _signature = [137, 80, 78, 71, 13, 10, 26, 10];

    /// <summary>Backs <see cref="Outlying"/>.</summary>
    private static readonly double[] _outlying = [0, Outlier];

    /// <summary>Backs <see cref="Corners"/>.</summary>
    private static readonly double[] _corners = [double.MinValue, double.MaxValue, -double.MaxValue / 2, double.MaxValue / 2, 0, 1];

    /// <summary>Gets the bytes that start every PNG file.</summary>
    internal static byte[] Signature => [.. _signature];

    /// <summary>Gets data from nothing to far away.</summary>
    internal static double[] Outlying => [.. _outlying];

    /// <summary>Gets numbers at the ends and middle of the number line.</summary>
    internal static double[] Corners => [.. _corners];

    /// <summary>Gets makes a number from anywhere on the number line.</summary>
    internal static Gen<double> Anywhere => Gen.OneOf(
        Gen.Int[0, Corners.Length - 1].Select(static index => Corners[index]),
        Gen.Int[-100, 100].Select(static value => (double)value));

    /// <summary>Counts items.</summary>
    /// <param name="items">The items.</param>
    /// <returns>How many there are.</returns>
    internal static int Count(IEnumerable<double> items)
    {
        var count = 0;
        foreach (var _ in items)
        {
            count++;
        }

        return count;
    }

    /// <summary>Gets whether a count is within its limit, or the request was refused.</summary>
    /// <param name="count">Makes the items and counts them.</param>
    /// <param name="limit">The most items allowed.</param>
    /// <returns>Whether the limit held.</returns>
    internal static bool WithinLimit(Func<int> count, int limit)
    {
        try
        {
            return count() <= limit;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }

    /// <summary>Gets whether a request is refused as out of range.</summary>
    /// <param name="request">The request.</param>
    /// <returns>Whether it was refused.</returns>
    internal static bool Refuses(Func<bool> request)
    {
        try
        {
            _ = request();
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }

    /// <summary>Makes a blank image.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>Whether it has the size asked for.</returns>
    internal static bool MakesImage(int width, int height)
    {
        using var image = new Image(width, height);
        return image.Width == width && image.Height == height;
    }

    /// <summary>Draws an empty plot.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>Whether it has the width asked for.</returns>
    internal static bool RendersPlot(int width, int height)
    {
        using var plot = new Plot();
        using var image = plot.GetImage(width, height);
        return image.Width == width;
    }

    /// <summary>Makes a drawing surface.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>Whether one was made.</returns>
    internal static bool CreatesSurface(int width, int height)
    {
        using var surface = Drawing.CreateSurface(width, height);
        return surface.Canvas.DeviceClipBounds.Width == width;
    }

    /// <summary>Makes a PNG file that states a size and holds hardly any pixels.</summary>
    /// <param name="width">The stated width.</param>
    /// <param name="height">The stated height.</param>
    /// <returns>The file.</returns>
    internal static byte[] PictureHeader(int width, int height)
    {
        byte[] header = [0, 0, 0, 0, 0, 0, 0, 0, 8, 0, 0, 0, 0];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(sizeof(int)), height);
        using MemoryStream data = new();
        using (ZLibStream zip = new(data, CompressionLevel.Fastest, true))
        {
            zip.WriteByte(0);
        }

        using MemoryStream file = new();
        file.Write(Signature);
        WriteChunk(file, "IHDR"u8, header);
        WriteChunk(file, "IDAT"u8, data.ToArray());
        WriteChunk(file, "IEND"u8, []);
        return file.ToArray();
    }

    /// <summary>Writes one part of a PNG file.</summary>
    /// <param name="file">The file.</param>
    /// <param name="type">The four letters naming the part.</param>
    /// <param name="data">The contents.</param>
    internal static void WriteChunk(MemoryStream file, ReadOnlySpan<byte> type, byte[] data)
    {
        const uint Polynomial = 0xEDB88320;
        const int Bits = 8;
        var number = new byte[sizeof(int)];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        file.Write(number);
        byte[] body = [.. type, .. data];
        file.Write(body);
        var check = uint.MaxValue;
        foreach (var value in body)
        {
            check ^= value;
            for (var bit = 0; bit < Bits; bit++)
            {
                check = (check & 1) == 0 ? check >> 1 : (check >> 1) ^ Polynomial;
            }
        }

        BinaryPrimitives.WriteUInt32BigEndian(number, ~check);
        file.Write(number);
    }
}
