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

/// <summary>Scales a progress indicator's thickness to one eighth of its height.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class ProgressThicknessConverter : IValueConverter
{
    /// <summary>Provides the fallback progress indicator thickness.</summary>
    private const double DefaultThickness = 12D;

    /// <summary>Provides the height divisor used to calculate progress indicator thickness.</summary>
    private const double HeightDivisor = 8D;

    /// <summary>Calculates the thickness from the supplied height.</summary>
    /// <param name="value">The height as a double, in device-independent pixels.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>One eighth of the height, or 12 if the source is not a finite double of zero or more.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        ConverterValues.ThicknessForHeight(value, HeightDivisor, DefaultThickness);

    /// <summary>Leaves the source height unchanged when thickness changes.</summary>
    /// <param name="value">The target thickness. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
