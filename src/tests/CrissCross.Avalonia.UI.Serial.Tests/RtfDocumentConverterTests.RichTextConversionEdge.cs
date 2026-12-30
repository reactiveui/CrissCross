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

/// <summary>Tests for <c>RtfDocumentConverter</c>.</summary>
public sealed partial class RtfDocumentConverterTests
{
    /// <summary>Checks the cell borders and alignment words are read into styles.</summary>
    /// <param name="words">The cell words.</param>
    /// <param name="expected">A part of the style that must be read.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("\\clbrdrt\\brdrdot", "dotted")]
    [Arguments("\\clbrdrt\\brdrnil", "none")]
    [Arguments("\\clbrdrt\\brdrnone", "none")]
    [Arguments("\\clvertalb", "vertical-align:bottom")]
    public async Task CellWords_AreRead(string words, string expected)
    {
        var html = RtfDocumentConverter.ToHtml($"{{\\rtf1 \\trowd{words}\\cellx1000 \\intbl a\\cell\\row}}");

        await Assert.That(html).Contains(expected);
    }

    /// <summary>Checks a row that reuses the last definition keeps its borders.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RepeatedRowDefinition_KeepsItsBorders()
    {
        var html = RtfDocumentConverter.ToHtml("{\\rtf1 \\trowd\\clbrdrt\\brdrdash\\cellx1000 \\intbl a\\cell\\row \\intbl b\\cell\\row}");

        // Two borders split the markup into three parts.
        await Assert.That(html.Split("dashed")).Count().IsEqualTo(PartsAroundTwoBorders);
    }

    /// <summary>Checks a cell merged downwards takes the bottom border of its last part.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task VerticallyMergedCell_TakesTheLowestBorder()
    {
        var html = RtfDocumentConverter.ToHtml(
            "{\\rtf1 \\trowd\\clvmgf\\cellx1000 \\intbl a\\cell\\row \\trowd\\clvmrg\\clbrdrb\\brdrdb\\cellx1000 \\intbl \\cell\\row}");

        await Assert.That(html).Contains("border-bottom");
        await Assert.That(html).Contains("rowspan=\"2\"");
    }

    /// <summary>Checks a carriage return written as a character reference adds nothing to Rich Text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CarriageReturnReference_IsNotWritten() =>
        await Assert.That(RtfDocumentConverter.ToRtf("<pre>a&#13;b</pre>")).Contains("ab");
}
