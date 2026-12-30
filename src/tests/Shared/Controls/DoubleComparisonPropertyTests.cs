// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>DoubleComparison</c>.</summary>
public sealed class DoubleComparisonPropertyTests
{
    /// <summary>The comparison works both ways round and holds for equal numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreClose_IsSymmetricAndReflexive() =>
        await Assert.That(static () => Gen.Select(Gen.Double.Special, Gen.Double.Special, Drawn.Of).Sample(static (left, right) =>
            DoubleComparison.AreClose(left, left)
            && DoubleComparison.AreClose(left, right) == Swapped(right, left))).ThrowsNothing();

    /// <summary>Compares two numbers that are already in the other order.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether they are close.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Swapped(double first, double second) => DoubleComparison.AreClose(first, second);
}
