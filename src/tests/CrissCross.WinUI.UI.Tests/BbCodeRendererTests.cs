// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativeRichTextBlock = Microsoft.UI.Xaml.Controls.RichTextBlock;
using NativeStackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <see cref="BbCodeRenderer"/> creates for particular tags.</summary>
public sealed class BbCodeRendererTests
{
    /// <summary>The font size of the content.</summary>
    private const double FontSize = 14D;

    /// <summary>A width wider than the smallest width of any element that follows the width of the text.</summary>
    private const double AvailableWidth = 640D;

    /// <summary>A second available width.</summary>
    private const double NarrowerWidth = 480D;

    /// <summary>The language of code is told to the pointer, and code without one tells nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_Code_LabelsTheLanguage()
    {
        var named = (NativeTextBlock)((NativeBorder)Block("[code=cs]var a;[/code]")).Child;
        var plain = (NativeTextBlock)((NativeBorder)Block("[code]var a;[/code]")).Child;

        await Assert.That($"{named.Text}|{ToolTipOf(named)}|{ToolTipOf(plain)}").IsEqualTo("var a;|Language: cs|");
    }

    /// <summary>A quote without an author holds only the quoted text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_QuoteWithoutAnAuthor_HasNoAuthorLine()
    {
        var anonymous = (NativeStackPanel)((NativeBorder)Block("[q]quoted[/q]")).Child;
        var named = (NativeStackPanel)((NativeBorder)Block("[quote=Alex]quoted[/quote]")).Child;

        await Assert.That($"{anonymous.Children.Count} {((NativeTextBlock)named.Children[0]).Text}").IsEqualTo("1 Alex wrote:");
    }

    /// <summary>A video with an address that may not be opened shows the address as text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_MediaWithAnUnsupportedAddress_ShowsTheAddress()
    {
        var content = (NativeRichTextBlock)((NativeBorder)Block("[video]javascript:bad[/video]")).Child;

        await Assert.That(((Run)((Paragraph)content.Blocks[0]).Inlines[0]).Text).IsEqualTo("javascript:bad");
    }

    /// <summary>A row, cell or item that stands on its own still shows its text.</summary>
    /// <param name="tag">The tag.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("*")]
    [Arguments("li")]
    [Arguments("row")]
    [Arguments("tr")]
    [Arguments("td")]
    [Arguments("th")]
    public async Task Render_AStructureTagOnItsOwn_ShowsItsText(string tag)
    {
        var text = new System.Text.StringBuilder();
        foreach (var inline in Render($"[{tag}]text[/{tag}]").Inlines)
        {
            _ = text.Append(((Run)inline).Text);
        }

        await Assert.That(text.ToString()).IsEqualTo("text");
    }

    /// <summary>The other names of the link tag build links with the same text.</summary>
    /// <param name="markup">The link.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[link=https://example.com]address[/link]")]
    [Arguments("[email=hello@example.com]address[/email]")]
    [Arguments("[mail=hello@example.com]address[/mail]")]
    public async Task Render_LinkAliases_BuildLinks(string markup)
    {
        var link = (Hyperlink)Render(markup).Inlines[0];

        await Assert.That(((Run)link.Inlines[0]).Text).IsEqualTo("address");
    }

    /// <summary>The copies that blur text are left out of the accessibility tree, and the text is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_Blur_LeavesTheCopiesOutOfTheAccessibilityTree()
    {
        var grid = (NativeGrid)Block("[blur]hidden[/blur]");
        var raw = 0;
        foreach (var child in grid.Children)
        {
            raw += AutomationProperties.GetAccessibilityView(child) == AccessibilityView.Raw ? 1 : 0;
        }

        await Assert.That(raw).IsEqualTo(grid.Children.Count - 1);
        await Assert.That(AutomationProperties.GetAccessibilityView(grid.Children[^1])).IsNotEqualTo(AccessibilityView.Raw);
    }

    /// <summary>A heading tells its level and a rating its value to accessibility tools.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_HeadingsAndRatings_HaveAccessibilityNames()
    {
        var heading = Block("[h2]Title[/h2]");
        var rating = (NativeTextBlock)Block("[rate=3][/rate]");

        await Assert.That(AutomationProperties.GetHeadingLevel(heading)).IsEqualTo(AutomationHeadingLevel.Level2);
        await Assert.That(AutomationProperties.GetName(rating)).IsEqualTo("Rating 3 out of 5");
    }

    /// <summary>Rules and aligned blocks take the available width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetAvailableWidth_ResizesRulesAndAlignedBlocks()
    {
        var renderer = new BbCodeRenderer(new BBCodeBlock(), new FontFamily("Segoe UI"), FontSize);
        var inlines = renderer.Render(new BbCodeParser("[hr][center]middle[/center]", new()).Parse()).Inlines;
        var rule = (FrameworkElement)((InlineUIContainer)inlines[0]).Child;
        var centered = (FrameworkElement)((InlineUIContainer)inlines[1]).Child;

        renderer.SetAvailableWidth(AvailableWidth);
        var wide = new[] { rule.Width, centered.Width };
        renderer.SetAvailableWidth(NarrowerWidth);
        var narrow = new[] { rule.Width, centered.Width };

        await Assert.That(wide).IsEquivalentTo((double[])[AvailableWidth, AvailableWidth]);
        await Assert.That(narrow).IsEquivalentTo((double[])[NarrowerWidth, NarrowerWidth]);
    }

    /// <summary>Renders markup.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>The content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Span Render(string markup) =>
        new BbCodeRenderer(new BBCodeBlock(), new FontFamily("Segoe UI"), FontSize).Render(new BbCodeParser(markup, new()).Parse());

    /// <summary>Renders markup of one block tag.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>The element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static UIElement Block(string markup) => ((InlineUIContainer)Render(markup).Inlines[0]).Child;

    /// <summary>Gets the tool tip of an element as text.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The tool tip, or an empty string without one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ToolTipOf(DependencyObject element) =>
        Microsoft.UI.Xaml.Controls.ToolTipService.GetToolTip(element)?.ToString() ?? string.Empty;
}
