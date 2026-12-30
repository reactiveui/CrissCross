// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.Arc;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.Arc;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Arc</c>.</summary>
public sealed partial class ArcPropertyTests
{
    /// <summary>The degrees of a circle.</summary>
    private const int Circle = 360;

    /// <summary>The largest side tried.</summary>
    private const int LargestSide = 300;

    /// <summary>Checks any angles and size give a shape which stays inside the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CreateDefiningGeometry_StaysInsideTheControl() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Circle], Gen.Int[0, Circle], Gen.Int[1, LargestSide], Drawn.Of).Sample(
            static (start, end, side) =>
            {
                ProbeArc arc = new() { StartAngle = start, EndAngle = end, Width = side, Height = side };
                using ControlHost host = new(arc);
                var geometry = arc.Define();
                return geometry is not null && geometry.Bounds.Width <= side + 1 && geometry.Bounds.Height <= side + 1;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>An arc which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeArc: {StartAngle} to {EndAngle}")]
    private sealed class ProbeArc : Library
    {
        /// <summary>Makes the shape.</summary>
        /// <returns>The shape.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal global::Avalonia.Media.Geometry? Define() => CreateDefiningGeometry();
    }
}
