// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>NumericPushButton</c>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>The largest magnitude sampled.</summary>
    internal const int LimitSpanForNumericPushButtonLimits = 100;

    /// <summary>Verifies a missing limit allows any number on that side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsWithinLimits_TreatsAMissingLimitAsNone()
    {
        var number = Gen.Int[-LimitSpanForNumericPushButtonLimits, LimitSpanForNumericPushButtonLimits];
        Gen.Select(number, number.Nullable(), number.Nullable(), Drawn.Of).Sample(
            static (value, minimum, maximum) =>
                Ui.NumericPushButton.IsWithinLimits(value, minimum, maximum)
                    == ((minimum is null || value >= minimum) && (maximum is null || value <= maximum))
                && !Ui.NumericPushButton.IsWithinLimits(double.NaN, minimum, maximum));
        await Task.CompletedTask;
    }
}
