// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlFormattingRemover"/>.</summary>
public sealed class HtmlFormattingRemoverTests
{
    /// <summary>Checks an empty selection changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remove_OfNothing_KeepsTheSource()
    {
        const string Source = "<b>word</b>";

        await Assert.That(HtmlFormattingRemover.Remove(Source, 1, 0, ControlResourceLimits.Default)).IsEqualTo(Source);
        await Assert.That(HtmlFormattingRemover.Remove(string.Empty, 0, 1, ControlResourceLimits.Default)).IsEqualTo(string.Empty);
    }

    /// <summary>Checks a selected link keeps its target while bold text around it loses the bold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remove_KeepsLinks()
    {
        var result = HtmlFormattingRemover.Remove("<b><a href=\"x\">word</a></b>", 0, "word".Length, ControlResourceLimits.Default);

        await Assert.That(result).IsEqualTo("<a href=\"x\">word</a>");
    }
}
