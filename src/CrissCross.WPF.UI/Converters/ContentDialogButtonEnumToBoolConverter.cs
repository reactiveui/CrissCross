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

/// <summary>Checks whether a dialog button matches the button specified by the binding.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class ContentDialogButtonEnumToBoolConverter : IValueConverter
{
    /// <summary>Compares the source button with the expected button.</summary>
    /// <param name="value">The source button.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The button the source must match.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>True if the two buttons are equal; otherwise, false.</returns>
    /// <exception cref="ArgumentException"><paramref name="value"/> or <paramref name="parameter"/> is not a dialog button.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        EnumValueMatch.Matches<ContentDialogButton>(value, parameter);

    /// <summary>Leaves the source button unchanged when the target changes.</summary>
    /// <param name="value">The target Boolean. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused expected button.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
