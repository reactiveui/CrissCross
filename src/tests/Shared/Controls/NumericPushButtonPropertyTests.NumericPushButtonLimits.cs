// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using Ui = CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using Ui = CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NumericPushButton</c>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>The largest magnitude sampled.</summary>
    internal const int LimitSpan = 100;

    /// <summary>The largest number of values set in one sample.</summary>
    private const int Most = 8;

    /// <summary>Verifies a rejected value is put back without being announced, even when the old one is outside the limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RejectedValues_AreNotAnnounced()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[-LimitSpan, LimitSpan].Array[1, Most].Sample(
                static values =>
                {
                    // Zero, the starting value, is below this minimum, so the button starts at the minimum.
                    const int Minimum = 10;
                    using var button = new Ui.NumericPushButton { Minimum = Minimum };
                    var announced = 0;
                    button.ValueChanged += (_, _) => announced++;
                    var current = Minimum;
                    var expected = 0;
                    foreach (var value in values)
                    {
                        button.Value = value;
                        if (value != current && value >= Minimum)
                        {
                            current = value;
                            expected++;
                        }

                        if (!DoubleComparison.AreClose(button.Value, current))
                        {
                            return false;
                        }
                    }

                    return announced == expected;
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }
}
