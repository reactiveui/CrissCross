// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks a menu whose entries were taken away can still be opened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Menu_WithoutItsEntriesStillOpens()
    {
        var editor = new RichTextBox { Text = "<p>held</p>" };
        using var host = new ControlHost(editor);
        var menu = editor.ContextMenu!;
        menu.ItemsSource = null;

        Gen.Int[0, MostSelected].Sample(
            end =>
            {
                editor.SelectionStart = 0;
                editor.SelectionEnd = end;
                menu.Open(editor);
                Dispatcher.UIThread.RunJobs();
                menu.Close();
                return editor.SelectionEnd == end;
            },
            iter: MostLimit,
            threads: 1);

        await Assert.That(menu.ItemsSource).IsNull();
    }
}
