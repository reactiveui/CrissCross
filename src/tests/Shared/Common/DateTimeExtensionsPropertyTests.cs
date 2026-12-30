// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <see cref="DateTimeExtensions"/>.</summary>
#if CRISSCROSS_WINUI
public sealed class DateTimeExtensionsPropertyTests
#else
public sealed class DateTimeExtensionsPropertyTests
#endif
{
    /// <summary>The furthest instant from the epoch generated, in milliseconds.</summary>
    private const long Furthest = 5_000_000_000_000;

    /// <summary>Verifies every timestamp counts whole units from the epoch, toward zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Timestamps_CountWholeUnitsFromTheEpoch()
    {
        Gen.Select(Gen.Long[-Furthest, Furthest], Gen.Int[-14, 14], Drawn.Of).Sample(static (milliseconds, hours) =>
        {
            var instant = DateTimeOffset.UnixEpoch.AddMilliseconds(milliseconds).ToOffset(TimeSpan.FromHours(hours));
            var ticks = instant.UtcTicks - DateTimeOffset.UnixEpoch.UtcTicks;
            return instant.GetTimestamp() == ticks / TimeSpan.TicksPerSecond
                && instant.GetMillisTimestamp() == ticks / TimeSpan.TicksPerMillisecond
                && instant.GetMicroTimestamp() == ticks / TimeSpan.TicksPerMicrosecond;
        });
        await Task.CompletedTask;
    }
}
