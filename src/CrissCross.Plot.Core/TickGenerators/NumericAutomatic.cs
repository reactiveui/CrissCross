// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>Generates numeric ticks with automatically selected spacing.</summary>
[System.Diagnostics.DebuggerDisplay("NumericAutomatic: {Ticks}")]
public class NumericAutomatic : ITickGenerator
{
    /// <summary>The most minor positions that are collected without an array.</summary>
    private const int MostMinorTicksOnStack = 256;

    /// <summary>The room for a label that is tried first.</summary>
    private const float EstimatedTickLabelHeight = 12;

    /// <summary>The formatter used when none is given. It always gives the same label for the same number and culture.</summary>
    private static readonly Func<double, string> _numberLabels = LabelFormatters.Numeric;

    /// <summary>The ticks made for the last questions.</summary>
    private NumericTickMemory _state = NumericTickMemory.None;

    /// <summary>Gets or sets gets the calculator used to choose decimal tick spacing.</summary>
    public DecimalTickSpacingCalculator TickSpacingCalculator { get; set; } = new();

    /// <summary>Gets or sets the requested tick count, when specified.</summary>
    public int? TargetTickCount { get; set; }

    /// <summary>Gets or sets the generated ticks.</summary>
    public Tick[] Ticks { get; set; } = [];

    /// <summary>Gets or sets the maximum number of ticks.</summary>
    public int MaxTickCount
    {
        get => TickSpacingCalculator.MaximumTickCount;
        set => TickSpacingCalculator.MaximumTickCount = value;
    }

    /// <summary>Gets or sets whether to retain only integer positions.</summary>
    public bool IntegerTicksOnly { get; set; }

    /// <summary>Gets or sets the formatter used for major tick labels.</summary>
    public Func<double, string> LabelFormatter { get; set; } = _numberLabels;

    /// <summary>Gets or sets the generator used to create minor ticks.</summary>
    public IMinorTickGenerator MinorTickGenerator { get; set; } = new EvenlySpacedMinorTickGenerator(Defaults.MinorTickCount);

    /// <summary>Gets or sets the minimum spacing between tick labels in pixels.</summary>
    public float MinimumTickSpacing { get; set; }

    /// <summary>Gets or sets the density multiplier used when estimating label width.</summary>
    public double TickDensity { get; set; } = 1.0; // TODO: consider adding logic to make this a fraction of the width in pixels

    /// <summary>Regenerates ticks for the specified range and axis presentation.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="size">The axis size.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
    {
        // Only our own formatter and minor ticks are known to answer the same question the same way each time.
        if (LabelFormatter != _numberLabels || GetEvenMinorTicks() is not { } minorPerMajor)
        {
            var fresh = NumericTickLabels.None;
            Ticks = GenerateFinalTicks(GenerateLabels(range, edge, size, paint, labelStyle, ref fresh), range);
            return;
        }

        NumericTickSettings settings = new(TargetTickCount, MaxTickCount, IntegerTicksOnly, MinimumTickSpacing, TickDensity, minorPerMajor);
        NumericTickRequest asked = new(range, size.Length, new(TickLabelFace.Of(labelStyle), CultureInfo.CurrentCulture, edge.IsVertical()), settings);
        if (NumericTickMemory.Find(in _state, in asked) is { } held)
        {
            Ticks = held;
            return;
        }

        // Widths also depend on the face, and texts only on the culture.
        var known = Equals(_state.Latest.Kind.Culture, asked.Kind.Culture) ? _state.Labels : NumericTickLabels.None;
        known = _state.Latest.Kind == asked.Kind ? known : known with { Widths = [] };
        Ticks = GenerateFinalTicks(GenerateLabels(range, edge, size, paint, labelStyle, ref known), range);
        _state = NumericTickMemory.Add(in _state, in asked, Ticks, in known);
    }

    /// <summary>Determines whether a position is close enough to an integer to keep when only integers are wanted.</summary>
    /// <param name="position">The tick position.</param>
    /// <returns><see langword="true"/> when the position counts as an integer.</returns>
    private static bool IsInteger(double position)
    {
        const double IntegerPositionTolerance = 0.01;

        return Math.Abs(position - (int)position) < IntegerPositionTolerance;
    }

    /// <summary>Gets the number of minor spaces between two major ticks when the minor ticks are evenly spaced.</summary>
    /// <returns>The number, or <see langword="null"/> when another generator makes the minor ticks.</returns>
    private double? GetEvenMinorTicks() =>
        MinorTickGenerator is EvenlySpacedMinorTickGenerator even && even.GetType() == typeof(EvenlySpacedMinorTickGenerator)
            ? even.MinorTicksPerMajorTick
            : null;

