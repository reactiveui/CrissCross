// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using HyperlinkButton = Microsoft.UI.Xaml.Controls.HyperlinkButton;
using Image = Microsoft.UI.Xaml.Controls.Image;
using RichTextBlock = Microsoft.UI.Xaml.Controls.RichTextBlock;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using HyperlinkButton = Microsoft.UI.Xaml.Controls.HyperlinkButton;
using Image = Microsoft.UI.Xaml.Controls.Image;
using RichTextBlock = Microsoft.UI.Xaml.Controls.RichTextBlock;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the text, pictures and links of <see cref="BBCodeBlock"/>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Setting the plain text to its own value replaces the formatted content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_SetToItsOwnValue_ReplacesTheFormattedContent()
    {
        var block = new BBCodeBlock { BBCode = "[b]bold[/b]" };

        block.Text = string.Empty;

        await Assert.That(block.Inlines.Count).IsEqualTo(1);
        await Assert.That(((Run)block.Inlines[0]).Text).IsEqualTo(string.Empty);
        await Assert.That(block.Text).IsEqualTo(string.Empty);
    }

    /// <summary>Clearing the text property shows empty text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextProperty_SetToNull_ShowsEmptyText()
    {
        var block = new BBCodeBlock { Text = "shown" };

        block.SetValue(BBCodeBlock.TextProperty, null);

        await Assert.That(block.Text).IsEqualTo(string.Empty);
    }

    /// <summary>A web picture loads when the block allows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoteImageLoad_WithAllowedRemoteImages_ShowsThePicture()
    {
        var png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhWpRnQAAAABJRU5ErkJggg==");
        using var server = new LoopbackServer(png, png.Length);
        var block = new BBCodeBlock { AllowRemoteImages = true, BBCode = $"[img]{server.Address}[/img]" };

        var finished = await UiWait.Within(block.RemoteImageLoad);

        var panel = (StackPanel)((InlineUIContainer)((Span)block.Inlines[0]).Inlines[0]).Child;
        await Assert.That(finished).IsTrue();
        await Assert.That(((Image)panel.Children[0]).Source).IsNotNull();
    }

    /// <summary>A link that no handler takes is opened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Follow_WithoutHandlers_OpensTheLink()
    {
        List<Uri> opened = [];
        var link = new Uri("https://example.com/page");

        new BBCodeBlock().Follow(link, uri =>
        {
            opened.Add(uri);
            return Task.FromResult(true);
        });

        await Assert.That(opened).IsEquivalentTo((Uri[])[link]);
    }

    /// <summary>A link that cannot be opened does no harm when nobody listens.</summary>
    /// <param name="throws">Whether the opener fails instead of refusing.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task OpenAsync_WithoutFailureHandlers_Completes(bool throws)
    {
        var block = new BBCodeBlock();

        await Assert.That(async () => await block.OpenAsync(
                new("https://example.com"),
                _ => throws ? Task.FromException<bool>(new InvalidOperationException("none")) : Task.FromResult(false)))
            .ThrowsNothing();
    }

    /// <summary>Selecting a text link runs the command with the text of the link.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Command_RunsWhenATextLinkIsInvoked()
    {
        List<string> ran = [];
        var block = new BBCodeBlock { Command = new Invocations(ran), BBCode = "[url=cmd:text]go[/url]" };
        var found = false;
        await TestWindow.Show(block, async () =>
        {
            block.UpdateLayout();
            found = InvokeFirst(FrameworkElementAutomationPeer.CreatePeerForElement(FindText(block)!));
            _ = await TestWindow.WaitUntil(() => ran.Count > 0);
        });

        await Assert.That(found).IsTrue();
        await Assert.That(ran).IsEquivalentTo((string[])["text"]);
    }

    /// <summary>Selecting a link around a block runs the command with the text of the link.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Command_RunsWhenALinkAroundABlockIsInvoked()
    {
        List<string> ran = [];
        var block = new BBCodeBlock { Command = new Invocations(ran), BBCode = "[url=cmd:block][hr][/url]" };
        var button = (HyperlinkButton)((InlineUIContainer)((Span)block.Inlines[0]).Inlines[0]).Child;
        await TestWindow.Show(block, async () =>
        {
            ((IInvokeProvider)new HyperlinkButtonAutomationPeer(button)).Invoke();
            _ = await TestWindow.WaitUntil(() => ran.Count > 0);
        });

        await Assert.That(ran).IsEquivalentTo((string[])["block"]);
    }

    /// <summary>Finds the text element that the block shows.</summary>
    /// <param name="root">The element to search below.</param>
    /// <returns>The first rich text element, or null.</returns>
    private static RichTextBlock? FindText(DependencyObject root)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if ((child as RichTextBlock ?? FindText(child)) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>Invokes the first peer below another that can be invoked, as an accessibility tool would.</summary>
    /// <param name="peer">The peer to search below.</param>
    /// <returns>Whether a peer was invoked.</returns>
    private static bool InvokeFirst(AutomationPeer peer)
    {
        if (peer.GetChildren() is not { } children)
        {
            return false;
        }

        foreach (var child in children)
        {
            if (child.GetPattern(PatternInterface.Invoke) is IInvokeProvider invoke)
            {
                invoke.Invoke();
                return true;
            }

            if (InvokeFirst(child))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>A command that records what it runs with.</summary>
    /// <param name="ran">The record.</param>
    private sealed class Invocations(List<string> ran) : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => ran.Add($"{parameter}");
    }
}
