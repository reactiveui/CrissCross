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

/// <summary>Tests for <c>RichPageRegion</c>.</summary>
public sealed class RichPageRegionPropertyTests
{
    /// <summary>Checks page fields take the page and the total, and other fields keep their text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PageFields_TakeOnlyTheNumbersTheyName()
    {
        string[] names = ["PAGE", "NUMPAGES", "DATE"];

        Gen.Select(Gen.Int[0, names.Length - 1], Gen.Int[1, 50], Gen.Int[1, 50], Drawn.Of).Sample(
            (index, page, total) =>
            {
                string[] shown = [$"{page}", $"{total}", "x"];
                return RichPageRegion.RenderFields($"<span data-page-field=\"{names[index]}\">x</span>", page, total)
                    == $"<span data-page-field=\"{names[index]}\">{shown[index]}</span>";
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichPageRegion.RenderFields("<frameset></frameset>", 1, 1)).IsEmpty();
    }
}
