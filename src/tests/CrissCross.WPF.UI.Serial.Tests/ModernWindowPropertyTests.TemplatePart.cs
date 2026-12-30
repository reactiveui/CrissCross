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

/// <summary>Checks <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>Verifies the modern window takes input without any part but the frame its base window needs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ModernWindow_CarriesOnWithoutParts()
    {
        ModernWindow window = new();
        window.Template = new(window.GetType()) { VisualTree = new(typeof(ViewModelRoutedViewHost), "NavigationFrame") };
        _ = window.ApplyTemplate();
        window.OnApplyTemplate();
        window.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.PreviewMouseDownEvent });
        var unpinned = !window.AppBarIsSticky;
        window.Close();
        window.Dispose();
        await Assert.That(unpinned).IsTrue();
    }
}
