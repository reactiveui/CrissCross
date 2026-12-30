// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the typed tracking request.</summary>
public sealed class TrackingRequestPropertyTests
{
    /// <summary>Verifies every request names its type argument.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TargetType_IsTheTypeArgument()
    {
        Gen.Int[1, 4].Sample(static _ =>
            new TrackingRequest<int>().TargetType == typeof(int)
            && new TrackingRequest<TrackedModel>().TargetType == typeof(TrackedModel));
        await Task.CompletedTask;
    }
}
