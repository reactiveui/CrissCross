// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="DepthGuard"/>.</summary>
public sealed class DepthGuardPropertyTests
{
    /// <summary>The levels between two checks of the stack.</summary>
    private const int Spacing = 64;

    /// <summary>The deepest level of a sample, which fits the 1 MB stack of a Windows thread.</summary>
    private const int DeepestSample = 500;

    /// <summary>Checks the stack is checked once in every run of sixty four levels, and ordinary depths pass.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Steps_ComeOnceEverySixtyFourLevels() =>
        await Assert.That(static () => Gen.Int[0, DeepestSample].Sample(static depth =>
        {
            var steps = 0;
            for (var level = depth; level < depth + Spacing; level++)
            {
                steps += DepthGuard.IsStep(level) ? 1 : 0;
            }

            return steps == 1 && DepthGuard.CanReach(depth);
        })).ThrowsNothing();
}
