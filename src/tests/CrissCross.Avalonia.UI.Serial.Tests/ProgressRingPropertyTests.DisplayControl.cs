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

/// <summary>Tests for <c>ProgressRing</c>.</summary>
public sealed partial class ProgressRingPropertyTests
{
    /// <summary>Checks the ring's angle is the progress as part of a circle, held within one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Ring_TurnsWithItsProgress()
    {
        const int Beyond = 150;

        Gen.Select(Gen.Int[-Beyond, Beyond], Gen.Bool, Drawn.Of).Sample(
            static (progress, isIndeterminate) =>
            {
                const double perPercent = 3.6;
                const double almostTurn = 359;
                const double full = 100;
                var ring = new ExposedRing { Progress = progress, IsIndeterminate = isIndeterminate };
                var expected = Math.Clamp(progress, 0, full) * perPercent;
                expected = progress >= full ? almostTurn : expected;
                var isTurned = ring.EngAngle.CompareTo(expected) == 0;
                ring.EngAngle = 0;
                ring.Update();
                return isTurned && ring.EngAngle.CompareTo(expected) == 0 && ring.IsActive == isIndeterminate;
            },
            threads: 1);

        await Assert.That(new ProgressRing().IsActive).IsFalse();
    }
}
