// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Generates what a user does: where the pointer is, which key, and when.</summary>
internal static class UserActionInputs
{
    /// <summary>The furthest a pointer is from the corner, either way.</summary>
    private const int Reach = 10_000;

    /// <summary>Gets a click.</summary>
    internal static Gen<Click> Clicks => Gen.Select(
        Gen.Int[-Reach, Reach],
        Gen.Int[-Reach, Reach],
        Moments,
        static (x, y, when) => new Click(new(x, y), when));

    /// <summary>Gets a key press.</summary>
    internal static Gen<Press> Keys => Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 8], Moments, static (name, when) => new Press(new Key(name), when));

    /// <summary>Gets a moment.</summary>
    private static Gen<DateTimeOffset> Moments => Gen.Long[1, DateTime.MaxValue.Ticks - 1].Select(static ticks => new DateTimeOffset(ticks, TimeSpan.Zero));

    /// <summary>A click.</summary>
    /// <param name="Pixel">Where.</param>
    /// <param name="When">When.</param>
    internal readonly record struct Click(Pixel Pixel, DateTimeOffset When)
    {
        /// <summary>Describes the click the same way under every culture, for the report of a failed property.</summary>
        /// <returns>The description.</returns>
        public override string ToString() => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Click {{ Pixel = {Pixel}, When = {When:O} }}");
    }

    /// <summary>A key press.</summary>
    /// <param name="Key">The key.</param>
    /// <param name="When">When.</param>
    internal readonly record struct Press(Key Key, DateTimeOffset When)
    {
        /// <summary>Describes the press the same way under every culture, for the report of a failed property.</summary>
        /// <returns>The description.</returns>
        public override string ToString() => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Press {{ Key = {Key}, When = {When:O} }}");
    }
}
