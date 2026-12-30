// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the numbers behind a public enum, which compiled callers and saved settings depend on.</summary>
internal static class EnumContract
{
    /// <summary>Checks an enum holds exactly the named values, numbered from zero in order.</summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <param name="names">The names in order, separated by spaces.</param>
    /// <returns>The number of inputs checked.</returns>
    internal static long Holds<TEnum>(string names)
        where TEnum : struct, Enum
    {
        var expected = names.Split(' ');
        return PropertyCheck.Holds(
            Gen.Enum<TEnum>(),
            value => Enum.GetNames<TEnum>().Length == expected.Length
                && value.ToString() == expected[Convert.ToInt32(value, CultureInfo.InvariantCulture)]);
    }
}
