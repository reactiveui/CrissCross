// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextEditingShim</c>.</summary>
public sealed class RichTextEditingShimTests
{
    /// <summary>Verifies that plain-text typing does not expose or discard surrounding markup.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditingShim_InsertsRenderedTextWithoutExposingMarkup()
    {
        var document = new FlowDocument();
        document.SetText("<strong>Hello</strong> world");

        var changed = RichTextEditingShim.ApplyPlainTextChange(document, "Hello brave world");

        await Assert.That(changed).IsTrue();
        await Assert.That(document.PlainText).IsEqualTo("Hello brave world");
        await Assert.That(document.Text).Contains("<strong>Hello");
        await Assert.That(document.Text).DoesNotContain("&lt;strong&gt;");
    }

    /// <summary>Verifies that rendered-text deletion preserves formatting outside the changed range.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditingShim_DeletesRenderedRangeAndPreservesRemainingFormatting()
    {
        var document = new FlowDocument();
        document.SetText("<strong>Hello old</strong> <em>world</em>");

        var changed = RichTextEditingShim.ApplyPlainTextChange(document, "Hello world");

        await Assert.That(changed).IsTrue();
        await Assert.That(document.PlainText).IsEqualTo("Hello world");
        await Assert.That(document.Text).Contains("<strong>Hello </strong>");
        await Assert.That(document.Text).Contains("<em>world</em>");
    }

    /// <summary>Verifies that an unchanged editor snapshot does not mutate the document.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditingShim_UnchangedRenderedTextDoesNotMutateDocument()
    {
        var document = new FlowDocument();
        document.SetText("<strong>Hello</strong>");

        var changed = RichTextEditingShim.ApplyPlainTextChange(document, "Hello");

        await Assert.That(changed).IsFalse();
        await Assert.That(document.Text).IsEqualTo("<strong>Hello</strong>");
    }

    /// <summary>Verifies that replacing mapped paragraph breaks does not delete the same source tag twice.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditingShim_ReplacesMultiParagraphDocument()
    {
        var document = new FlowDocument();
        document.SetText("<p><strong>First</strong></p><p>Second</p>");

        var replacement = $"Replacement{Environment.NewLine}Line";
        var changed = RichTextEditingShim.ApplyPlainTextChange(document, replacement);

        await Assert.That(changed).IsTrue();
        await Assert.That(document.PlainText).IsEqualTo(replacement);
        await Assert.That(document.Text).IsEqualTo("Replacement<br />Line");
    }

    /// <summary>Verifies that typing still works when taking a line break also takes the line it kept open.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditingShim_StillTypesWhenADeleteShortensTheTextBeforeIt()
    {
        const string Typed = "< &";
        const string Removed = "\nwx";
        var document = new FlowDocument();
        document.SetText("\n<table><tr><td>mn</td><td>op</td></tr></table></td></tr><br>\n<a href=\"https://example.com/\">wx</a>");
        var old = document.PlainText;

        var changed = RichTextEditingShim.ApplyPlainTextChange(document, string.Concat(old.AsSpan(0, old.Length - Removed.Length), Typed));

        await Assert.That(old).EndsWith(Removed);
        await Assert.That(changed).IsTrue();
        await Assert.That(document.PlainText).Contains(Typed);
        await Assert.That(document.PlainText).DoesNotContain("wx");
    }

    /// <summary>Verifies that a changed range never starts or ends inside a Windows line break.</summary>
    /// <param name="oldText">The committed text.</param>
    /// <param name="newText">The replacement text.</param>
    /// <param name="start">Where the change starts.</param>
    /// <param name="length">How many characters it replaces.</param>
    /// <param name="inserted">What it inserts.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    [Arguments("a\r\nb", "a\rb", 1, 2, "\r")]
    [Arguments("a\r\nb", "a\nb", 1, 2, "\n")]
    [Arguments("a\rb", "a\r\nb", 1, 1, "\r\n")]
    [Arguments("\r\n", "x\r\n", 0, 0, "x")]
    [Arguments("x\r\n", "\r\n", 0, 1, "")]
    [Arguments("a\r\nb", "a\r\n\r\nb", 3, 0, "\r\n")]
    public async Task CalculateReplacement_KeepsWindowsLineBreaksWhole(string oldText, string newText, int start, int length, string inserted)
    {
        var change = RichTextEditingShim.CalculateReplacement(oldText, newText);

        await Assert.That(change.Start).IsEqualTo(start);
        await Assert.That(change.Length).IsEqualTo(length);
        await Assert.That(change.Text).IsEqualTo(inserted);
    }
}
