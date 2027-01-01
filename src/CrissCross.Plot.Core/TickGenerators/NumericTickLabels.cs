// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>The labels made for some positions along a number axis.</summary>
/// <param name="Positions">The positions, from low to high.</param>
/// <param name="Texts">The label of each position.</param>
/// <param name="Widths">The width of each label, or NaN where it was not measured. It is empty when no width is wanted.</param>
internal readonly record struct NumericTickLabels(double[] Positions, string[] Texts, float[] Widths)
{
    /// <summary>Gets no labels.</summary>
    internal static NumericTickLabels None => new([], [], []);

    /// <summary>Labels some positions, and takes over each label that was already made for the same position, with its width.</summary>
    /// <param name="positions">The positions, from low to high.</param>
    /// <param name="formatter">Writes a label.</param>
    /// <param name="known">The labels made before.</param>
    /// <param name="hasWidths">Whether the labels will be measured.</param>
    /// <returns>The labels.</returns>
    internal static NumericTickLabels Create(double[] positions, Func<double, string> formatter, in NumericTickLabels known, bool hasWidths)
    {
        // The labels stay the same while an axis moves by less than the space between two of them.
        var knowsWidths = known.Widths.Length == known.Positions.Length;
        if ((knowsWidths || !hasWidths) && positions.AsSpan().SequenceEqual(known.Positions))
        {
            return known;
        }

        var texts = new string[positions.Length];
        var widths = hasWidths ? new float[positions.Length] : [];
        var next = 0;
        for (var i = 0; i < positions.Length; i++)
        {
            var isKnown = MoveTo(known.Positions, positions[i], ref next);
            texts[i] = isKnown ? known.Texts[next] : formatter(positions[i]);
            if (hasWidths)
            {
                widths[i] = isKnown && knowsWidths ? known.Widths[next] : float.NaN;
            }
        }

        return new(positions, texts, widths);
    }

    /// <summary>Moves on to a position in a list of positions.</summary>
    /// <param name="positions">The positions, from low to high.</param>
    /// <param name="wanted">The position to move to.</param>
    /// <param name="place">The place to start at. Receives the place of the first position that is not lower.</param>
    /// <returns>Whether the wanted position is at that place.</returns>
    internal static bool MoveTo(double[] positions, double wanted, ref int place)
    {
        while (place < positions.Length && positions[place] < wanted)
        {
            place++;
        }

        return place < positions.Length && ExactComparison.AreEqual(positions[place], wanted);
    }

    /// <summary>Finds the width of the widest label, and measures only the labels whose width is not known yet.</summary>
    /// <param name="labels">The labels, which keep the widths found.</param>
    /// <param name="style">The style the labels are drawn with.</param>
    /// <param name="paint">The paint used to measure.</param>
    /// <returns>The width, or zero without labels.</returns>
    internal static float MeasureWidest(in NumericTickLabels labels, LabelStyle style, Paint paint)
    {
        var widest = 0F;
        for (var i = 0; i < labels.Texts.Length; i++)
        {
            if (float.IsNaN(labels.Widths[i]))
            {
                labels.Widths[i] = style.MeasureSize(labels.Texts[i], paint).Width;
            }

            widest = Math.Max(widest, labels.Widths[i]);
        }

        return widest;
    }
}
