// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Data;

namespace CrissCross.Reactive.WinUI.UI.Converters;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Data;

namespace CrissCross.WinUI.UI.Converters;
#elif REACTIVELIST_REACTIVE
using System.Windows.Data;

namespace CrissCross.Reactive.WPF.UI.Converters;
#else
using System.Windows.Data;

namespace CrissCross.WPF.UI.Converters;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public sealed partial class RangeConstrainedDoubleToDoubleConverter
{
    /// <summary>The minimum property.</summary>
    private static readonly DependencyProperty _minProperty = DependencyProperty.Register(
        nameof(Min),
        typeof(double),
        typeof(RangeConstrainedDoubleToDoubleConverter),
        new(0.0));

    /// <summary>The maximum property.</summary>
    private static readonly DependencyProperty _maxProperty = DependencyProperty.Register(
        nameof(Max),
        typeof(double),
        typeof(RangeConstrainedDoubleToDoubleConverter),
        new(1.0));

    /// <summary>Gets or sets determines the minimum of the parameters.</summary>
    /// <value>
    /// The minimum.
    /// </value>
    public double Min
    {
        get => (double)GetValue(_minProperty);
        set => SetValue(_minProperty, value);
    }

    /// <summary>Gets or sets determines the maximum of the parameters.</summary>
    /// <value>
    /// The maximum.
    /// </value>
    public double Max
    {
        get => (double)GetValue(_maxProperty);
        set => SetValue(_maxProperty, value);
    }

    /// <summary>Reads a number typed with either a comma or a full stop as the decimal separator.</summary>
    /// <param name="text">The typed text.</param>
    /// <returns>The number, or null when the text is not a number. "NaN" is not a number.</returns>
    internal static double? ParseNumber(string text) =>
        double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !double.IsNaN(result)
            ? result
            : null;
}
