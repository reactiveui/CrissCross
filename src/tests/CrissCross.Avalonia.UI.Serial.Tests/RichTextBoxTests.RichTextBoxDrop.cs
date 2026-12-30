// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Platform.Storage;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxDropFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Checks a parent never sees a drop that the editor takes, even while the file is still being read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TextFile_IsHandledBeforeItIsRead()
    {
        using var folder = new DropFolder();
        var editor = new Editor();
        using var host = new ControlHost(editor);
        var unhandled = 0;
        host.Window.AddHandler(DragDrop.DropEvent, (_, _) => unhandled++);
        Drop(host, await folder.AddFileAsync(host, "note.txt"));
        await Assert.That(unhandled).IsEqualTo(0);
        await Assert.That(() => editor.PlainText).WaitsFor(static text => text.IsEqualTo(Dropped), ReadTimeout);
    }

    /// <summary>Checks a picture that is not allowed does not stop the text file that is dropped with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TextFile_IsInsertedAfterARefusedPicture()
    {
        using var folder = new DropFolder();
        var editor = new Editor { IsImageDropEnabled = false };
        using var host = new ControlHost(editor);
        Drop(host, await folder.AddFileAsync(host, "photo.png"), await folder.AddFileAsync(host, "note.txt"));
        await Assert.That(() => editor.PlainText).WaitsFor(static text => text.IsEqualTo(Dropped), ReadTimeout);
    }

    /// <summary>Checks a dropped picture is taken only when the editor can be edited and both drop settings are on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DroppedPicture_NeedsEverySettingToAllowIt()
    {
        bool[] settings = [false, true];
        foreach (var isReadOnly in settings)
        {
            foreach (var allowsDrops in settings)
            {
                foreach (var allowsPictures in settings)
                {
                    var editor = new Editor { IsReadOnly = isReadOnly, IsDragDropEnabled = allowsDrops, IsImageDropEnabled = allowsPictures };

                    await Assert.That(editor.TryDropImage("https://example.com/a.png")).IsEqualTo(!isReadOnly && allowsDrops && allowsPictures);
                }
            }
        }
    }

    /// <summary>Checks a folder is never inserted as a picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Folder_IsRefused()
    {
        using var folder = new DropFolder();
        var editor = new Editor();
        using var host = new ControlHost(editor);
        var unhandled = 0;
        host.Window.AddHandler(DragDrop.DropEvent, (_, _) => unhandled++);
        Drop(host, await folder.AddFolderAsync(host, "photos.png"));
        await Assert.That(editor.Html ?? string.Empty).IsEmpty();
        await Assert.That(unhandled).IsEqualTo(0);
    }

    /// <summary>Checks nothing is inserted when the editor refuses drops.</summary>
    /// <param name="isReadOnly">Whether the editor is read only, instead of having drops turned off.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Text_IsRefusedWhenDropsAreOff(bool isReadOnly)
    {
        var editor = new Editor { IsReadOnly = isReadOnly, IsDragDropEnabled = isReadOnly };
        using var host = new ControlHost(editor);
        Drop(host, DataTransferItem.CreateText(Dropped));
        await Assert.That(editor.PlainText).IsEmpty();
    }

    /// <summary>Checks the editor leaves a drop alone when something else has handled it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HandledText_IsIgnored()
    {
        var editor = new Editor { EditMode = RichTextEditMode.Edit };
        using var host = new ControlHost(editor);
        var inner = host.Find<global::Avalonia.Controls.TextBox>("PART_TextBox");
        DragDrop.SetAllowDrop(inner, true);
        inner.AddHandler(DragDrop.DragOverEvent, static (_, e) => e.Handled = true);
        inner.AddHandler(DragDrop.DropEvent, static (_, e) => e.Handled = true);
        Drop(host, DataTransferItem.CreateText(Dropped));
        await Assert.That(editor.PlainText).IsEmpty();
    }
}
