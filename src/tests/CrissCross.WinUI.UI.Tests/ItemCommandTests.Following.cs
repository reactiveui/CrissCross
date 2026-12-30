// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeButton = Microsoft.UI.Xaml.Controls.Button;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a button whose source gets another command.</summary>
public sealed partial class ItemCommandTests
{
    /// <summary>The button takes each new command of its source.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CommandName_FollowsAChangedSourceCommand()
    {
        var first = new IdleCommand();
        var second = new IdleCommand();
        var button = new NativeButton();
        ItemCommand.SetCommandName(button, nameof(FilterBar.RemoveFilterCommand));
        var bar = new FilterBar { RemoveFilterCommand = first };
        bar.Items.Add(button);
        var seen = string.Empty;

        await TestWindow.Show(bar, async () =>
        {
            _ = await TestWindow.WaitUntil(() => button.Command is not null);
            var connected = ReferenceEquals(button.Command, first);
            bar.RemoveFilterCommand = second;
            seen = $"{connected} {await TestWindow.WaitUntil(() => ReferenceEquals(button.Command, second))}";
        });

        await Assert.That(seen).IsEqualTo("True True");
    }
}
