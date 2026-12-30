// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="ContentDialog"/> when its template or its command changes.</summary>
public sealed partial class ContentDialogTests
{
    /// <summary>After a second template a click is reported once, and without a command not at all.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_Again_ReportsAClickOnce()
    {
        var dialog = new ContentDialog { CloseButtonText = "Close" };
        var clicks = 0;
        dialog.ButtonClicked += (_, _) => clicks++;
        const string closePart = "PART_CloseButton";
        var replaced = false;
        var reported = 0;

        await TestWindow.Show(dialog, async () =>
        {
            var old = TestWindow.Find<Microsoft.UI.Xaml.Controls.Button>(dialog, closePart)!;
            var template = dialog.Template;
            dialog.Template = null;
            dialog.Template = template;
            _ = dialog.ApplyTemplate();
            dialog.UpdateLayout();
            replaced = await TestWindow.WaitUntil(() =>
                TestWindow.Find<Microsoft.UI.Xaml.Controls.Button>(dialog, closePart) is { } now && !ReferenceEquals(now, old));
            Click.Part(dialog, closePart);
            _ = await TestWindow.WaitUntil(() => clicks > 0);
            reported = clicks;
            dialog.SetValue(ContentDialog.TemplateButtonCommandProperty, null);
            Click.Part(dialog, closePart);
            await Task.Yield();
        });

        await Assert.That(replaced).IsTrue();
        await Assert.That(reported).IsEqualTo(1);
        await Assert.That(clicks).IsEqualTo(1);
    }
}
