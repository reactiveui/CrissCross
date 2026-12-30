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

/// <summary>Converts a navigation back-button setting to a visibility value for a binding.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class BackButtonVisibilityToVisibilityConverter : IValueConverter
{
    /// <summary>Collapses the button for unsupported input or an explicit collapsed setting.</summary>
    /// <param name="value">The back-button visibility setting.</param>
    /// <param name="targetType">The expected binding target type. The converter does not use it.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. Visibility does not depend on it.</param>
    /// <returns>Collapsed for an invalid input or a collapsed setting; visible for all other settings.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        ConverterValues.BackButtonVisibility(value);

    /// <summary>Leaves the back-button setting unchanged when the target changes.</summary>
    /// <param name="value">The target visibility. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
