// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.InteractiveItemCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IHasInteractiveHandles</c>.</summary>
public sealed class IHasInteractiveHandlesPropertyTests
{
    /// <summary>Checks a dragged part follows the pointer, and the rest of the item stays where it was.</summary>
    /// <param name="name">The part.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(InteractiveItemCases), nameof(InteractiveItemCases.GetNames))]
    public async Task DraggedPart_FollowsThePointer(string name)
    {
        var grab = Grabs[name];
        var positions = Gen.Int[-InteractiveItemCases.MaximumPosition, InteractiveItemCases.MaximumPosition];
        var checks = PropertyCheck.Holds(Gen.Select(positions, positions, Drawn.Of), target =>
        {
            using var plot = new Plot();
            var item = grab.Add(plot);
            var interactive = (IHasInteractiveHandles)item;
            var to = new Coordinates(target.First, target.Second);
            if (interactive.GetHandle(InteractiveItemCases.Around(grab.At)) is not { } handle)
            {
                return false;
            }

            interactive.PressHandle(handle);
            interactive.MoveHandle(handle, to);
            interactive.ReleaseHandle(handle);
            return InteractiveItemCases.IsSame(item.GetAxisLimits(), grab.GetExpected(to));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
