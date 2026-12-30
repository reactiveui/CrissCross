// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ThumbRate = CrissCross.Reactive.WinUI.UI.Controls.ThumbRate;
using ThumbRateState = CrissCross.Reactive.WinUI.UI.Controls.ThumbRateState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ThumbRate = CrissCross.WinUI.UI.Controls.ThumbRate;
using ThumbRateState = CrissCross.WinUI.UI.Controls.ThumbRateState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the event of <see cref="ThumbRate"/>.</summary>
public sealed partial class ThumbRatePropertyTests
{
    /// <summary>StateChanged is raised once for each change of the state, and not when the same state is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StateChanged_IsRaisedOnceForEachChange() =>
        await Assert.That(static () => Gen.Enum<ThumbRateState>().Array[0, 20].Sample(
                static states =>
                {
                    var control = new ThumbRate();
                    var raised = 0;
                    control.StateChanged += (_, _) => raised++;
                    var last = control.State;
                    var expected = 0;
                    foreach (var state in states)
                    {
                        control.State = state;
                        expected += state == last ? 0 : 1;
                        last = state;
                        if (control.State != state || raised != expected)
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 40,
                threads: 1)).ThrowsNothing();
}
