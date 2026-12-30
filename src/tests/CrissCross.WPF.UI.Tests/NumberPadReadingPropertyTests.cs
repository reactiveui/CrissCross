// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Properties of <see cref="NumberPadReading{T}"/>.</summary>
public sealed class NumberPadReadingPropertyTests
{
    /// <summary>The value and whether the user changed it are reported as they were given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueAndUserChanged_AreWhatTheyWereGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Double, Drawn.Of).Sample(static (changed, value) =>
        {
            NumberPadReading<double> reading = new(changed, value);
            return reading.UserChanged == changed && reading.Value.CompareTo(value) == 0;
        })).ThrowsNothing();
}
