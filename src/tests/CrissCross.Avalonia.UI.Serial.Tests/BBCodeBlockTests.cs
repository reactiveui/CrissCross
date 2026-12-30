// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaBBCodeBlockFixtures;
using AvaloniaButton = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockTests
{
    /// <summary>Verifies nested formatting creates the expected span hierarchy.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenNestedFormattingIsProvided_RendersNestedSpans()
    {
        var block = new BBCodeBlock { BBCode = "[b]bold [i]italic[/i][/b]" };
        var hasBoldSpan = false;
        var hasItalicSpan = false;
        var renderedText = GetRenderedText(block.Inlines);

        foreach (var inline in EnumerateInlines(block.Inlines))
        {
            if (inline is not Span span)
            {
                continue;
            }

            hasBoldSpan |= span.FontWeight == FontWeight.Bold;
            hasItalicSpan |= span.FontStyle == FontStyle.Italic;
        }

        await Assert.That(hasBoldSpan).IsTrue();
        await Assert.That(hasItalicSpan).IsTrue();
        await Assert.That(renderedText).IsEqualTo("bold italic");
    }

    /// <summary>A tag that names the document itself renders only what it holds.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenATagNamesTheRoot_RendersItsContent()
    {
        var block = new BBCodeBlock { BBCode = "[root]held[/root]" };

        await Assert.That(GetRenderedText(block.Inlines)).IsEqualTo("held");
    }

    /// <summary>Verifies safe links are interactive and unsafe schemes remain normal text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenLinksUseSafeSchemes_RendersInteractiveButtonsOnlyForSafeLinks()
    {
        var block = new BBCodeBlock { BBCode = "[url=https://example.com]web[/url] [email]user@example.com[/email] [url=javascript:alert(1)]blocked[/url]" };
        var buttonCount = 0;
        foreach (var inline in EnumerateInlines(block.Inlines))
        {
            if (inline is InlineUIContainer { Child: AvaloniaButton })
            {
                buttonCount++;
            }
        }

        await Assert.That(buttonCount).IsEqualTo(ExpectedSafeLinkCount);
        await Assert.That(GetRenderedText(block.Inlines)).Contains("blocked");
    }

    /// <summary>Verifies command links route their complete payload through ICommand.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenCommandLinkIsNavigated_ExecutesPayloadAndUpdatesCommandParameter()
    {
        var command = new AvaloniaBBCodeBlockFixtures.RecordingCommand();
        var block = new BBCodeBlock { Command = command };

        block.Navigate(new("cmd:refresh:all"));

        await Assert.That(command.Parameter).IsEqualTo("refresh:all");
        await Assert.That(block.CommandParameter).IsEqualTo("refresh:all");
    }

    /// <summary>Verifies malformed and unknown markup remains readable rather than throwing.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenMarkupIsMalformed_PreservesReadableText()
    {
        var block = new BBCodeBlock { BBCode = "[b]open [widget]literal[/widget] [/i]" };
        var renderedText = GetRenderedText(block.Inlines);

        await Assert.That(renderedText).Contains("literal");
        await Assert.That(renderedText).Contains("[/i]");
    }

    /// <summary>Verifies links use a transparent surface and the native hyperlink class for both gallery themes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenLinkIsRendered_UsesThemeCompatibleLinkPresentation()
    {
        var block = new BBCodeBlock { BBCode = "[url=cmd:theme-check]check[/url]" };
        AvaloniaButton? button = null;
        foreach (var inline in EnumerateInlines(block.Inlines))
        {
            if (inline is not InlineUIContainer { Child: AvaloniaButton linkButton })
            {
                continue;
            }

            button = linkButton;
            break;
        }

        ArgumentNullException.ThrowIfNull(button);

        await Assert.That(button.Background).IsEqualTo(Brushes.Transparent);
        await Assert.That(button.Classes.Contains("hyperlink")).IsTrue();
    }

    /// <summary>Verifies parameterized, layout, and alias markup render into the expected Avalonia inline tree.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenParameterizedAndLayoutMarkupIsProvided_RendersExpectedInlineProperties()
    {
        var block = new BBCodeBlock { BBCode = "[color=#FF112233]colour[/color][size=18]size[/size][font=Consolas]font[/font][p]paragraph[/p][li]item[/li][br][code]code[/code]" };
        var hasColor = false;
        var hasSize = false;
        var hasFont = false;
        var lineBreaks = 0;

        foreach (var inline in EnumerateInlines(block.Inlines))
        {
            if (inline is Span span)
            {
                hasColor |= span.Foreground is SolidColorBrush;
                hasSize |= Math.Abs(span.FontSize - ExpectedFontSize) <= FontSizeTolerance;
                hasFont |= span.FontFamily is not null;
            }

            if (inline is LineBreak)
            {
                lineBreaks++;
            }
        }

        await Assert.That(hasColor).IsTrue();
        await Assert.That(hasSize).IsTrue();
        await Assert.That(hasFont).IsTrue();
        await Assert.That(lineBreaks).IsGreaterThanOrEqualTo(MinimumLayoutLineBreakCount);
    }

    /// <summary>Verifies external link routing observes the opt-in setting and exposes the selected URI.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Navigate_WhenExternalLinksAreEnabled_RaisesExternalLinkRequested()
    {
        var block = new BBCodeBlock { OpenExternalLinks = true };
        var recorder = new ExternalLinkRecorder();
        block.ExternalLinkRequested += recorder.Record;

        Uri requestedUri = new("https://example.com/path");
        block.Navigate(requestedUri);

        await Assert.That(recorder.RequestedUri).IsSameReferenceAs(requestedUri);
        block.OpenExternalLinks = false;
        recorder.Reset();
        Uri blockedUri = new("https://example.com/blocked");
        block.Navigate(blockedUri);
        await Assert.That(recorder.RequestedUri).IsNull();
    }

    /// <summary>Verifies invalid parameter values and blocked link schemes preserve readable child text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCode_WhenParameterizedValuesAreInvalid_PreservesChildrenWithoutInteractiveLinks()
    {
        var block = new BBCodeBlock { BBCode = "[color=invalid]colour[/color][size=0]size[/size][font= ]font[/font][url=ftp://example.com]link[/url]" };
        var buttonCount = 0;

        foreach (var inline in EnumerateInlines(block.Inlines))
        {
            if (inline is InlineUIContainer { Child: AvaloniaButton })
            {
                buttonCount++;
            }
        }

        await Assert.That(GetRenderedText(block.Inlines)).IsEqualTo("coloursizefontlink");
        await Assert.That(buttonCount).IsEqualTo(ExpectedBlockedLinkCount);
    }
}
