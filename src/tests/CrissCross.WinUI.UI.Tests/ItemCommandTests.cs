// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="ItemCommand"/>.</summary>
public sealed partial class ItemCommandTests
{
    /// <summary>A button takes the command of the nearest control that has one of that name.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CommandName_ConnectsToTheSourceAbove()
    {
        var seen = string.Empty;
        var early = new Microsoft.UI.Xaml.Controls.Button();
        ItemCommand.SetCommandName(early, nameof(FilterBar.RemoveFilterCommand));
        var unknown = new Microsoft.UI.Xaml.Controls.Button();
        ItemCommand.SetCommandName(unknown, "Absent");
        var bar = new FilterBar { RemoveFilterCommand = new IdleCommand() };
        bar.Items.Add(early);
        bar.Items.Add(unknown);
        await TestWindow.Show(bar, async () =>
        {
            _ = await TestWindow.WaitUntil(() => early.Command is not null);
            var connected = ReferenceEquals(early.Command, bar.RemoveFilterCommand);
            var late = new Microsoft.UI.Xaml.Controls.Button();
            bar.Items.Add(late);
            _ = await TestWindow.WaitUntil(() => late.IsLoaded);
            ItemCommand.SetCommandName(late, nameof(FilterBar.RemoveFilterCommand));
            var atOnce = late.Command is not null;
            ItemCommand.SetCommandName(late, null);
            seen = $"{connected} {atOnce} {late.Command is null} {unknown.Command is null} {ItemCommand.GetCommandName(early)}";
        });

        await Assert.That(seen).IsEqualTo("True True True True RemoveFilterCommand");
    }

    /// <summary>A command that does nothing.</summary>
    private sealed class IdleCommand : ICommand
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
        public void Execute(object? parameter)
        {
        }
    }
}
