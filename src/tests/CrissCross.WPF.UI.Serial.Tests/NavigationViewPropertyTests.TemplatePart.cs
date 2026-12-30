// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI.Controls;
#endif
using Control = System.Windows.Controls.Control;
using ControlTemplate = System.Windows.Controls.ControlTemplate;
using Grid = System.Windows.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Verifies the navigation view keeps its items without its parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationView_CarriesOnWithoutParts()
    {
        NavigationView view = new();
        ApplyBare(view);
        _ = view.MenuItems.Add(new NavigationViewItem { Content = "one" });
        view.IsPaneOpen = !view.IsPaneOpen;
        _ = view.GoBack();
        await Assert.That(view.MenuItems.Count == 1).IsTrue();
    }

    /// <summary>Gives a control a template with no named parts.</summary>
    /// <param name="control">The control.</param>
    private static void ApplyBare(Control control)
    {
        control.Template = new(control.GetType()) { VisualTree = new(typeof(Grid)) };
        _ = control.ApplyTemplate();
        control.OnApplyTemplate();
    }
}
