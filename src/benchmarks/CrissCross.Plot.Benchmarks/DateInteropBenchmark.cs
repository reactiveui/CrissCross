// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures the conversions between clock times and the engine's dates.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("DateInteropBenchmark: {Count}")]
public class DateInteropBenchmark
{
    /// <summary>The clock times in UTC.</summary>
    private DateTime[] _universal = null!;

    /// <summary>The clock times of the machine's own clock.</summary>
    private DateTime[] _local = null!;

    /// <summary>The engine's dates.</summary>
    private DateTimeOffset[] _dates = null!;

    /// <summary>Gets or sets the number of values converted.</summary>
    [Params(1_000)]
    public int Count { get; set; }

    /// <summary>Makes what each benchmark works on.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _universal = new DateTime[Count];
        _local = new DateTime[Count];
        _dates = new DateTimeOffset[Count];
        var first = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var day = 0; day < Count; day++)
        {
            _universal[day] = first.AddDays(day);
            _local[day] = DateTime.SpecifyKind(_universal[day], DateTimeKind.Local);
            _dates[day] = new(_universal[day]);
        }
    }

    /// <summary>Converts UTC clock times to dates.</summary>
    /// <returns>The dates.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset[] UniversalToDates() => _universal.ToDateTimeOffsets();

    /// <summary>Converts local clock times to dates.</summary>
    /// <returns>The dates.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset[] LocalToDates() => _local.ToDateTimeOffsets();

    /// <summary>Converts dates to clock times.</summary>
    /// <returns>The clock times.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTime[] DatesToClockTimes() => _dates.ToDateTimes();
}
