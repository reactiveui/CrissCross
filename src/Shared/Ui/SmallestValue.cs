// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Picks the smallest of several bound values.</summary>
internal static class SmallestValue
{
    /// <summary>Compares the values with the default object comparer.</summary>
    /// <param name="values">The values. Supply at least one mutually comparable value.</param>
    /// <returns>The smallest value, or the first of equal smallest values.</returns>
    /// <exception cref="InvalidOperationException">No values were supplied.</exception>
    internal static object Of(object[] values)
    {
        if (values.Length == 0)
        {
            throw new InvalidOperationException("At least one value is required.");
        }

        var minimum = values[0];
        for (var index = 1; index < values.Length; index++)
        {
            if (Comparer<object>.Default.Compare(values[index], minimum) < 0)
            {
                minimum = values[index];
            }
        }

        return minimum;
    }
}
