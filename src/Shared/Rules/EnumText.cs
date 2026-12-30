// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Reads enum values from command parameters.</summary>
internal static class EnumText
{
    /// <summary>Reads an enum value from a value of the enum type, its name or its number.</summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The value to read. Names ignore case.</param>
    /// <param name="fallback">The result for null, an unknown name or a number with no member.</param>
    /// <returns>The value read, or <paramref name="fallback"/>.</returns>
    internal static TEnum ParseDefined<TEnum>(object? value, TEnum fallback)
        where TEnum : struct, Enum
    {
        if (value is TEnum typed)
        {
            return typed;
        }

        return Enum.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), true, out TEnum parsed)
            && IsMember(parsed)
            ? parsed
            : fallback;
    }

    /// <summary>Tells whether an enum has a member for a value.</summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when a member has the value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsMember<TEnum>(TEnum value)
        where TEnum : struct, Enum =>
        Enum.IsDefined(value);
}
