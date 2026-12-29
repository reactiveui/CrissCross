// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how item buttons find commands on their containing controls.</summary>
public sealed class ItemCommandTests
{
    /// <summary>A detached button connects when loaded and follows changes to the command at its source.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Loaded_ConnectsToTheAncestorAndTracksItsCommand()
    {
        var unresolved = false;
        await WinUiThread.Run(async () =>
        {
            var original = new TestDataCommand();
            var replacement = new TestDataCommand();
            var filters = new FilterBar { RemoveFilterCommand = original, ItemTemplate = null };
            var button = new Microsoft.UI.Xaml.Controls.Button();
            filters.Items.Add(new Microsoft.UI.Xaml.Controls.Border { Child = button });

            ItemCommand.SetCommandName(button, nameof(FilterBar.RemoveFilterCommand));
            await Assert.That(ItemCommand.GetCommandName(button)).IsEqualTo(nameof(FilterBar.RemoveFilterCommand));
            await Assert.That(button.Command).IsNull();

            await TestWindow.Show(filters, async () =>
            {
                await Assert.That(await TestWindow.WaitUntil(() => ReferenceEquals(button.Command, original))).IsTrue();
                filters.RemoveFilterCommand = replacement;
                await Assert.That(await TestWindow.WaitUntil(() => ReferenceEquals(button.Command, replacement))).IsTrue();

                ItemCommand.SetCommandName(button, null);
                await Assert.That(ItemCommand.GetCommandName(button)).IsNull();
                await Assert.That(button.Command).IsNull();

                ItemCommand.SetCommandName(button, nameof(FilterBar.ClearAllCommand));
                unresolved = button.Command is null;
            });
        });
        await Assert.That(unresolved).IsTrue();
    }

    /// <summary>An attached value on an element that cannot run commands is ignored.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CommandName_OnAnElementWithoutACommandCanBeReadBack()
    {
        var value = await WinUiThread.Run(static () =>
        {
            var element = new Microsoft.UI.Xaml.Controls.Border();
            element.SetValue(ItemCommand.CommandNameProperty, nameof(FilterBar.RemoveFilterCommand));
            return element.GetValue(ItemCommand.CommandNameProperty) as string;
        });

        await Assert.That(value).IsEqualTo(nameof(FilterBar.RemoveFilterCommand));
    }
}
