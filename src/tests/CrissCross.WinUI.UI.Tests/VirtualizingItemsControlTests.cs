// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using TUnit.Core.Executors;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="VirtualizingItemsControl"/>.</summary>
public sealed partial class VirtualizingItemsControlTests
{
    /// <summary>Markup of an item template.</summary>
    private const string ItemMarkup = "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid /></DataTemplate>";

    /// <summary>The items.</summary>
    private static readonly string[] Shown = ["one", "two"];

    /// <summary>Taking the item template away does not throw, and the panel no longer holds it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemTemplate_TakenAway_LeavesThePanelAPlainTemplate()
    {
        var seen = string.Empty;
        var control = new VirtualizingItemsControl { ItemsSource = Shown };
        await TestWindow.Show(control, () =>
        {
            var panel = TestWindow.Find<VirtualizingWrapPanel>(control, "PART_ItemsPanel")!;
            var template = (DataTemplate)XamlReader.Load(ItemMarkup);
            control.ItemTemplate = template;
            var applied = ReferenceEquals(panel.ItemTemplate, template);
            control.ItemTemplate = null;
            control.UpdateLayout();
            seen = $"{applied} {ReferenceEquals(panel.ItemTemplate, template)} {panel.ItemTemplate is DataTemplate}";
            return Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo("True False True");
    }
}
