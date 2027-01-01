// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlFormattingHelper"/>.</summary>
public sealed class HtmlFormattingHelperTests
{
    /// <summary>Checks taking one line off the text of a table cell keeps the other line, if it has one.</summary>
    /// <param name="cell">The markup of the cell.</param>
    /// <param name="format">The line to take off.</param>
    /// <param name="expected">The decoration that is left.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Arguments("<u>a</u>", TextFormatType.Underline, "none")]
    [Arguments("<u><s>a</s></u>", TextFormatType.Underline, "line-through")]
    [Arguments("<s>a</s>", TextFormatType.Strikethrough, "none")]
    [Arguments("<u><s>a</s></u>", TextFormatType.Strikethrough, "underline")]
    public async Task Toggle_InATableCell_KeepsTheOtherLine(string cell, TextFormatType format, string expected)
    {
        var source = $"<table><tr><td>{cell}</td></tr></table>";
        var start = HtmlTextProjection.Create(source, ControlResourceLimits.Default).GetTextOffset(source.IndexOf(">a<", StringComparison.Ordinal) + 1);

        var toggled = HtmlFormattingHelper.Toggle(source, start, 1, format, ControlResourceLimits.Default);

        await Assert.That(toggled.Applied).IsFalse();
        await Assert.That(toggled.Content).Contains($"<span style=\"text-decoration:{expected}\">a</span>");
    }
}
