// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>
/// The last two sets of ticks made for a number axis. Each drawing asks twice: once to measure the axis along the whole figure,
/// and once for the data area that is left.
/// </summary>
/// <param name="Latest">The question asked last.</param>
/// <param name="LatestTicks">The ticks for the question asked last, or null before anything is asked.</param>
/// <param name="Earlier">The question asked before that.</param>
/// <param name="EarlierTicks">The ticks for the question asked before that, or null when there was none.</param>
/// <param name="Labels">The labels made last.</param>
internal readonly record struct NumericTickMemory(
    NumericTickRequest Latest,
    Tick[]? LatestTicks,
    NumericTickRequest Earlier,
    Tick[]? EarlierTicks,
    NumericTickLabels Labels)
{
    /// <summary>Gets the memory of a generator that has not been asked.</summary>
    internal static NumericTickMemory None => new(default, null, default, null, NumericTickLabels.None);

    /// <summary>Finds the ticks of a question that was asked before.</summary>
    /// <param name="memory">What is remembered.</param>
    /// <param name="asked">The question.</param>
    /// <returns>The ticks, or null when they have to be made.</returns>
    internal static Tick[]? Find(in NumericTickMemory memory, in NumericTickRequest asked)
    {
        if (memory.LatestTicks is not null && memory.Latest == asked)
        {
            return memory.LatestTicks;
        }

        return memory.EarlierTicks is not null && memory.Earlier == asked ? memory.EarlierTicks : null;
    }

    /// <summary>Remembers a new answer and lets go of the oldest one.</summary>
    /// <param name="memory">What is remembered.</param>
    /// <param name="asked">The question.</param>
    /// <param name="ticks">The ticks.</param>
    /// <param name="labels">The labels of the major ticks.</param>
    /// <returns>What is remembered from now on.</returns>
    internal static NumericTickMemory Add(in NumericTickMemory memory, in NumericTickRequest asked, Tick[] ticks, in NumericTickLabels labels) =>
        new(asked, ticks, memory.Latest, memory.LatestTicks, labels);
}
