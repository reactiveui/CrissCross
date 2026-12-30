// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextEditorRibbon</c>.</summary>
public sealed partial class RichTextEditorRibbonPropertyTests
{
    /// <summary>Checks a ribbon can leave and rejoin a window while its editor changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnAttachedToVisualTreeAndOnDetachedFromVisualTree_FollowTheEditor() =>
        await Assert.That(static () => Gen.Int[1, Registration.Samples].Sample(
            static times =>
            {
                RichTextBox editor = new() { Text = "words" };
                RichTextEditorRibbon ribbon = new() { Editor = editor };
                using ControlHost host = new(ribbon);
                for (var i = 0; i < times; i++)
                {
                    host.Window.Content = null;
                    editor.Select(0, i % editor.PlainText.Length);
                    host.Window.Content = ribbon;
                    host.Window.UpdateLayout();
                }

                return ReferenceEquals(ribbon.Editor, editor);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
