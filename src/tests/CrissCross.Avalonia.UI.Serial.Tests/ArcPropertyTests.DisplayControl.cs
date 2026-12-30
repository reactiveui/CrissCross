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

/// <summary>Tests for <c>Arc</c>.</summary>
public sealed partial class ArcPropertyTests
{
    /// <summary>Checks an arc is large past half a circle and ends on its angles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Arc_SpansItsAngles()
    {
        const int Turn = 360;
        var angle = Gen.Int[0, Turn];

        Gen.Select(angle, angle, Gen.Bool, Drawn.Of).Sample(Spans, iter: DisplayControlPropertyFixtures.Samples, threads: 1);

        await Assert.That(new Arc().IsLargeArc).IsFalse();
    }
}
