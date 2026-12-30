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

/// <summary>Value hook of <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The hook raises the changed event only when the value differs from the old one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnValueChanged_ReportsOnlyARealChange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, 5], Gen.Int[0, 5], Drawn.Of).Sample(
                static (value, old) =>
                {
                    ReportingRating rating = new() { Value = value };
                    var reported = 0;
                    rating.ValueChanged += (_, _) => reported++;
                    rating.Report(old);
                    return reported == (value == old ? 0 : 1);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>A rating whose value hook the test can call.</summary>
    private sealed class ReportingRating : RatingControl
    {
        /// <summary>Reports a change from an old value.</summary>
        /// <param name="old">The old value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Report(double old) => OnValueChanged(old);
    }
}
