// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <content>A generator that is asked more than once.</content>
public sealed partial class FinancialTickGeneratorPropertyTests
{
    /// <summary>The most questions one generator is asked.</summary>
    private const int MostQuestions = 6;

    /// <summary>The furthest a later question moves the view, in dates.</summary>
    private const int FurthestShift = 3;

    /// <summary>The size of the larger text.</summary>
    private const float LargeText = 24;

    /// <summary>Gets a question that often repeats the one before it, so answers that were kept are used.</summary>
    private static Gen<Question> Questions { get; } = Gen.Select(
        Gen.Int[0, FurthestShift],
        Gen.Bool,
        Gen.Bool,
        Gen.Bool,
        Gen.Bool,
        static (shift, halved, large, bold, upright) => new Question(shift, halved, large, bold, upright));

    /// <summary>
    /// Checks a generator that has answered before gives each later question the ticks that a new generator gives it,
    /// whatever moved, resized or changed its text in between.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Regenerate_AfterEarlierQuestions_AnswersAsANewGeneratorDoes()
    {
        using var paint = Paint.NewDisposablePaint();
        var checks = PropertyCheck.Holds(Gen.Select(Views, Questions.Array[1, MostQuestions], Drawn.Of), input =>
        {
            var ((dates, low, high, length), questions) = input;
            FinancialTickGenerator asked = new(dates);
            foreach (var question in questions)
            {
                LabelStyle style = new() { Bold = question.Bold };
                if (question.Large)
                {
                    style.FontSize = LargeText;
                }

                CoordinateRange range = new(low + question.Shift, high + question.Shift);
                var edge = question.Upright ? Edge.Left : Edge.Bottom;
                PixelLength size = new(question.Halved ? length / (1 + 1) : length);
                FinancialTickGenerator fresh = new(dates);

                asked.Regenerate(range, edge, size, paint, style);
                fresh.Regenerate(range, edge, size, paint, style);
                if (!asked.Ticks.AsSpan().SequenceEqual(fresh.Ticks))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A question for a generator that has been asked before.</summary>
    /// <param name="Shift">How many dates the view has moved.</param>
    /// <param name="Halved">Whether the axis is half as long.</param>
    /// <param name="Large">Whether the text is larger.</param>
    /// <param name="Bold">Whether the text is bold.</param>
    /// <param name="Upright">Whether the axis runs up the side.</param>
    private readonly record struct Question(int Shift, bool Halved, bool Large, bool Bold, bool Upright);
}
