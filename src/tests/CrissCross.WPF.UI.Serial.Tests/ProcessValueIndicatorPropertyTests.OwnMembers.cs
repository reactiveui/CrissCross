// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>State hook of <c>ProcessValueIndicator</c>.</summary>
public sealed partial class ProcessValueIndicatorPropertyTests
{
    /// <summary>Reporting no state puts the empty reading back over whatever was shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnStateChanged_WithoutAState_ShowsTheEmptyReading()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static label =>
                {
                    ProbedIndicator indicator = new();
                    var empty = indicator.Label;
                    indicator.State = new(label, 1D, string.Empty, 0D, 1D, new() { IsGoodQuality = true });
                    var shown = indicator.Label;
                    indicator.Change(null);

                    // A snapshot keeps its label without the white space around it.
                    return shown == label.Trim() && indicator.Label == empty;
                },
                threads: 1,
                iter: 8);
            return true;
        }
    }

    /// <summary>An indicator whose state hook the test can call.</summary>
    private sealed class ProbedIndicator : ProcessValueIndicator
    {
        /// <summary>Reports a state.</summary>
        /// <param name="state">The state.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(ProcessValueState? state) => OnStateChanged(state);
    }
}
