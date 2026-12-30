// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using NativeSelector = Microsoft.UI.Xaml.Controls.DataTemplateSelector;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingItemsControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.VirtualizingItemsControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the items panel of <c>VirtualizingItemsControl</c>.</summary>
public sealed partial class VirtualizingItemsControlPropertyTests
{
    /// <summary>An item template.</summary>
    private const string ItemMarkup = "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid /></DataTemplate>";

    /// <summary>A template with the items panel part.</summary>
    private static readonly string PanelTemplate =
        $"""
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                         xmlns:controls="using:{typeof(VirtualizingWrapPanel).Namespace}">
          <controls:VirtualizingWrapPanel x:Name="PART_ItemsPanel" />
        </ControlTemplate>
        """;

    /// <summary>The panel takes the item template, or the selector without one, after every change of either.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnItemTemplateChangedAndOnItemTemplateSelectorChanged_GiveThePanelTheTemplate() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Bool, Gen.Bool, static (selector, set) => new TemplateChoice(selector, set)).Array[1, 6],
            static (panel, choices) =>
            {
                var control = new Subject { Template = (NativeTemplate)XamlReader.Load(PanelTemplate) };
                _ = ShownSamples.Place(panel, control);
                var items = ShownSamples.Descendant<VirtualizingWrapPanel>(control)!;
                foreach (var (selector, set) in choices)
                {
                    if (selector)
                    {
                        control.ItemTemplateSelector = set ? new NativeSelector() : null;
                    }
                    else
                    {
                        control.ItemTemplate = set ? (DataTemplate)XamlReader.Load(ItemMarkup) : null;
                    }

                    object? expected = control.ItemTemplate;
                    expected ??= control.ItemTemplateSelector;

                    // A template that was taken away leaves the panel with one that shows each item itself.
                    if (expected is null ? items.ItemTemplate is not (null or DataTemplate) : !ReferenceEquals(items.ItemTemplate, expected))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Which of the two templates is set, and whether to a value.</summary>
    /// <param name="Selector">Whether the selector is set.</param>
    /// <param name="Set">Whether it gets a value.</param>
    private readonly record struct TemplateChoice(bool Selector, bool Set);
}
