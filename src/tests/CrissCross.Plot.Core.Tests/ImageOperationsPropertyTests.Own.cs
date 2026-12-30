// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImageOperations</c>.</summary>
public sealed class ImageOperationsPropertyTests
{
    /// <summary>Checks the element holds the bytes in base 64 with the type, class and style asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetImageHtml_EmbedsTheBytes()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Byte.Array[0, Reach], Gen.String[Gen.Char['a', 'z'], 1, Five], static (bytes, word) => new HtmlCase(bytes, word)), static input =>
        {
            var encoded = Convert.ToBase64String(input.Bytes);
            var plain = CrissCross.Plot.ImageOperations.GetImageHtml(input.Bytes);
            var full = CrissCross.Plot.ImageOperations.GetImageHtml(input.Bytes, input.Word, $"c{input.Word}", $"s{input.Word}");
            var classed = CrissCross.Plot.ImageOperations.GetImageHtml(input.Bytes, input.Word, $"c{input.Word}");
            var typed = CrissCross.Plot.ImageOperations.GetImageHtml(input.Bytes, input.Word);
            return plain.Contains($"data:image/png;base64,{encoded}\"", StringComparison.Ordinal)
                && full.Contains($"data:image/{input.Word};base64,{encoded}\"", StringComparison.Ordinal)
                && full.Contains($"class='c{input.Word}' style='s{input.Word}'", StringComparison.Ordinal)
                && classed.Contains($"class='c{input.Word}' style=''", StringComparison.Ordinal)
                && typed.Contains("class='' style=''", StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Some bytes and a word.</summary>
    /// <param name="Bytes">The bytes.</param>
    /// <param name="Word">The word.</param>
    private readonly record struct HtmlCase(byte[] Bytes, string Word);
}
