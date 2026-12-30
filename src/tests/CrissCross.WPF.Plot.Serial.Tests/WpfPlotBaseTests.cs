// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
using SkiaSharp.Views.WPF;
using TUnit.Core.Executors;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Plot;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Verifies WPF plot control ownership and template lifecycle.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed partial class WpfPlotBaseTests
{
    /// <summary>Verifies assigning a null context menu disables the default menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Menu_ExplicitNull_RemainsDisabled()
    {
        var control = new WpfPlot { Menu = null };
        await Assert.That(control.Menu).IsNull();
        control.Plot.Dispose();
    }

    /// <summary>Verifies replaced template elements no longer deliver input events.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTemplate_ReplacesElement_DetachesOldHandlers()
    {
        var control = new WpfPlot { Template = CreateTemplate() };
        _ = control.ApplyTemplate();
        var first = (SKElement)control.Template.FindName(RenderPartName, control);
        var lostFocusCount = 0;
        control.UserInputProcessor.LostFocusAction = _ => lostFocusCount++;

        control.Template = CreateTemplate();
        _ = control.ApplyTemplate();
        var second = (SKElement)control.Template.FindName(RenderPartName, control);
        first.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.LostMouseCaptureEvent });
        await Assert.That(lostFocusCount).IsEqualTo(0);
        second.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.LostMouseCaptureEvent });
        await Assert.That(lostFocusCount).IsEqualTo(1);
        control.Plot.Dispose();
    }

    /// <summary>Creates a template containing a named software rendering element.</summary>
    /// <returns>A control template.</returns>
    private static ControlTemplate CreateTemplate() => new(typeof(WpfPlot)) { VisualTree = new(typeof(SKElement), RenderPartName) };
}
