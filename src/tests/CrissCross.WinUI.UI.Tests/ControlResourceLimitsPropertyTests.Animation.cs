// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ControlResourceLimits</c>.</summary>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>Only a positive number of animation pixels is taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumAnimationPixels_TakesPositiveNumbersOnly() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Long,
            static pixels =>
            {
                try
                {
                    return new ControlResourceLimits { MaximumAnimationPixels = pixels }.MaximumAnimationPixels == pixels && pixels > 0;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return pixels <= 0;
                }
            })).IsGreaterThan(0);
}
