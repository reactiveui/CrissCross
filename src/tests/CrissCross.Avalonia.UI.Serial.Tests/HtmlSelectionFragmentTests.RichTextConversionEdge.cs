// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextConversionEdgeFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlSelectionFragment</c>.</summary>
public sealed partial class HtmlSelectionFragmentTests
{
    /// <summary>Checks replacing text across the edge of bold text keeps the markup balanced.</summary>
    /// <param name="html">The markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("<b>ab</b>cd")]
    [Arguments("ab<b>cd</b>")]
    public async Task ReplacingAcrossAnElementEdge_KeepsTheOtherText(string html)
    {
        var replaced = HtmlSelectionFragment.Replace(html, 1, "bc".Length, "x");

        await Assert.That(HtmlTextProjection.Create(replaced).Text).IsEqualTo("axd");
        await Assert.That(replaced.Split("<b>").Length).IsEqualTo(replaced.Split("</b>").Length);
    }
}
