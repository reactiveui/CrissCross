// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PartCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IMultiThreadedPlotControl</c>.</summary>
public sealed class IMultiThreadedPlotControlPropertyTests
{
    /// <summary>Checks a control shared between threads can be locked and released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThreadedControls_AreLockedAndReleased()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, PartCases.Most], static count =>
        {
            var ok = true;
            foreach (var control in new IMultiThreadedPlotControl[] { new CountingLocks() })
            {
                for (var index = 0; index < count; index++)
                {
                    control.Lock();
                    ok &= !control.TryLock();
                    control.IsLocked();
                    control.IsEntered();
                    control.UnLock();
                    ok &= control.TryLock();
                    control.UnLock();
                }
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
