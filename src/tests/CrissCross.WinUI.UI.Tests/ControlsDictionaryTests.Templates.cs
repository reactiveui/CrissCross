// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;
#else
using CrissCross.WinUI.UI.Markup;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that each control can be created and shown with its own template.</summary>
public sealed partial class ControlsDictionaryTests
{
    /// <summary>Lists the controls that a user can create without arguments.</summary>
    /// <returns>The full type names.</returns>
    public static IEnumerable<string> Controls()
    {
        foreach (var name in ControlFactories.All.Keys)
        {
            yield return name;
        }
    }

    /// <summary>Lists the controls that show content.</summary>
    /// <returns>The full type names.</returns>
    public static IEnumerable<string> ContentControls()
    {
        // The list of names is filled when the factories are made.
        _ = ControlFactories.All;
        foreach (var name in ControlFactories.ContentNames)
        {
            yield return name;
        }
    }

    /// <summary>Lists the controls that use their own content template.</summary>
    /// <returns>The full type names.</returns>
    public static IEnumerable<string> TemplatedContentControls()
    {
        foreach (var name in ContentControls())
        {
            // A breadcrumb item uses the item template of its bar. A tool bar is a command bar, and WinUI owns its content.
            if (name != typeof(Controls.BreadcrumbBarItem).FullName && name != typeof(Controls.ToolBar).FullName)
            {
                yield return name;
            }
        }
    }

    /// <summary>A control in a window shows the content of its template in both themes.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(Controls))]
    public async Task Control_ShowsItsTemplate(string name)
    {
        var hasTemplate = false;
        var children = 0;
        var control = ControlFactories.All[name]();

        // Some controls stay hidden until they have something to show.
        control.Visibility = Visibility.Visible;
        await TestWindow.Show(
            control,
            () =>
            {
                control.RequestedTheme = ElementTheme.Dark;
                control.UpdateLayout();
                control.RequestedTheme = ElementTheme.Light;
                control.IsEnabled = false;
                control.UpdateLayout();
                hasTemplate = control.Template is not null;
                children = VisualTreeHelper.GetChildrenCount(control);
            });

        await Assert.That(children > 0 || !hasTemplate).IsTrue();
    }

    /// <summary>A restyled control whose template has none of the parts does not throw, in a window or outside one.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(Controls))]
    public async Task EmptyTemplate_IsAccepted(string name)
    {
        const string Empty = "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid /></ControlTemplate>";
        string? outside = null;
        var check = async () =>
        {
            var control = ControlFactories.All[name]();

            // A user control builds its own content, and WinUI refuses to give one a template.
            if (control is UserControl)
            {
                return;
            }

            control.Template = (ControlTemplate)XamlReader.Load(Empty);
            try
            {
                _ = control.ApplyTemplate();
            }
            catch (Exception exception)
            {
                outside = exception.ToString();
            }

            control.Visibility = Visibility.Visible;
            await TestWindow.Show(control, control.UpdateLayout);
        };
        await check();

        await Assert.That(outside).IsNull();
    }

    /// <summary>A control that shows its content uses the template that the selector returns.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(TemplatedContentControls))]
    public async Task ContentTemplateSelector_SelectsTheTemplate(string name)
    {
        const string PlainText = "Plain";
        var showsPlainText = true;
        var control = (ContentControl)ControlFactories.All[name]();
        control.Visibility = Visibility.Visible;
        if (control is Expander expander)
        {
            expander.IsExpanded = true;
        }

        control.ContentTemplateSelector = new Controls.TextContentTemplateSelector
        {
            TextTemplate = (DataTemplate)XamlReader.Load(
                "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><TextBlock Text=\"Selected\" /></DataTemplate>"),
        };
        control.Content = PlainText;
        await TestWindow.Show(control, () => showsPlainText = ShowsText(control, PlainText));

        await Assert.That(showsPlainText).IsFalse();
    }

    /// <summary>A control shows its content once, also when it has no header or icon.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(ContentControls))]
    public async Task Content_IsShownOnce(string name)
    {
        const string PlainText = "Plain";
        List<string> places = [];
        var control = (ContentControl)ControlFactories.All[name]();
        control.Visibility = Visibility.Visible;
        control.Content = PlainText;
        await TestWindow.Show(control, () => FindText(control, PlainText, string.Empty, places));

        await Assert.That(places.Count).IsLessThanOrEqualTo(1).Because(string.Join(", ", places));
    }

    /// <summary>A control keeps working when each of its own settings changes while it is shown, and after a reload.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(Controls))]
    public async Task SettingsChangedWhileShown_AreAccepted(string name)
    {
        var reloaded = false;
        var control = ControlFactories.All[name]();
        control.Visibility = Visibility.Visible;
        var panel = new Grid();
        panel.Children.Add(control);
        await TestWindow.Show(panel, async () =>
        {
            ControlSettings.ChangeAll(control);
            panel.UpdateLayout();
            _ = panel.Children.Remove(control);
            _ = await TestWindow.WaitUntil(() => !control.IsLoaded);
            ControlSettings.ChangeAll(control);
            panel.Children.Add(control);
            reloaded = await TestWindow.WaitUntil(() => control.IsLoaded);
            ControlSettings.ChangeAll(control);
            (control as IDisposable)?.Dispose();
        });

        await Assert.That(reloaded).IsTrue();
    }

    /// <summary>Looks for the places that show a text.</summary>
    /// <param name="root">The element to search below.</param>
    /// <param name="text">The text.</param>
    /// <param name="owner">The name of the nearest named element.</param>
    /// <param name="places">Receives the name of the nearest named element of each match.</param>
    private static void FindText(DependencyObject root, string text, string owner, List<string> places)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            if (VisualTreeHelper.GetChild(root, index) is not FrameworkElement { Visibility: Visibility.Visible } child)
            {
                continue;
            }

            var place = child.Name is { Length: > 0 } name ? name : owner;
            if (child is TextBlock block && string.Equals(block.Text, text, StringComparison.Ordinal))
            {
                places.Add(place);
            }

            FindText(child, text, place, places);
        }
    }

    /// <summary>Looks for a text in the visual tree.</summary>
    /// <param name="root">The element to search below.</param>
    /// <param name="text">The text.</param>
    /// <returns>True if a text block shows the text.</returns>
    private static bool ShowsText(DependencyObject root, string text)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if ((child is TextBlock block && string.Equals(block.Text, text, StringComparison.Ordinal)) || ShowsText(child, text))
            {
                return true;
            }
        }

        return false;
    }
}
