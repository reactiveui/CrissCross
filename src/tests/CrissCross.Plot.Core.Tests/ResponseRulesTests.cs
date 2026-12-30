// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity.UserActionResponses;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the rules that turn user actions into commands.</summary>
public sealed class ResponseRulesTests
{
    /// <summary>Verifies an absent command is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentArguments_Throw()
    {
        using (Assert.Multiple())
        {
            await Assert.That(static () =>
            {
                PointerPositionState state = default;
                _ = ResponseRules.SingleClick(ref state, default, null!, null!, null!);
            }).Throws<ArgumentNullException>();
            await Assert.That(static () =>
            {
                PointerPositionState state = default;
                _ = ResponseRules.KeyPress(ref state, default, null!, null!, null!);
            }).Throws<ArgumentNullException>();
            await Assert.That(static () =>
            {
                DoubleClickState state = default;
                _ = ResponseRules.DoubleClick(ref state, default, TimeSpan.Zero, null!, null!, null!);
            }).Throws<ArgumentNullException>();
        }
    }
}
