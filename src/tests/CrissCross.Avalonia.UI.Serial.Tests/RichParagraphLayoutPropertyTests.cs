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

/// <summary>Tests for <c>RichParagraphLayout</c>.</summary>
public sealed class RichParagraphLayoutPropertyTests
{
    /// <summary>Checks a paragraph with no text starts where its break is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EmptyParagraph_StartsAtItsBreak()
    {
        Gen.Int[0, Samples].Sample(
            static start =>
            {
                var paragraph = new RichParagraphLayout.ParagraphContent([], new(string.Empty, start));
                return paragraph.Start == start && paragraph.End == start;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new RichParagraphLayout.ParagraphContent([], null).Start).IsEqualTo(0);
    }
}
