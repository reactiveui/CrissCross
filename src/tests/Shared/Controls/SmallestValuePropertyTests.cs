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

/// <summary>Checks the rules of <c>SmallestValue</c>.</summary>
public sealed class SmallestValuePropertyTests
{
    /// <summary>The value given back is the smallest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_IsTheMinimum() =>
        await Assert.That(static () => Gen.Int.Array[1, 8].Sample(static values =>
            Equals(SmallestValue.Of(Array.ConvertAll(values, static value => (object)value)), SmallestOf(values)))).ThrowsNothing();

    /// <summary>Finds the smallest number the plain way.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The smallest.</returns>
    private static int SmallestOf(int[] values)
    {
        var smallest = int.MaxValue;
        foreach (var value in values)
        {
            smallest = Math.Min(smallest, value);
        }

        return smallest;
    }
}
