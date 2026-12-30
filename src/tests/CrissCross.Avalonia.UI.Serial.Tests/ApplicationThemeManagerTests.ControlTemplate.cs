// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Checks a control loads, builds its template, and survives a change of theme.</summary>
    /// <param name="factory">Makes the control.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [MethodDataSource(typeof(AvaloniaControlFactories), nameof(AvaloniaControlFactories.All))]
    public async Task Control_ShowsItsTemplateInEveryTheme(ControlFactory factory)
    {
        var control = factory.Create();
        using var host = new ControlHost(control);
        await Assert.That(control.IsLoaded).IsTrue();

        foreach (var theme in (ThemeVariant[])[ThemeVariant.Light, ThemeVariant.Dark, ApplicationThemeManager.HighContrastThemeVariant])
        {
            host.Window.RequestedThemeVariant = theme;
            Dispatcher.UIThread.RunJobs();

            await Assert.That(control.ActualThemeVariant).IsEqualTo(theme);
            await Assert.That(control.IsMeasureValid && control.IsArrangeValid).IsTrue();
        }

        if (control is TemplatedControl { Template: not null, IsVisible: true })
        {
            await Assert.That(control.GetVisualDescendants()).IsNotEmpty();
        }
    }
}
