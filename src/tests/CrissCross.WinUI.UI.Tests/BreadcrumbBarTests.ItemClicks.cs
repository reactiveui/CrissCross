// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a click on a crumb reports.</summary>
public sealed partial class BreadcrumbBarTests
{
    /// <summary>A click reports the item and its position to a handler, and does no harm without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemClick_ReportsTheItemToAHandler()
    {
        const string clicked = "second";
        var bar = new BreadcrumbBar();
        bar.Items.Add("first");
        bar.Items.Add(clicked);
        var click = (System.Windows.Input.ICommand)bar.TemplateButtonCommand;
        List<string> reported = [];

        click.Execute(clicked);
        bar.ItemClicked += (_, args) => reported.Add($"{args.Item} {args.Index}");
        click.Execute(clicked);

        await Assert.That(string.Join('|', reported)).IsEqualTo("second 1");
    }
}
