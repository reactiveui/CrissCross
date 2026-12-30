// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
#else
using CrissCross.Avalonia.UI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ControlResourceLimits</c>.</summary>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>Checks the tick limit keeps any positive number and refuses the rest.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task MaximumGaugeTicks_KeepsPositiveNumbers() =>
        await Assert.That(static () => Gen.Int[1, int.MaxValue].Sample(static value =>
        {
            var limits = new ControlResourceLimits { MaximumGaugeTicks = value };
            return Every.One(
                limits.MaximumGaugeTicks == value,
                Refuses(static () => new ControlResourceLimits { MaximumGaugeTicks = 0 }));
        })).ThrowsNothing();

    /// <summary>Gets whether making limits throws.</summary>
    /// <param name="make">Makes the limits.</param>
    /// <returns><see langword="true"/> when the value was refused.</returns>
    private static bool Refuses(Func<ControlResourceLimits> make)
    {
        try
        {
            _ = make();
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }
}
