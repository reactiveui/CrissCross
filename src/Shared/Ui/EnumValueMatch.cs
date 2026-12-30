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

/// <summary>Checks a bound enum value against the enum value a converter parameter holds.</summary>
internal static class EnumValueMatch
{
    /// <summary>Compares the two values.</summary>
    /// <typeparam name="TEnum">The enum type both values must have.</typeparam>
    /// <param name="value">The bound value.</param>
    /// <param name="parameter">The expected value.</param>
    /// <returns>Whether the two values are equal.</returns>
    /// <exception cref="ArgumentException"><paramref name="value"/> or <paramref name="parameter"/> is not the expected enum type.</exception>
    internal static bool Matches<TEnum>(object? value, object? parameter)
        where TEnum : Enum
    {
        if (value is not TEnum valueEnum)
        {
            throw new ArgumentException($"{nameof(value)} is not type: {typeof(TEnum)}");
        }

        if (parameter is not TEnum parameterEnum)
        {
            throw new ArgumentException($"{nameof(parameter)} is not type: {typeof(TEnum)}");
        }

        return EqualityComparer<TEnum>.Default.Equals(valueEnum, parameterEnum);
    }
}
