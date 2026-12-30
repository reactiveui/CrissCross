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

/// <summary>Checks whether a bound enum value matches the value in the converter parameter.</summary>
/// <typeparam name="TEnum">The enum type that both values must use.</typeparam>
[DebuggerDisplay("{ToString(),nq}")]
public class EnumToBoolConverter<TEnum> : IValueConverter
    where TEnum : Enum
{
    /// <summary>Compares the source enum value with the expected enum value.</summary>
    /// <param name="value">The source enum value.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The enum value the source must match.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>True if the two enum values are equal; otherwise, false.</returns>
    /// <exception cref="ArgumentException"><paramref name="value"/> or <paramref name="parameter"/> is not the expected enum type.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        EnumValueMatch.Matches<TEnum>(value, parameter);

    /// <summary>Leaves the source enum value unchanged when the target changes.</summary>
    /// <param name="value">The target Boolean. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused expected enum value.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