    /// <summary>Generates major tick positions and labels, and tries again with more room while the labels do not fit.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="axisLength">The axis length in pixels.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    /// <param name="known">The labels that need not be written again. Receives the labels to keep for the next time.</param>
    /// <returns>The positions and labels of the major ticks.</returns>
    private NumericTickLabels GenerateLabels(in CoordinateRange range, Edge edge, PixelLength axisLength, Paint paint, LabelStyle labelStyle, ref NumericTickLabels known)
    {
        // A number is one line, so every label is as high as any other, and the room is known before there are labels.
        var isShared = LabelFormatter == _numberLabels;
        var isVertical = edge.IsVertical();
        if (isShared && isVertical)
        {
            var height = TargetTickCount.HasValue ? 0 : labelStyle.MeasureHeight("0", paint);
            var stacked = GeneratePositions(range, axisLength, Math.Max(EstimatedTickLabelHeight, height));
            known = NumericTickLabels.Create(stacked, LabelFormatter, in known, hasWidths: false);
            return known;
        }

        // The first labels lie closest together, so they are the ones that the next labels are most likely to be among.
        var labels = NumericTickLabels.Create(
            GeneratePositions(range, axisLength, EstimatedTickLabelHeight),
            LabelFormatter,
            isShared ? known : NumericTickLabels.None,
            !isVertical);
        known = labels;
        var room = EstimatedTickLabelHeight;
        while (!TargetTickCount.HasValue)
        {
            var needed = isVertical
                ? labelStyle.MeasureHighestString(labels.Texts, paint).Height
                : NumericTickLabels.MeasureWidest(in labels, labelStyle, paint);
            if (!(needed > room))
            {
                break;
            }

            room = needed;
            var positions = GeneratePositions(range, axisLength, room);
            labels = NumericTickLabels.Create(positions, LabelFormatter, isShared ? known : NumericTickLabels.None, !isVertical);
        }

        return labels;
    }

    /// <summary>Generates major tick positions.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="axisLength">The axis length in pixels.</param>
    /// <param name="room">The room for each label along the axis, which a wanted number of ticks overrides.</param>
    /// <returns>The positions, from low to high.</returns>
    private double[] GeneratePositions(in CoordinateRange range, PixelLength axisLength, float room)
    {
        var labelWidth = TargetTickCount.HasValue
            ? axisLength.Length / (TargetTickCount.Value + 1)
            : Math.Max(MinimumTickSpacing, room * (1 / (float)TickDensity));
        return TickSpacingCalculator.GenerateTickPositions(range, axisLength, labelWidth);
    }

    /// <summary>Gets the minor tick positions in view.</summary>
    /// <param name="majorPositions">The major tick positions.</param>
    /// <param name="visibleRange">The visible coordinate range.</param>
    /// <param name="reserved">Room for the positions, which is used when there are few enough.</param>
    /// <returns>The minor tick positions.</returns>
    private ReadOnlySpan<double> GetMinorPositions(double[] majorPositions, scoped in CoordinateRange visibleRange, Span<double> reserved)
    {
        if (GetEvenMinorTicks() is { } minorPerMajor)
        {
            var count = EvenlySpacedMinorTickGenerator.Collect(majorPositions, in visibleRange, minorPerMajor, reserved);
            if (count <= reserved.Length)
            {
                return reserved[..count];
            }
        }

        var made = MinorTickGenerator.GetMinorTicks(majorPositions, visibleRange);
        return made as double[] ?? [.. made];
    }

    /// <summary>Creates the visible major and minor ticks from their positions and labels.</summary>
    /// <param name="majorTicks">The positions and labels of the major ticks.</param>
    /// <param name="visibleRange">The visible coordinate range.</param>
    /// <returns>The ordered major and minor ticks.</returns>
    private Tick[] GenerateFinalTicks(NumericTickLabels majorTicks, in CoordinateRange visibleRange)
    {
        var (positions, labels, _) = majorTicks;
        var retainedPositions = IntegerTicksOnly ? Array.FindAll(positions, IsInteger) : positions;
        var minorPositions = GetMinorPositions(retainedPositions, visibleRange, stackalloc double[MostMinorTicksOnStack]);
        var ticks = new Tick[positions.Length + minorPositions.Length];
        var count = 0;
        for (int i = 0; i < positions.Length; i++)
        {
            var position = positions[i];
            if (!visibleRange.Contains(position) || (IntegerTicksOnly && !IsInteger(position)))
            {
                continue;
            }

            ticks[count] = Tick.Major(position, labels[i]);
            count++;
        }

        foreach (var minorPosition in minorPositions)
        {
            if (!visibleRange.Contains(minorPosition))
            {
                continue;
            }

            ticks[count] = Tick.Minor(minorPosition);
            count++;
        }

        // Every tick is normally in view, so the array is seldom copied.
        return count == ticks.Length ? ticks : ticks.AsSpan(0, count).ToArray();
    }

    /// <summary>Stores defaults used by this tick generator.</summary>
    private static class Defaults
    {
        /// <summary>The default number of minor divisions between major ticks.</summary>
        public const int MinorTickCount = 5;
    }
}
