// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Generates numbers, sizes and paddings for the small value types.</summary>
internal static class PrimitiveInputs
{
    /// <summary>The largest ordinary number.</summary>
    private const int Reach = 1000;

    /// <summary>How often an ordinary number is drawn for each odd one.</summary>
    private const int Ordinary = 9;

    /// <summary>Gets any number: whole, endless or no number at all.</summary>
    internal static Gen<float> Numbers => Gen.Int[0, Ordinary].SelectMany(static pick =>
        pick < Ordinary ? Whole : Gen.OneOf(float.NaN, float.PositiveInfinity, float.NegativeInfinity, float.MaxValue, 0F));

    /// <summary>Gets a whole number, which arithmetic keeps exact.</summary>
    internal static Gen<float> Whole => Gen.Int[-Reach, Reach].Select(static value => (float)value);

    /// <summary>Gets a pair of whole lengths that are not negative.</summary>
    internal static Gen<Drawn<float, float>> Sizes => Gen.Select(Gen.Int[0, Reach], Gen.Int[0, Reach], static (width, height) => new Drawn<float, float>(width + width, height + height));

    /// <summary>Gets a padding.</summary>
    internal static Gen<PixelPadding> Paddings => Gen.Select(
        Gen.Int[0, Reach],
        Gen.Int[0, Reach],
        Gen.Int[0, Reach],
        Gen.Int[0, Reach],
        static (left, right, bottom, top) => new PixelPadding(left, right, bottom, top));
}
