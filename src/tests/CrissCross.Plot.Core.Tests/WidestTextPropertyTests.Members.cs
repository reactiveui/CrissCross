// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>WidestText</c>.</summary>
public sealed class WidestTextPropertyTests
{
    /// <summary>Checks two widest labels are equal exactly when their text and width are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextAndWidth_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.String[0, Four], Whole, static (a, b) => new TextCase(a, b)), static input =>
        {
            var item = new WidestText(input.Text, new(input.Size));
            return item == new WidestText(input.Text, new(input.Size)) && item != item with { Width = new(input.Size + 1) } && item != item with { Text = $"{input.Text}x" }
                && item.Text == input.Text && Exactly.Same(item.Width.Length, input.Size);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A label and a size.</summary>
    /// <param name="Text">The label.</param>
    /// <param name="Size">The size.</param>
    private readonly record struct TextCase(string Text, int Size);
}
