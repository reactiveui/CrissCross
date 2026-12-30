// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.InteractiveItemCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>IHasInteractiveHandles</c>.</summary>
public sealed class IHasInteractiveHandlesTests
{
    /// <summary>Checks a part cannot be grabbed while its item is hidden, or from far away.</summary>
    /// <param name="name">The part.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(InteractiveItemCases), nameof(InteractiveItemCases.GetNames))]
    public async Task Part_IsOnlyGrabbedWhereItShows(string name)
    {
        var grab = Grabs[name];
        using var plot = new Plot();
        var item = grab.Add(plot);
        var interactive = (IHasInteractiveHandles)item;

        await Assert.That(interactive.GetHandle(InteractiveItemCases.Around(new(-InteractiveItemCases.Outside, InteractiveItemCases.Outside)))).IsNull();

        item.IsVisible = false;
        await Assert.That(interactive.GetHandle(InteractiveItemCases.Around(grab.At))).IsNull();
    }
}
