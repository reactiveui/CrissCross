// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ProcessValueIndicator = CrissCross.Reactive.WinUI.UI.Controls.ProcessValueIndicator;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ProcessValueIndicator = CrissCross.WinUI.UI.Controls.ProcessValueIndicator;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ProcessValueIndicator</c>.</summary>
public sealed partial class ProcessValueIndicatorPropertyTests
{
    /// <summary>The top of the scale.</summary>
    private const double Top = 10D;

    /// <summary>Each new state is passed to the indicator once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnStateChanged_IsToldEachNewState() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[0, 3].Array[1, 6],
            static (_, picks) =>
            {
                ProcessValueState?[] states = [null, new("a", 0D, "m", 0D, Top), new("b", 0D, "m", 0D, Top), new("c", 0D, "m", 0D, Top)];
                var indicator = new ToldIndicator();
                foreach (var pick in picks)
                {
                    indicator.State = states[pick];
                    if (!ReferenceEquals(indicator.Last, states[pick]))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Records what the protected method is told.</summary>
    private sealed class ToldIndicator : ProcessValueIndicator
    {
        /// <summary>Gets the last state passed to the method.</summary>
        internal ProcessValueState? Last { get; private set; }

        /// <inheritdoc/>
        protected override void OnStateChanged(ProcessValueState? state)
        {
            Last = state;
            base.OnStateChanged(state);
        }
    }
}
