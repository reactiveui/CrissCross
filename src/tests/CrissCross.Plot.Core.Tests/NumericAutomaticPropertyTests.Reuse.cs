// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <content>A generator that is asked more than once.</content>
public sealed partial class NumericAutomaticPropertyTests
{
    /// <summary>The most questions one generator is asked.</summary>
    private const int MostQuestions = 6;

    /// <summary>The furthest a later question moves the view.</summary>
    private const int FurthestShift = 2;

    /// <summary>The size of the larger text.</summary>
    private const float LargeText = 24;

    /// <summary>The number of minor spaces in a finer axis.</summary>
    private const int FinerSpaces = 10;

    /// <summary>Gets a question that often repeats one before it, so answers that were kept are used.</summary>
    private static Gen<Question> Questions { get; } = Gen.Select(
        Gen.Int[0, FurthestShift],
        Gen.Bool,
        Gen.Bool,
        Gen.Bool,
        Gen.Bool,
        static (shift, large, upright, finer, integersOnly) => new Question(shift, large, upright, finer, integersOnly));

    /// <summary>
    /// Checks a generator that has answered before gives each later question the ticks that a new generator gives it,
    /// whatever moved or changed in between.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Regenerate_AfterEarlierQuestions_AnswersAsANewGeneratorDoes()
    {
        using var paint = Paint.NewDisposablePaint();
        var checks = PropertyCheck.Holds(Gen.Select(Axes, Questions.Array[1, MostQuestions], Drawn.Of), input =>
        {
            var ((start, length, _), questions) = input;
            NumericAutomatic asked = new();
            foreach (var question in questions)
            {
                NumericAutomatic fresh = new();
                Ask(asked, question, start, length, paint);
                Ask(fresh, question, start, length, paint);
                if (!asked.Ticks.AsSpan().SequenceEqual(fresh.Ticks))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets up a generator for a question and asks it.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="question">The question.</param>
    /// <param name="start">The start of the axis.</param>
    /// <param name="length">The length of the axis.</param>
    /// <param name="paint">The paint that measures the labels.</param>
    private static void Ask(NumericAutomatic generator, in Question question, double start, double length, Paint paint)
    {
        LabelStyle style = new();
        if (question.Large)
        {
            style.FontSize = LargeText;
        }

        generator.IntegerTicksOnly = question.IntegersOnly;
        generator.MinorTickGenerator = new EvenlySpacedMinorTickGenerator(question.Finer ? FinerSpaces : 1);
        CoordinateRange range = new(start + question.Shift, start + question.Shift + length);
        generator.Regenerate(range, question.Upright ? Edge.Left : Edge.Bottom, new(AxisLength), paint, style);
    }

    /// <summary>A question for a generator that has been asked before.</summary>
    /// <param name="Shift">How far the view has moved.</param>
    /// <param name="Large">Whether the text is larger.</param>
    /// <param name="Upright">Whether the axis runs up the side.</param>
    /// <param name="Finer">Whether there are minor ticks.</param>
    /// <param name="IntegersOnly">Whether only integers are kept.</param>
    private readonly record struct Question(int Shift, bool Large, bool Upright, bool Finer, bool IntegersOnly);
}
