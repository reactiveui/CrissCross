// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="LinePatternEffects"/>.</summary>
public sealed class LinePatternEffectsPropertyTests
{
    /// <summary>The longest dash.</summary>
    private const int LongestDash = 12;

    /// <summary>The widest line.</summary>
    private const int WidestLine = 6;

    /// <summary>Checks a line drawn with the shared effect looks like one drawn with an effect of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_DrawsThePattern()
    {
        var dash = Gen.Int[1, LongestDash];
        var own = Gen.Select(dash, dash, dash, static (on, off, phase) => new LinePattern([on, off], phase, "own"));
        var patterns = Gen.OneOf(Gen.OneOf(LinePattern.GetAllPatterns()), own, Gen.Const(default(LinePattern)));
        var checks = PropertyCheck.Holds(Gen.Select(patterns, Gen.Int[1, WidestLine], Drawn.Of), static input =>
        {
            var (pattern, width) = input;
            var shared = Draw(LinePatternEffects.Of(pattern), width);
            var alone = Draw(pattern.GetPathEffect(), width);
            return shared.AsSpan().SequenceEqual(alone);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a built-in pattern gives the same effect each time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_BuiltInPattern_IsMadeOnce()
    {
        foreach (var pattern in LinePattern.GetAllPatterns())
        {
            await Assert.That(ReferenceEquals(LinePatternEffects.Of(pattern), LinePatternEffects.Of(pattern))).IsTrue();
        }
    }

    /// <summary>Draws a line across the scratch surface.</summary>
    /// <param name="effect">The effect of the line.</param>
    /// <param name="width">The width of the line.</param>
    /// <returns>The colors of the picture.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static SKColor[] Draw(SKPathEffect effect, float width) => ScratchSurface.Draw((canvas, paint) =>
    {
        const float Middle = ScratchSurface.Side / 2F;
        paint.Color = Colors.Black;
        paint.IsStroke = true;
        paint.StrokeWidth = width;
        paint.SKPathEffect = effect;
        canvas.DrawLine(0, Middle, ScratchSurface.Side, Middle, paint.SKPaint);
    });
}
