// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>ControlsServices</c>.</summary>
public sealed class ControlsServicesPropertyTests
{
    /// <summary>The provider given last is the one kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_KeepsTheLastProvider() =>
        await Assert.That(static () => Gen.Int[1, 4].Sample(
            static count =>
            {
                Provider last = new();
                for (var i = 0; i < count; i++)
                {
                    last = new();
                    ControlsServices.Initialize(last);
                }

                return ReferenceEquals(ControlsServices.ControlsServiceProvider, last);
            },
            threads: 1)).ThrowsNothing();

    /// <summary>A provider that provides nothing.</summary>
    private sealed class Provider : IServiceProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => null;
    }
}
