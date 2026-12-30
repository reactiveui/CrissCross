// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how the bar treats single items.</summary>
public sealed partial class BreadcrumbBarTests
{
    /// <summary>The number of items that stay.</summary>
    private const int Kept = 2;

    /// <summary>The second item of a bar.</summary>
    private const string SecondItem = "Second";

    /// <summary>A click on an item that leads nowhere leaves the items as they are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_OnAnItemWithoutADestination_LeavesTheItems()
    {
        var bar = new BreadcrumbBar();
        var item = new BreadcrumbBarItem { Content = "Home" };
        bar.Items.Add(item);
        bar.Items.Add(SecondItem);
        bar.SetupNavigation(nameof(BreadcrumbBarTests));
        var command = (ICommand)bar.TemplateButtonCommand;

        command.Execute(item);
        command.Execute(SecondItem);

        await Assert.That(bar.Items).Count().IsEqualTo(Kept);
        await Assert.That(bar.Items[0]).IsSameReferenceAs(item);
    }

    /// <summary>A parameter that is not an item of the bar is reported at position -1.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_WithAParameterOutsideTheBar_ReportsNoPosition()
    {
        var bar = new BreadcrumbBar();
        bar.Items.Add("First");
        var reported = new List<int>();
        bar.ItemClicked += (_, args) => reported.Add(args.Index);

        ((ICommand)bar.TemplateButtonCommand).Execute("elsewhere");

        await Assert.That(reported).IsEquivalentTo((int[])[-1]);
    }

    /// <summary>An icon that code set to nothing stays nothing when the item gets its template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_SetToNothing_StaysNothing()
    {
        var item = new BreadcrumbBarItem { Icon = null };
        var isNothing = false;

        await TestWindow.Show(item, () => isNothing = item.Icon is null);

        await Assert.That(isNothing).IsTrue();
    }

    /// <summary>The button of an item that left the bar no longer holds the command of the bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemovedItem_LetsGoOfTheCommand()
    {
        var bar = new BreadcrumbBar();
        bar.Items.Add("First");
        bar.Items.Add(SecondItem);
        var seen = string.Empty;

        await TestWindow.Show(bar, async () =>
        {
            var button = TestWindow.Find<NativeButton>((BreadcrumbBarItem)bar.ContainerFromIndex(0), "PART_Button")!;
            var connected = ReferenceEquals(button.Command, bar.TemplateButtonCommand);
            bar.Items.RemoveAt(0);
            bar.UpdateLayout();
            seen = $"{connected} {await TestWindow.WaitUntil(() => button.Command is null)}";
        });

        await Assert.That(seen).IsEqualTo("True True");
    }
}
