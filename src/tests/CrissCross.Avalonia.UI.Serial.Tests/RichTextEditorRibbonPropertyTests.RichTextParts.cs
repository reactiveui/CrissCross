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

/// <summary>Tests for <c>RichTextEditorRibbon</c>.</summary>
public sealed partial class RichTextEditorRibbonPropertyTests
{
    /// <summary>Checks a ribbon whose editor is taken away leaves the old editor alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Ribbon_WithoutAnEditorChangesNothing()
    {
        var editor = new RichTextBox { Text = "<p>held</p>" };
        var ribbon = new RichTextEditorRibbon { Editor = editor };
        using var host = new ControlHost(ribbon);
        ribbon.ApplyTemplate();
        Dispatcher.UIThread.RunJobs();
        List<global::Avalonia.Controls.Button> buttons = [];
        foreach (var visual in ribbon.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.Button button)
            {
                buttons.Add(button);
            }
        }

        ribbon.Editor = null;
        var held = editor.Text;

        Gen.Int[0, buttons.Count - 1].Sample(
            index =>
            {
                buttons[index].RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                return editor.Text == held;
            },
            iter: RichTextPartsPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(buttons.Count).IsGreaterThan(0);
    }
}
