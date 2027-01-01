// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators;

/// <summary>Generates ticks from explicitly supplied date values.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimeManual: {Ticks}")]
public class DateTimeManual : IDateTimeTickGenerator
{
    /// <summary>The supplied ticks used to generate the visible tick list.</summary>
    private readonly List<Tick> _tickList = new();

    /// <summary>The ticks picked the last time.</summary>
    private PickedTicks _state = PickedTicks.None;

    /// <summary>Initializes a new instance of the <see cref="DateTimeManual"/> class.</summary>
    public DateTimeManual()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DateTimeManual"/> class with specified ticks.</summary>
    /// <param name="ticks">The ticks to include.</param>
    public DateTimeManual(Tick[] ticks) => _tickList.AddRange(ticks);

    /// <summary>Initializes a new instance of the <see cref="DateTimeManual"/> class with date positions and labels.</summary>
    /// <param name="positions">The tick positions.</param>
    /// <param name="labels">The corresponding tick labels.</param>
    /// <exception cref="ArgumentException">Thrown when <c>positions.Length != labels.Length</c>.</exception>
    public DateTimeManual(DateTimeOffset[] positions, string[] labels)
    {
        ArgumentExceptionHelper.ThrowIfNull(positions);
        ArgumentExceptionHelper.ThrowIfNull(labels);
        ManualTicks.ThrowIfLengthsDiffer(positions.Length, labels.Length);

        for (int i = 0; i < positions.Length; i++)
        {
            AddMajor(positions[i], labels[i]);
        }
    }

    /// <summary>Initializes a new instance of the <see cref="DateTimeManual"/> class with clock times and labels.</summary>
    /// <param name="positions">The clock time of each tick.</param>
    /// <param name="labels">The corresponding tick labels.</param>
    /// <exception cref="ArgumentException">Thrown when <c>positions.Length != labels.Length</c>.</exception>
    [OverloadResolutionPriority(1)]
    public DateTimeManual(DateTime[] positions, string[] labels)
        : this(positions.ToDateTimeOffsets(), labels)
    {
    }

#if NET
    /// <summary>Initializes a new instance of the <see cref="DateTimeManual"/> class with a labelled major tick on each day.</summary>
    /// <param name="positions">The days to mark.</param>
    /// <param name="labels">The label of each day.</param>
    /// <exception cref="ArgumentException">The arrays differ in length.</exception>
    public DateTimeManual(DateOnly[] positions, string[] labels)
    {
        ArgumentExceptionHelper.ThrowIfNull(positions);
        ArgumentExceptionHelper.ThrowIfNull(labels);
        ManualTicks.ThrowIfLengthsDiffer(positions.Length, labels.Length);

        for (int i = 0; i < positions.Length; i++)
        {
            AddMajor(positions[i], labels[i]);
        }
    }
#endif

    /// <summary>Gets the ticks visible within the most recently generated range.</summary>
    public Tick[] Ticks => _state.Ticks;

    /// <summary>Gets or sets the maximum number of ticks.</summary>
    public int MaxTickCount { get; set; } = 50;

    /// <summary>Converts dates to the coordinates this generator uses.</summary>
    /// <param name="dates">The dates to convert.</param>
    /// <returns>The coordinates.</returns>
    public IEnumerable<double> ConvertToCoordinateSpace(IEnumerable<DateTimeOffset> dates)
    {
        ArgumentExceptionHelper.ThrowIfNull(dates);
        DateTimeOffset[] copied = [.. dates];
        return Array.ConvertAll(copied, NumericConversion.ToNumber);
    }

    /// <summary>Updates the visible ticks for the specified coordinate range.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="size">The axis size.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle) => _state = ManualTicks.PickInside(_tickList, in range, _state);

    /// <summary>Adds a tick to the generator.</summary>
    /// <param name="tick">The tick to add.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(Tick tick) => _tickList.Add(tick);

    /// <summary>Adds a major tick at the specified date and label.</summary>
    /// <param name="position">The tick position.</param>
    /// <param name="label">The tick label.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public void AddMajor(DateTimeOffset position, string label) => Add(Tick.Major(position.DateTime.ToOADate(), label));

#if NET
    /// <summary>Adds a major tick at the start of a day, with a label.</summary>
    /// <param name="position">The day.</param>
    /// <param name="label">The tick label.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddMajor(DateOnly position, string label) => Add(Tick.Major(NumericConversion.ToNumber(position), label));
#endif

    /// <summary>Adds a minor tick at the specified date.</summary>
    /// <param name="position">The tick position.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public void AddMinor(DateTimeOffset position) => Add(Tick.Minor(position.DateTime.ToOADate()));

#if NET
    /// <summary>Adds a minor tick at the start of a day.</summary>
    /// <param name="position">The day.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddMinor(DateOnly position) => Add(Tick.Minor(NumericConversion.ToNumber(position)));
#endif
}
