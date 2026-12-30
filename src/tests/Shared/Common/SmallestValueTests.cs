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

/// <summary>Checks the value that <c>SmallestValue</c> picks.</summary>
public sealed class SmallestValueTests
{
    /// <summary>No values is an error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_NoValues_Throws() =>
        await Assert.That(static () => SmallestValue.Of([])).Throws<InvalidOperationException>();

    /// <summary>The first of equal smallest values is the one returned.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_EqualSmallestValues_GivesTheFirst()
    {
        object first = 1;
        object second = 1;
        object larger = int.MaxValue;

        await Assert.That(ReferenceEquals(SmallestValue.Of([larger, first, second]), first)).IsTrue();
    }

    /// <summary>The result is one of the values and none is smaller.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_AnyNumbers_GivesTheSmallest()
    {
        const int most = 20;
        Gen.Int.Array[1, most].Sample(static numbers =>
        {
            var values = new object[numbers.Length];
            var smallest = int.MaxValue;
            for (var index = 0; index < numbers.Length; index++)
            {
                values[index] = numbers[index];
                smallest = Math.Min(smallest, numbers[index]);
            }

            return (int)SmallestValue.Of(values) == smallest;
        });

        await Task.CompletedTask;
    }
}
