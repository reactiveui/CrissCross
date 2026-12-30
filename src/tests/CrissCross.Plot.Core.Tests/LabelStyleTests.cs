// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks finding the largest of several strings.</summary>
public sealed class LabelStyleTests
{
    /// <summary>The tallest of the strings.</summary>
    private const string Tallest = "a\nb\nc";

    /// <summary>The widest of the strings.</summary>
    private const string Widest = "WWWWWW";

    /// <summary>The strings compared, with the widest twice.</summary>
    private static readonly string[] _strings = ["i", Widest, Tallest, Widest];

    /// <summary>The result when there is nothing to compare.</summary>
    private static readonly TextExtent _nothing = new(string.Empty, 0);

    /// <summary>Checks choosing another font name discards a typeface given before, and the same name keeps it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontName_Changed_DiscardsTheGivenTypeface()
    {
        var typeface = Fonts.GetTypeface(Fonts.Default, false, false);
        LabelStyle style = new() { Font = typeface };

        style.FontName = string.Concat(style.FontName);
        var kept = style.Font;
        style.FontName = Fonts.Monospace + Fonts.Monospace;

        await Assert.That(kept).IsSameReferenceAs(typeface);
        await Assert.That(style.Font).IsNull();
    }

    /// <summary>The first of the widest strings, or the tallest, is found with its size.</summary>
    /// <param name="byHeight">Whether heights are compared.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task FindLargestText_FindsTheFirstLargest(bool byHeight)
    {
        LabelStyle style = new();
        using var paint = Paint.NewDisposablePaint();

        var actual = LabelStyle.FindLargestText(style, _strings, paint, byHeight);

        using (Assert.Multiple())
        {
            await Assert.That(actual.Text).IsEqualTo(byHeight ? Tallest : Widest);
            await Assert.That(actual.Extent).IsGreaterThan(0);
        }
    }

    /// <summary>No strings give an empty string and zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindLargestText_Nothing_IsEmpty()
    {
        using var paint = Paint.NewDisposablePaint();
        LabelStyle style = new();

        await Assert.That(LabelStyle.FindLargestText(style, [], paint, true)).IsEqualTo(_nothing);
    }
}
