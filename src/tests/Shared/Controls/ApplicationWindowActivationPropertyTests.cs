// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <c>ApplicationWindowActivation</c>.</summary>
public sealed class ApplicationWindowActivationPropertyTests
{
    /// <summary>The registered window is returned exactly when no window of the type exists.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ResolveMissingWindow_FollowsWhetherAWindowOfTheTypeExists() =>
        await Assert.That(static () => Gen.Bool.Array[0, 5].Sample(static kinds =>
        {
            var windows = Array.ConvertAll(kinds, static isText => isText ? (object)"window" : 1);
            var found = ApplicationWindowActivation.ResolveMissingWindow<string, object>(windows, new Services());
            return found is null == Array.Exists(kinds, static isText => isText);
        })).ThrowsNothing();

    /// <summary>Provides a window for any request.</summary>
    private sealed class Services : IServiceProvider
    {
        /// <inheritdoc />
        public object? GetService(Type serviceType) => this;
    }
}
