// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MouseDragPan</c>.</summary>
public sealed partial class MouseDragPanPropertyTests
{
    /// <summary>Checks replacing a response leaves at most one of its kind, the one given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_LeavesOnlyTheNewResponse()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, SharedReadRulesCases.Largest], Gen.Bool, Drawn.Of), static input =>
        {
            var control = MockPlotControl.Create();
            var processor = control.UserInputProcessor;
            for (var index = 0; index < input.First; index++)
            {
                processor.AddResponse(new MouseDragPan(StandardMouseButtons.Left));
            }

            var added = input.Second ? new MouseDragPan(StandardMouseButtons.Right) : null;
            processor.Replace(added);
            var held = new List<IUserActionResponse>(processor.UserActionResponses).FindAll(static response => response is MouseDragPan);
            return added is null ? held.Count == 0 : held.Count == 1 && ReferenceEquals(held[0], added);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
