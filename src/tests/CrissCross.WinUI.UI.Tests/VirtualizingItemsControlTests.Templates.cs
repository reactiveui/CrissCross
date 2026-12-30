// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the panel of <see cref="VirtualizingItemsControl"/> across templates.</summary>
public sealed partial class VirtualizingItemsControlTests
{
    /// <summary>A replaced template takes the items out of the previous panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_WithANewTemplate_EmptiesThePreviousPanel()
    {
        var control = new VirtualizingItemsControl { ItemsSource = new[] { "one", "two" } };
        VirtualizingWrapPanel? first = null;
        var shown = false;
        var emptied = false;
        await TestWindow.Show(control, () =>
        {
            first = TestWindow.Find<VirtualizingWrapPanel>(control, "PART_ItemsPanel");
            shown = first?.ItemsSource is not null;
            control.Template = (ControlTemplate)XamlReader.Load(
                "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" TargetType=\"ItemsControl\"><Grid/></ControlTemplate>");
            _ = control.ApplyTemplate();
            control.UpdateLayout();
            emptied = first?.ItemsSource is null;
        });

        await Assert.That(shown).IsTrue();
        await Assert.That(emptied).IsTrue();
    }
}
