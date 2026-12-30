// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.ProgressRing;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.ProgressRing;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ProgressRing</c>.</summary>
public sealed partial class ProgressRingPropertyTests
{
    /// <summary>The whole of the progress scale.</summary>
    private const int Whole = 100;

    /// <summary>Checks the end of the arc can be worked out again and grows with the progress.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UpdateProgressAngle_FollowsTheProgress() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Whole], Gen.Int[0, Whole], Drawn.Of).Sample(
            static (first, second) =>
            {
                ProbeRing ring = new() { Progress = Math.Min(first, second) };
                ring.Update();
                var low = ring.EngAngle;
                ring.Progress = Math.Max(first, second);
                ring.Update();
                return ring.EngAngle >= low;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A ring which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeRing: {Progress}")]
    private sealed class ProbeRing : Library
    {
        /// <summary>Works out the end of the arc.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Update() => UpdateProgressAngle();
    }
}
