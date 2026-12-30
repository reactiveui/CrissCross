// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Checks whether a dialog button matches the button specified by the binding.</summary>
public sealed partial class ContentDialogButtonEnumToBoolConverter : IValueConverter
{
    /// <summary>Compares the source button with the expected button.</summary>
    /// <param name="value">The source button.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The button the source must match.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>True if the two buttons are equal; otherwise, false.</returns>
    /// <exception cref="ArgumentException"><paramref name="value"/> or <paramref name="parameter"/> is not a <see cref="ContentDialogButton"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, string language) =>
        EnumValueMatch.Matches<ContentDialogButton>(value, parameter);

    /// <summary>Leaves the source value unchanged when the target changes.</summary>
    /// <param name="value">The target Boolean. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused expected button.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        DependencyProperty.UnsetValue;
}
