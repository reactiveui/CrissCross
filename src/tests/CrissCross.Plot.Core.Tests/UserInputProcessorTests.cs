// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Testing;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>UserInputProcessor</c>.</summary>
public sealed class UserInputProcessorTests
{
    /// <summary>Checks the short forms of the drag settings leave both directions free.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortDragSettings_LeaveDirectionsFree()
    {
        var control = InteractionCases.Open();
        var processor = control.UserInputProcessor;

        processor.LeftClickDragPan(true);
        processor.RightClickDragZoom(true);
        var free = InteractionCases.Locks(processor);
        processor.LeftClickDragPan(true, false);
        processor.RightClickDragZoom(true, false);
        var held = InteractionCases.Locks(processor);
        processor.DoubleLeftClickBenchmark(false);
        var without = new List<IUserActionResponse>(processor.UserActionResponses).FindAll(static response => response is DoubleClickBenchmark).Count;
        processor.DoubleLeftClickBenchmark(true);
        var with = new List<IUserActionResponse>(processor.UserActionResponses).FindAll(static response => response is DoubleClickBenchmark).Count;

        await Assert.That(free).IsEqualTo(Drawn.Of(false, false, false, false));
        await Assert.That(held).IsEqualTo(Drawn.Of(false, true, false, true));
        await Assert.That(Drawn.Of(without, with)).IsEqualTo(Drawn.Of(0, 1));
    }
}
