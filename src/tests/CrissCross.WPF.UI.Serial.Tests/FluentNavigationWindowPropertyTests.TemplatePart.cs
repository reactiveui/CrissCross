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

/// <summary>Checks <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>Verifies the navigation window has no frame, and nothing to go back to, without its part.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FluentNavigationWindow_CarriesOnWithoutParts()
    {
        FluentNavigationWindow window = new();
        ApplyBare(window);
        List<bool?> seen = [];
        using var watching = window.CanNavigateBack.Subscribe(seen.Add);
        var carried = window.NavigationFrame is null && seen is [false];
        window.Close();
        await Assert.That(carried).IsTrue();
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
