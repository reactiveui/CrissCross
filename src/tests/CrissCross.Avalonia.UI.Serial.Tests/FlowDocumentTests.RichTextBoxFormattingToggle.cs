// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxFormattingToggleFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FlowDocument</c>.</summary>
public sealed partial class FlowDocumentTests
{
    /// <summary>Removes effective formatting from a subset and then restores it.</summary>
    /// <param name="tag">The inherited formatting element.</param>
    /// <param name="format">The formatting command.</param>
    /// <returns>The asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("strong", TextFormatType.Bold)]
    [Arguments("em", TextFormatType.Italic)]
    [Arguments("u", TextFormatType.Underline)]
    [Arguments("s", TextFormatType.Strikethrough)]
    public async Task ToggleFormatting_InheritedSubset_PreservesAdjacentFormatting(string tag, TextFormatType format)
    {
        var document = new FlowDocument();
        document.SetText($"<{tag}>abcdef</{tag}>");

        var applied = document.ToggleFormatting(MiddleOffset, MiddleOffset, format);

        await Assert.That(applied).IsFalse();
        await Assert.That(document.Length).IsEqualTo(AlphabetLength);
        await Assert.That(IsFormatted(document, "ab", format)).IsTrue();
        await Assert.That(IsFormatted(document, "cd", format)).IsFalse();
        await Assert.That(IsFormatted(document, "ef", format)).IsTrue();
        await Assert.That(document.ToggleFormatting(MiddleOffset, MiddleOffset, format)).IsTrue();
        await Assert.That(IsFormatted(document, "cd", format)).IsTrue();
    }

    /// <summary>Removes formatting inherited through multiple nested containers.</summary>
    /// <returns>The asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToggleFormatting_FullInheritedSelection_RemovesEffectiveFormatting()
    {
        var document = new FlowDocument();
        document.SetText("<strong><em>ab</em><a href=\"https://example.com\">cd</a>ef</strong>");

        await Assert.That(document.ToggleFormatting(0, AlphabetLength, TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "ab", TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "ef", TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "ab", TextFormatType.Italic)).IsTrue();
        await Assert.That(document.Text).Contains("href=\"https://example.com\"");
    }

    /// <summary>Overrides word processor styles without removing other decorations.</summary>
    /// <returns>The asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToggleFormatting_InlineStyles_PreservesOtherDecoration()
    {
        var document = new FlowDocument();
        document.SetText("<span style=\"font-weight:bold;font-style:italic;text-decoration:underline line-through\">abcdef</span>");

        await Assert.That(document.ToggleFormatting(MiddleOffset, MiddleOffset, TextFormatType.Underline)).IsFalse();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Underline)).IsFalse();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Strikethrough)).IsTrue();
        await Assert.That(document.ToggleFormatting(MiddleOffset, MiddleOffset, TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Italic)).IsTrue();
        await Assert.That(IsFormatted(document, "ab", TextFormatType.Bold)).IsTrue();
    }

    /// <summary>Formats leaves across table cells while retaining their containers.</summary>
    /// <returns>The asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToggleFormatting_TableAndImage_PreservesStructure()
    {
        var document = new FlowDocument();
        var picture = TestAddresses.ForFile("photo.png");
        document.SetText($"<table><tr><td><a href=\"https://example.com\">ab</a></td><td><img src=\"{picture}\">cd</td></tr></table>");

        await Assert.That(document.ToggleFormatting(0, document.Length, TextFormatType.Italic)).IsTrue();
        await Assert.That(IsFormatted(document, "ab", TextFormatType.Italic)).IsTrue();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Italic)).IsTrue();
        await Assert.That(document.Text).Contains("<table><tr><td><a");
        await Assert.That(document.Text).Contains("</a></td><td>");
        await Assert.That(document.Text).Contains($"src=\"{picture}\"");
        await Assert.That(document.ToggleFormatting(0, document.Length, TextFormatType.Italic)).IsFalse();
        await Assert.That(IsFormatted(document, "ab", TextFormatType.Italic)).IsFalse();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Italic)).IsFalse();
    }

    /// <summary>Removes bold from formatted table cells even when an image is selected.</summary>
    /// <returns>The asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToggleFormatting_AllBoldTableCells_RemovesBold()
    {
        var document = new FlowDocument();
        var picture = TestAddresses.ForFile("photo.png");
        document.SetText($"<table><tr><td><strong>ab</strong></td><td><strong><img src=\"{picture}\">cd</strong></td></tr></table>");

        await Assert.That(document.ToggleFormatting(0, document.Length, TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "ab", TextFormatType.Bold)).IsFalse();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Bold)).IsFalse();
        await Assert.That(document.Text).Contains("<table><tr><td>");
        await Assert.That(document.Text).Contains($"src=\"{picture}\"");
    }

    /// <summary>Formats text inside an element whose name starts like a hidden one.</summary>
    /// <returns>The asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ToggleFormatting_InsideHeaderElement_FormatsTheText()
    {
        var document = new FlowDocument();
        document.SetText("<header>abcdef</header>");

        await Assert.That(document.ToggleFormatting(MiddleOffset, MiddleOffset, TextFormatType.Bold)).IsTrue();
        await Assert.That(IsFormatted(document, "cd", TextFormatType.Bold)).IsTrue();
        await Assert.That(IsFormatted(document, "ab", TextFormatType.Bold)).IsFalse();
        await Assert.That(document.Text).IsEqualTo("<header>ab<strong>cd</strong>ef</header>");
    }
}
