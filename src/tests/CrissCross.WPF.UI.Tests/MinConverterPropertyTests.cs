// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the smallest value is chosen.</summary>
public sealed class MinConverterPropertyTests
{
    /// <summary>The longest generated list.</summary>
    private const int LongestList = 20;

    /// <summary>Verifies the result is the smallest value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesTheSmallestValue()
    {
        Gen.Int.Array[1, LongestList].Sample(static values =>
        {
            var converter = new MinConverter();
            var boxed = new object[values.Length];
            var smallest = int.MaxValue;
            for (var i = 0; i < values.Length; i++)
            {
                boxed[i] = values[i];
                smallest = Math.Min(smallest, values[i]);
            }

            return (int)converter.Convert(boxed, typeof(int), null!, CultureInfo.InvariantCulture) == smallest
                && converter.ConvertBack(0, [], null!, CultureInfo.InvariantCulture)[0] == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
