// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="RenderManagerState"/> through the manager that holds it.</summary>
public sealed class RenderManagerStatePropertyTests
{
    /// <summary>The most drawings.</summary>
    private const int Most = 4;

    /// <summary>Checks forgetting the last drawing leaves the number of drawings alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Forget_KeepsTheCount()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Bool.Array[1, Most], static run =>
        {
            using var plot = new Plot();
            var manager = plot.RenderManager;
            return Array.TrueForAll(run, forget =>
            {
                var before = new RenderManagerState(manager.LastRender, manager.RenderCount, manager.IsRendering);
                if (forget)
                {
                    manager.ForgetLastRender();
                    return manager.RenderCount == before.RenderCount && manager.LastRender == default;
                }

                plot.RenderInMemory();
                return manager.RenderCount > before.RenderCount && !manager.IsRendering && !before.IsRendering;
            });
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
