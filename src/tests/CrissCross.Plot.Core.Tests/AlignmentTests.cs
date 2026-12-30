// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Alignment</c>.</summary>
public sealed class AlignmentTests
{
    /// <summary>Checks every alignment maps to the side it names.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Alignments_NameTheirSide()
    {
        foreach (var alignment in Enum.GetValues<Alignment>())
        {
            var name = alignment.ToString();
            var expected = SKTextAlign.Center;
            if (name.EndsWith("Left", StringComparison.Ordinal))
            {
                expected = SKTextAlign.Left;
            }
            else if (name.EndsWith("Right", StringComparison.Ordinal))
            {
                expected = SKTextAlign.Right;
            }

            await Assert.That(alignment.ToSKTextAlign()).IsEqualTo(expected);
        }

        await Assert.That(AlignmentExtensions.AlignmentMatrix.RowCount).IsEqualTo(AlignmentExtensions.AlignmentMatrix.ColumnCount);
    }
}
