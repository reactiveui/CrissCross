// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Property tests for <see cref="SettingsBinding"/>.</summary>
public sealed class SettingsBindingPropertyTests
{
    /// <summary>The largest number of a sample.</summary>
    private const double Largest = 1_000_000;

    /// <summary>The cultures a number is written in.</summary>
    private static readonly Gen<CultureInfo> Cultures = Gen.OneOf(
        Gen.Const(CultureInfo.InvariantCulture),
        Gen.Const(CultureInfo.GetCultureInfo("en-US")),
        Gen.Const(CultureInfo.GetCultureInfo("de-DE")),
        Gen.Const(CultureInfo.GetCultureInfo("fr-FR")));

    /// <summary>Checks any number comes back from the text a culture writes it as.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Numbers_ComeBackFromTheirText()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Double[-Largest, Largest], Cultures, static (number, culture) => new Written<double>(number, culture)),
            static input =>
            {
                var text = SettingsBinding.Format(input.Value, input.Culture);
                return SettingsBinding.TryParse(SettingKind.Number, text, input.Culture, out var value)
                    && value is double read
                    && BitConverter.DoubleToInt64Bits(read) == BitConverter.DoubleToInt64Bits(input.Value);
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a size is taken exactly when the number is not negative, and a count exactly when it is above zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SizesAndCounts_AreTakenOnlyInTheirRange()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Int[-1000, 1000], Cultures, static (number, culture) => new Written<int>(number, culture)),
            static input =>
            {
                var text = SettingsBinding.Format(input.Value, input.Culture);
                var isSize = SettingsBinding.TryParse(SettingKind.Size, text, input.Culture, out var size);
                var isCount = SettingsBinding.TryParse(SettingKind.Count, text, input.Culture, out var count);
                var isOptional = SettingsBinding.TryParse(SettingKind.OptionalCount, text, input.Culture, out var optional);
                return isSize == input.Value >= 0
                    && isCount == input.Value > 0
                    && isOptional == isCount
                    && (!isSize || size is double)
                    && (!isCount || (count is int whole && whole == input.Value && Equals(optional, count)));
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any text is taken as it is by a text setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_IsTakenAsItIs()
    {
        var checks = PropertyCheck.Holds(Gen.String, static text =>
            SettingsBinding.TryParse(SettingKind.Text, text, CultureInfo.InvariantCulture, out var value) && Equals(value, text));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A value and the culture it is written in.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="Value">The value.</param>
    /// <param name="Culture">The culture.</param>
    private readonly record struct Written<T>(T Value, CultureInfo Culture);
}
