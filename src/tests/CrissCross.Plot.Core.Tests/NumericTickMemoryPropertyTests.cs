// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ticks remembered for a number axis.</summary>
public sealed class NumericTickMemoryPropertyTests
{
    /// <summary>The number of different questions.</summary>
    private const int Different = 4;

    /// <summary>The most questions asked.</summary>
    private const int Most = 10;

    /// <summary>Checks the last two answers are found, and nothing older.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_KnowsTheLastTwoAnswers()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Different].Array[0, Most], static questions =>
        {
            var memory = NumericTickMemory.None;
            List<NumericTickRequest> asked = [];
            List<Tick[]> answers = [];
            foreach (var question in questions)
            {
                NumericTickRequest request = new(new(0, question), question, default, default);
                var expected = LastOf(asked, answers, request);
                if (!ReferenceEquals(NumericTickMemory.Find(in memory, in request), expected))
                {
                    return false;
                }

                Tick[] made = [Tick.Minor(question)];
                memory = NumericTickMemory.Add(in memory, in request, made, NumericTickLabels.None);
                asked.Add(request);
                answers.Add(made);
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks nothing is found before anything is asked, not even for an empty question.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_BeforeAnything_IsNull() =>
        await Assert.That(NumericTickMemory.Find(NumericTickMemory.None, default)).IsNull();

    /// <summary>Finds the answer among the last two.</summary>
    /// <param name="asked">The questions asked.</param>
    /// <param name="answers">Their answers.</param>
    /// <param name="request">The question.</param>
    /// <returns>The answer, or <see langword="null"/>.</returns>
    private static Tick[]? LastOf(List<NumericTickRequest> asked, List<Tick[]> answers, in NumericTickRequest request)
    {
        for (var index = asked.Count - 1; index >= Math.Max(0, asked.Count - 1 - 1); index--)
        {
            if (asked[index] == request)
            {
                return answers[index];
            }
        }

        return null;
    }
}
