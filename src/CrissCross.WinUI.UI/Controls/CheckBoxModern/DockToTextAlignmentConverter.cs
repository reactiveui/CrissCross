// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Dock To Text Alignment Converter.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public sealed partial class DockToTextAlignmentConverter : IValueConverter
{
    /// <summary>Converts the specified value.</summary>
    /// <param name="value">The value.</param>
    /// <param name="targetType">Type of the target.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="language">The language.</param>
    /// <returns>TextAlignment value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, string language) =>
        ConverterValues.AlignmentOf(value);

    /// <summary>Converts the back.</summary>
    /// <param name="value">The value.</param>
    /// <param name="targetType">Type of the target.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="language">The language.</param>
    /// <returns>Dock value.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, string language) => value is TextAlignment textAlignment
        ? textAlignment switch
            {
                TextAlignment.Left => Dock.Left,
                TextAlignment.Right => Dock.Right,
                _ => Dock.Left,
            }
        : Dock.Left;
}
