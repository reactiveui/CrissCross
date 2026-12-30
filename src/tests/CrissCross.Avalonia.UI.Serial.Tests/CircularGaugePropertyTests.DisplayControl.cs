// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Arc = CrissCross.Reactive.Avalonia.UI.Controls.Arc;
#else
using CrissCross.Avalonia.UI.Controls;
using Arc = CrissCross.Avalonia.UI.Controls.Arc;
#endif
using static CrissCross.Avalonia.UI.Tests.DisplayControlPropertyFixtures;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>Checks a gauge draws a tick and label for each division, with finite places.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Gauge_DrawsItsDivisions()
    {
        Gen.Select(Gen.Int[0, 6], Gen.Int[0, 6], Gen.Int[-Side, Side], Drawn.Of).Sample(Draws, iter: DisplayControlPropertyFixtures.Samples, threads: 1);

        await Assert.That(Draws(0, 0, 0)).IsTrue();
    }
}
