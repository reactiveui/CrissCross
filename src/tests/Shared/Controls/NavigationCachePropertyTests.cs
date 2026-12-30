// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>NavigationCache</c> reuses pages.</summary>
public sealed class NavigationCachePropertyTests
{
    /// <summary>Verifies each cache mode decides whether a later visit builds the page again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_BuildsOncePerTypeUnlessDisabled()
    {
        Gen.Select(Gen.Enum<NavigationCacheMode>(), Gen.Int[0, 1].Array[1, 20], Drawn.Of).Sample(static (mode, visits) =>
        {
            Type[] pages = [typeof(int), typeof(string)];
            var cache = new NavigationCache();
            var built = 0;
            var shown = new Dictionary<Type, object>();
            foreach (var visit in visits)
            {
                var type = pages[visit];
                var page = cache.Remember(type, mode, () =>
                {
                    built++;
                    return new object();
                })!;
                if (shown.TryGetValue(type, out var earlier)
                    && ReferenceEquals(earlier, page) == (mode == NavigationCacheMode.Disabled))
                {
                    return false;
                }

                shown[type] = page;
            }

            return built == (mode == NavigationCacheMode.Disabled ? visits.Length : shown.Count);
        });
        Gen.Enum<NavigationCacheMode>().Sample(static mode =>
            new NavigationCache().Remember(null, mode, static () => throw new InvalidOperationException()) is null);
        await Task.CompletedTask;
    }
}
