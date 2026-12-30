// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where the access key of a <c>Label</c> takes the focus.</summary>
public sealed partial class LabelPropertyTests
{
    /// <summary>The target of a label takes the focus, and a label without a target moves nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusTarget_FocusesOnlyALabelledElement()
    {
        var target = new Button { Content = "target" };
        var label = new Label { Content = "_Name" };
        var panel = new StackPanel();
        panel.Children.Add(label);
        panel.Children.Add(target);
        var seen = string.Empty;

        await TestWindow.Show(panel, async () =>
        {
            var without = Label.FocusTarget(label);
            label.Target = target;
            var with = Label.FocusTarget(label);
            var focused = await TestWindow.WaitUntil(() => target.FocusState != FocusState.Unfocused);
            seen = $"{without} {with} {focused}";
        });

        await Assert.That(seen).IsEqualTo("False True True");
    }
}
