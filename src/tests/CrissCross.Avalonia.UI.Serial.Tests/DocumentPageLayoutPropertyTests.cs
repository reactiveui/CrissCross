// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocumentPageLayout</c>.</summary>
public sealed class DocumentPageLayoutPropertyTests
{
    /// <summary>Checks every line is on a page, in order, however the lines break.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PageLayout_KeepsEveryLine()
    {
        Gen.Select(Gen.Int[0, 3], Gen.Bool, Gen.Bool, Drawn.Of).Array[0, 8].Sample(
            static shapes =>
            {
                var lines = new DocumentPageLayout.MeasuredLine[shapes.Length];
                var total = 0.0;
                for (var i = 0; i < shapes.Length; i++)
                {
                    var (height, before, after) = shapes[i];
                    lines[i] = new(i, i + 1, height, before, after);
                    total += height;
                }

                var pages = DocumentPageLayout.Create(lines, ShortPage);
                var covered = 0.0;
                var end = 0;
                foreach (var page in pages)
                {
                    if (page.Start > page.End || page.End < end)
                    {
                        return false;
                    }

                    covered += page.Height;
                    end = page.End;
                }

                return pages.Count > 0 && Math.Abs(covered - total) < double.Epsilon && end == shapes.Length;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DocumentPageLayout.Create([], 1).Count).IsEqualTo(1);
    }
}
