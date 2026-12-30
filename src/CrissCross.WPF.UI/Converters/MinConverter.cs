// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Chooses the smallest value from several binding sources.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class MinConverter : IMultiValueConverter
{
    /// <summary>Compares the source values using the default object comparer.</summary>
    /// <param name="values">The values to compare. Supply at least one mutually comparable value.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>The smallest value, or the first of equal smallest values.</returns>
    /// <exception cref="InvalidOperationException">No values were supplied.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) => SmallestValue.Of(values);

    /// <summary>Skips updates to the source values.</summary>
    /// <param name="value">The target value. It is ignored.</param>
    /// <param name="targetTypes">The unused source property types.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>An array containing a single <see cref="Binding.DoNothing"/> value.</returns>
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        [Binding.DoNothing];
}
