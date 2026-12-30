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

/// <summary>Checks which of a converted and a stored color component <c>DefinedColorComponent</c> keeps.</summary>
public sealed class DefinedColorComponentTests
{
    /// <summary>A stored component.</summary>
    private const double Stored = 0.25D;

    /// <summary>A component the color does not define leaves the stored one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Or_AnUndefinedComponent_KeepsTheStoredOne() =>
        await Assert.That(DefinedColorComponent.Or(DefinedColorComponent.Undefined, Stored)).IsEqualTo(Stored);

    /// <summary>A defined component, zero included, replaces the stored one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Or_AZeroComponent_ReplacesTheStoredOne() =>
        await Assert.That(DefinedColorComponent.Or(0D, Stored)).IsEqualTo(0D);

    /// <summary>Every component from zero to a full turn replaces the stored one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Or_ADefinedComponent_ReplacesTheStoredOne()
    {
        const double fullTurn = 360D;
        const double slack = 1E-12;
        Gen.Select(Gen.Double[0D, fullTurn], Gen.Double[0D, fullTurn], Drawn.Of).Sample(
            static (converted, stored) => Math.Abs(DefinedColorComponent.Or(converted, stored) - converted) < slack);

        await Task.CompletedTask;
    }
}
