// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the event of <see cref="RatingControl"/>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The value is kept within the stars, and ValueChanged is raised once for each change of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueChanged_IsRaisedOnceForEachChange() =>
        await Assert.That(static () => Gen.Int[-3, 12].Array[0, 20].Sample(
                static values =>
                {
                    var control = new RatingControl();
                    var raised = 0;
                    control.ValueChanged += (_, _) => raised++;
                    var last = 0D;
                    var expected = 0;
                    foreach (var value in values)
                    {
                        control.Value = value;
                        var limited = Math.Clamp(value, 0D, control.MaxRating);
                        expected += DoubleComparison.AreClose(limited, last) ? 0 : 1;
                        last = limited;
                        if (!DoubleComparison.AreClose(control.Value, limited) || raised != expected)
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 40,
                threads: 1)).ThrowsNothing();
}
