// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.VisualTree;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaWorkflowTemplateFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Verifies native template reuse preserves CrissCross wrapper styling and derived button templates.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NativeWrappers_ApplyCustomStylesAndRetainTemplates()
    {
        var title = new Controls.TextBlock { Text = "Equipment", FontTypography = Controls.FontTypography.Title };
        var suggestions = new Controls.AutoSuggestBox();
        var list = new Controls.ListBox { ItemsSource = new[] { "Pump" } };
        var command = new Controls.AsyncCommandButton { Content = "Start" };
        var window = new Controls.Window { Content = new StackPanel { Children = { title, suggestions, list, command } } };
        try
        {
            window.Show();
            window.UpdateLayout();
            await Assert.That(title.FontSize).IsEqualTo(TitleFontSize);
            title.FontTypography = Controls.FontTypography.Caption;
            await Assert.That(title.FontSize).IsEqualTo(CaptionFontSize);
            await Assert.That(suggestions.Template).IsNotNull();
            await Assert.That(suggestions.FilterMode).IsEqualTo(AutoCompleteFilterMode.Contains);
            await Assert.That(suggestions.IsTextCompletionEnabled).IsTrue();
            await Assert.That(list.Template).IsNotNull();
            await Assert.That(HasText(list, "Pump")).IsTrue();
            await Assert.That(window.Template).IsNotNull();
            await Assert.That(command.Template).IsNotNull();
            await Assert.That(HasVisual<Border>(command, static border => border.Name == "RootBorder")).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Verifies high contrast keeps disabled semantic text colors fully visible.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DisabledTextControls_HighContrastAvoidsDoubleDimming()
    {
        var radio = new Controls.RadioButton { Content = "Disabled option", IsEnabled = false };
        var check = new Controls.CheckBox { Content = "Disabled selection", IsEnabled = false };
        var button = new Controls.Button { Content = "Disabled action", IsEnabled = false };
        var panel = new StackPanel { Children = { radio, check, button } };
        var window = new Window { Content = panel, RequestedThemeVariant = ApplicationThemeManager.HighContrastThemeVariant };
        try
        {
            window.Show();
            window.UpdateLayout();
            await Assert.That(radio.Opacity).IsEqualTo(1D);
            await Assert.That(check.Opacity).IsEqualTo(1D);
            await Assert.That(button.Opacity).IsEqualTo(1D);
            window.RequestedThemeVariant = global::Avalonia.Styling.ThemeVariant.Light;
            await Assert.That(radio.Opacity).IsEqualTo(StandardDisabledOpacity);
            await Assert.That(check.Opacity).IsEqualTo(StandardDisabledOpacity);
            await Assert.That(button.Opacity).IsEqualTo(StandardDisabledOpacity);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Verifies wrapper properties are visible to reused native rendering code and templates.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NativeTemplateProperties_ShareTheWrapperValues()
    {
        var radius = new global::Avalonia.CornerRadius(CornerSize);
        var expander = new Controls.Expander { CornerRadius = radius };
        var icon = new TextBlock { Text = "Pump" };
        var menuItem = new Controls.MenuItem { Icon = icon };
        var image = new Controls.GifImage { StretchDirection = global::Avalonia.Media.StretchDirection.DownOnly };
        await Assert.That(((Expander)expander).CornerRadius).IsEqualTo(radius);
        await Assert.That(((MenuItem)menuItem).Icon).IsSameReferenceAs(icon);
        await Assert.That(((Image)image).StretchDirection).IsEqualTo(global::Avalonia.Media.StretchDirection.DownOnly);
    }
}
