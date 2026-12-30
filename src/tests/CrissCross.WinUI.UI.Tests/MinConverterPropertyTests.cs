// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="MinConverter"/>.</summary>
public sealed class MinConverterPropertyTests
{
    /// <summary>The result is one of the values and no value is smaller.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesTheSmallestValue() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Int.Array[1, 8],
            static values =>
            {
                var result = (int)new MinConverter().Convert(Array.ConvertAll(values, static value => (object)value), null);
                return Array.IndexOf(values, result) >= 0 && Array.TrueForAll(values, value => result <= value);
            }) > 0).IsTrue();
}
