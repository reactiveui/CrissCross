// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Indicator = CrissCross.Reactive.WPF.UI.Controls.ProcessValueIndicator;
#else
using Indicator = CrissCross.WPF.UI.Controls.ProcessValueIndicator;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the process value indicator's text for the debugger.</summary>
public sealed partial class ProcessValueIndicatorPropertyTests
{
    /// <summary>Verifies any label leads the text, and only an empty one gives the type's name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DebuggerDisplay_StartsWithTheLabel()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static label =>
                {
                    const double Maximum = 10D;
                    Indicator indicator = new() { State = new(label, 1D, "bar", 0D, Maximum) };
                    var trimmed = label.Trim();
                    var expected = trimmed.Length == 0 ? "ProcessValueIndicator" : $"{trimmed}: {indicator.DisplayText}";
                    return indicator.DebuggerDisplay == expected;
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }
}
