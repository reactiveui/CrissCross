// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using RenderManager = CrissCross.Plot.Rendering.RenderManager;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>RenderManager</c>.</summary>
public sealed partial class RenderManagerPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<RenderManager>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>RenderManager</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(RenderManager o, in SettingValues values, List<string> problems)
    {
        Expect(
            problems,
            "RenderManager.DisableAxisLimitsChangedEventOnNextRender",
            values.Flag,
            x => o.DisableAxisLimitsChangedEventOnNextRender = x,
            () => o.DisableAxisLimitsChangedEventOnNextRender);
        Expect(problems, "RenderManager.EnableRendering", values.Flag, x => o.EnableRendering = x, () => o.EnableRendering);
        Expect(problems, "RenderManager.EnableEvents", values.Flag, x => o.EnableEvents = x, () => o.EnableEvents);
        Expect(problems, "RenderManager.ClearCanvasBeforeEachRender", values.Flag, x => o.ClearCanvasBeforeEachRender = x, () => o.ClearCanvasBeforeEachRender);
    }
}
