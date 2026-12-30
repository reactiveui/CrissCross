// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ProgressRing = CrissCross.Reactive.WinUI.UI.Controls.ProgressRing;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ProgressRing = CrissCross.WinUI.UI.Controls.ProgressRing;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ProgressRing</c>.</summary>
public sealed partial class ProgressRingPropertyTests
{
    /// <summary>The degrees of a full turn.</summary>
    private const double FullTurn = 360D;

    /// <summary>The end angle stays in one turn, grows with the progress and is written again on request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyChangedCallbackAndUpdateProgressAngle_FollowTheProgress() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeRing(),
            Gen.Select(Gen.Int[0, 100], Gen.Int[0, 100], Drawn.Of),
            static (ring, input) =>
            {
                var (first, second) = input;
                ring.Progress = first;
                var low = ring.EngAngle;
                ring.Progress = second;
                var high = ring.EngAngle;
                ring.Update();
                ring.Changed();
                return low is >= 0 and <= FullTurn && high is >= 0 and <= FullTurn && (first <= second ? low <= high : low >= high)
                    && DoubleComparison.AreClose(ring.EngAngle, high);
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeRing : ProgressRing
    {
        /// <summary>Writes the end angle again.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Update() => UpdateProgressAngle();

        /// <summary>Reports a change of the progress.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Changed() => PropertyChangedCallback(this, null!);
    }
}
