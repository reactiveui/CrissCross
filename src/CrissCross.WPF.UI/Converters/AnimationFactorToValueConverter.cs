// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Data;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Scales an animation's final value by its current progress.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class AnimationFactorToValueConverter : IMultiValueConverter
{
    /// <summary>Multiplies the full value by the animation factor.</summary>
    /// <param name="values">Two doubles in order: the full value, then the factor.</param>
    /// <param name="targetType">The target type supplied by WPF. The converter does not use it.</param>
    /// <param name="parameter">Pass <c>negative</c> to reverse the sign of the factor. Other values leave it unchanged.</param>
    /// <param name="culture">The binding culture. It does not affect this calculation.</param>
    /// <returns>The scaled value, or zero when either of the first two entries is not a double.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        AnimationFactors.Scale(values, parameter);

    /// <summary>Declines reverse conversion because a scaled value does not identify both original inputs.</summary>
    /// <param name="value">The target value supplied by WPF. The converter does not read it.</param>
    /// <param name="targetTypes">The requested source types, which do not affect the result.</param>
    /// <param name="parameter">The converter argument, which is ignored.</param>
    /// <param name="culture">The binding culture, which is ignored.</param>
    /// <returns>A single <see cref="Binding.DoNothing"/> marker to leave the source unchanged.</returns>
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        [Binding.DoNothing];
}
