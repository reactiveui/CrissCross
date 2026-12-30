// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxHyperlinkFixtures;
using NativeMenuItem = Avalonia.Controls.MenuItem;
using NativeTextBlock = Avalonia.Controls.TextBlock;
using NativeTextBox = Avalonia.Controls.TextBox;
using NativeTextPresenter = Avalonia.Controls.Presenters.TextPresenter;
using NativeWindow = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Editing the address preserves all nested markup, selection and undo.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditHyperlink_PreservesContentSelectionAndHistory()
    {
        var editor = new Editor { Text = OriginalHtml, SelectionStart = SelectionAnchor, SelectionEnd = 1, CaretIndex = 1 };
        editor.EditHyperlink(new(NewAddress));
        await Assert.That(editor.Html).Contains("href=\"https://example.com/new?a=1&amp;b=2\"");
        await Assert.That(editor.Html).Contains("target=\"_blank\"");
        await Assert.That(editor.Html).Contains("<b>First</b><i> second</i>");
        await Assert.That(editor.PlainText).IsEqualTo("First second tail");
        await Assert.That(editor.SelectionStart).IsEqualTo(SelectionAnchor);
        await Assert.That(editor.SelectionEnd).IsEqualTo(1);
        var revised = editor.Html;
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
        editor.Redo();
        await Assert.That(editor.Html).IsEqualTo(revised);
    }

    /// <summary>Removing the anchor preserves its nested label and can be undone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RemoveHyperlink_PreservesFormattingAndUndo()
    {
        var editor = new Editor { Text = OriginalHtml };
        editor.RemoveHyperlink();
        await Assert.That(editor.Html).DoesNotContain("<a ");
        await Assert.That(editor.Html).Contains("<b>First</b><i> second</i>");
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
    }

    /// <summary>Checks a link in a table, or in a table inside a table, is found by the position of its text.</summary>
    /// <param name="html">A document with one link.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("before<table><tr><td>one</td><td>two <a href='https://example.com/old'>link</a> end</td></tr></table>")]
    [Arguments("before<table><tr><td>a</td><td>b<table><tr><td>c</td><td>d<a href='https://example.com/old'>link</a>e</td></tr></table></td></tr></table>")]
    public async Task TableLink_IsFoundAtItsText(string html)
    {
        const string label = "link";
        var editor = new Editor { Text = html };
        var start = editor.PlainText.IndexOf(label, StringComparison.Ordinal);
        for (var offset = 0; offset < editor.Document.Length; offset++)
        {
            var position = offset;
            editor.SetHtml(html);
            editor.Select(position, 0);
            if (position >= start && position < start + label.Length)
            {
                editor.EditHyperlink(new(NewAddress));
                await Assert.That(editor.Html).Contains("/new?a=1");
            }
            else
            {
                await Assert.That(() => editor.EditHyperlink(new(NewAddress))).Throws<InvalidOperationException>();
            }
        }
    }

    /// <summary>Checks a launcher that fails is reported instead of ending the application.</summary>
    /// <param name="isNative">Whether the failure comes from the operating system.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task FailedLauncher_IsReported(bool isNative)
    {
        const string problem = "No application can open this.";
        var editor = new FailingEditor(isNative ? new System.ComponentModel.Win32Exception(1, problem) : new NotSupportedException(problem)) { Text = OriginalHtml };
        List<string> failures = [];
        editor.HyperlinkNavigationFailed += (_, e) => failures.Add(e.Message);
        editor.InvokeAutomationHyperlink(OriginalAddress, null);
        await Assert.That(failures).IsEquivalentTo([problem]);
        editor.InvokeAutomationHyperlink(TestAddresses.ForFile("secret.txt"), null);
        await Assert.That(failures[^1]).Contains("absolute HTTP");
    }

    /// <summary>Unsupported addresses cannot mutate a hyperlink.</summary>
    /// <param name="address">The unsupported address.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [MethodDataSource(typeof(RichTextBoxHyperlinkFixtures), nameof(UnsupportedAddresses))]
    public async Task EditHyperlink_RejectsUnsupportedAddress(string address)
    {
        var editor = new Editor { Text = OriginalHtml };
        await Assert.That(() => editor.EditHyperlink(new(address, UriKind.RelativeOrAbsolute))).Throws<ArgumentException>();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
        await Assert.That(editor.CanUndo).IsFalse();
    }

    /// <summary>The menu edits the current address and retains invalid input for correction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ContextMenu_EditAddressValidatesAndSupportsUndo()
    {
        var editor = new Editor { Text = OriginalHtml };
        var menu = editor.EnsureContextMenu();
        var edit = FindMenuItem(menu.Items, "Edit Hyperlink");
        var children = (object[])edit.ItemsSource!;
        var input = (NativeTextBox)((NativeMenuItem)children[0]).Header!;
        var apply = FindMenuItem(children, "Apply");
        var status = (NativeTextBlock)((NativeMenuItem)children[StatusItemIndex]).Header!;
        await Assert.That(input.Text).IsEqualTo(OriginalAddress);
        input.Text = "javascript:alert(1)";
        apply.Command!.Execute(null);
        await Assert.That(status.Text).Contains("absolute HTTP");
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
        input.Text = NewAddress;
        apply.Command.Execute(null);
        await Assert.That(editor.Html).Contains("/new?a=1&amp;b=2");
        await Assert.That(status.Text).IsEmpty();
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
    }

    /// <summary>Read-only links remain navigable but cannot be edited or removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ContextMenu_ReadOnlyPreservesNavigationAndPreventsMutation()
    {
        var editor = new RecordingEditor { Text = OriginalHtml, IsReadOnly = true };
        var menu = editor.EnsureContextMenu();
        await Assert.That(FindMenuItem(menu.Items, "Edit Hyperlink").IsEnabled).IsFalse();
        await Assert.That(FindMenuItem(menu.Items, "Remove Hyperlink").IsEnabled).IsFalse();
        var open = FindMenuItem(menu.Items, OpenHeader);
        await Assert.That(open.IsEnabled).IsTrue();
        open.Command!.Execute(null);
        await Assert.That(editor.LaunchedAddress?.AbsoluteUri).IsEqualTo(OriginalAddress);
        editor.EditHyperlink(new(NewAddress));
        editor.RemoveHyperlink();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
    }

    /// <summary>Hosts can handle activation without triggering a second launch.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Navigation_HandledEventPreventsDefaultLaunch()
    {
        var editor = new RecordingEditor { Text = OriginalHtml };
        string? target = null;
        editor.HyperlinkActivated += (_, args) =>
        {
            target = args.Target;
            args.Handled = true;
        };
        FindMenuItem(editor.EnsureContextMenu().Items, OpenHeader).Command!.Execute(null);
        await Assert.That(target).IsEqualTo("_blank");
        await Assert.That(editor.LaunchedAddress).IsNull();
    }

    /// <summary>Unavailable platforms report failure instead of pretending to navigate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Navigation_UnavailablePlatformReportsFailure()
    {
        var editor = new Editor { Text = OriginalHtml };
        var failures = new List<RichTextHyperlinkNavigationFailedEventArgs>();
        editor.HyperlinkNavigationFailed += (_, args) => failures.Add(args);
        FindMenuItem(editor.EnsureContextMenu().Items, OpenHeader).Command!.Execute(null);
        await Assert.That(failures.Count).IsEqualTo(1);
        await Assert.That(failures[0].NavigationUri).IsEqualTo(OriginalAddress);
        await Assert.That(failures[0].Message).Contains("could not open");
    }

    /// <summary>Control-click activates both editing layouts while ordinary clicks still select text.</summary>
    /// <param name="paged">Whether to use paper layout.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Pointer_ControlClickNavigatesWithoutLaunchingOnSelectionOrDrag(bool paged)
    {
        var editor = new RecordingEditor { Text = OriginalHtml, IsDocumentEnabled = true, IsPageLayoutEnabled = paged, EditMode = RichTextEditMode.Edit };
        var window = new NativeWindow { Content = editor, Width = WindowWidth, Height = WindowHeight };
        try
        {
            window.Show();
            window.UpdateLayout();
            var point = GetLinkPoint(editor, paged);
            Click(editor, point, KeyModifiers.Control, 0);
            await Assert.That(editor.LaunchedAddress?.AbsoluteUri).IsEqualTo(OriginalAddress);
            editor.LaunchedAddress = null;
            Click(editor, point, KeyModifiers.None, 0);
            await Assert.That(editor.LaunchedAddress).IsNull();
            Click(editor, point, KeyModifiers.Control, DragDistance);
            await Assert.That(editor.LaunchedAddress).IsNull();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Display and read-only links launch once without treating a drag as activation.</summary>
    /// <param name="paged">Whether to use paper layout.</param>
    /// <param name="display">Whether to use display mode.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task Pointer_ReadOnlyClickNavigatesOnceAndHonorsDocumentOptIn(bool paged, bool display)
    {
        var editor = new RecordingEditor
        {
            Text = OriginalHtml,
            IsDocumentEnabled = true,
            IsPageLayoutEnabled = paged,
            IsReadOnly = true,
            EditMode = display ? RichTextEditMode.Display : RichTextEditMode.Edit,
        };
        var window = new NativeWindow { Content = editor, Width = WindowWidth, Height = WindowHeight };
        try
        {
            window.Show();
            window.UpdateLayout();
            var point = GetLinkPoint(editor, paged);
            var presenter = GetFormattedPresenter(editor);
            Click(editor, point, KeyModifiers.None, 0, presenter);
            await Assert.That(editor.LaunchedAddress?.AbsoluteUri).IsEqualTo(OriginalAddress);
            await Assert.That(editor.LaunchCount).IsEqualTo(1);
            Click(editor, point, KeyModifiers.None, DragDistance, presenter);
            await Assert.That(editor.LaunchCount).IsEqualTo(1);
            editor.IsDocumentEnabled = false;
            Click(editor, point, KeyModifiers.None, 0, presenter);
            await Assert.That(editor.LaunchCount).IsEqualTo(1);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Repeated addresses and implicitly closed anchors edit only the selected link.</summary>
    /// <param name="separator">The explicit or implied anchor closing tag.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("</a>")]
    [Arguments("")]
    public async Task EditHyperlink_RepeatedAddressEditsSelectedAnchor(string separator)
    {
        var editor = new Editor { Text = $"<a href='{OriginalAddress}'>First{separator} <a href='{OriginalAddress}'>Second</a>" };
        editor.SelectionStart = editor.PlainText.IndexOf("Second", StringComparison.Ordinal);
        editor.SelectionEnd = editor.SelectionStart;
        editor.EditHyperlink(new(NewAddress));
        await Assert.That(editor.Html).Contains($"href=\"{OriginalAddress}\">First");
        await Assert.That(editor.Html).Contains("href=\"https://example.com/new?a=1&amp;b=2\">Second</a>");
    }
}
