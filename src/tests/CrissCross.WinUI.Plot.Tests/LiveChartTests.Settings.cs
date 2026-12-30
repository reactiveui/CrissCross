// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using AppBarButton = CrissCross.Reactive.WinUI.UI.Controls.AppBarButton;
#else
using AppBarButton = CrissCross.WinUI.UI.Controls.AppBarButton;
#endif

namespace CrissCross.WinUI.Plot.Tests;

/// <content>The plot settings popup of the chart.</content>
public sealed partial class LiveChartTests
{
    /// <summary>The most times the settings are opened before a test gives up.</summary>
    private const int OpenAttempts = 3;

    /// <summary>Checks the settings button opens the settings, and closes them when it is pressed again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SettingsButton_OpensAndClosesTheSettings()
    {
        LiveChart chart = new();
        var opened = false;
        var closed = false;
        await TestWindow.Show(chart, async () =>
        {
            _ = await OpenLoadedSettings(chart);
            opened = OpenSettings(chart) is not null;
            new ButtonAutomationPeer(chart.PlotSettings).Invoke();
            closed = await TestWindow.WaitUntil(() => OpenSettings(chart) is null);
        });

        await Assert.That(opened).IsTrue();
        await Assert.That(closed).IsTrue();
    }

    /// <summary>Checks each action of the settings does what its label says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SettingsActions_ChangeThePlot()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        var plot = model.WinUiPlot1vm!;
        var explores = false;
        var followsAgain = false;
        var pointerValues = false;
        var themeChanged = false;
        var legendToggled = false;
        var gridToggled = false;
        var selectorToggled = false;
        var crosshairAdded = false;
        var cleared = false;
        await TestWindow.Show(chart, async () =>
        {
            var settings = await OpenLoadedSettings(chart);

            Press(settings, "Follow / explore data");
            explores = plot.UserInputProcessor.IsEnabled && !plot.Plot.Axes.ContinuouslyAutoscale;
            chart.ReleasePointer();
            Press(settings, "Follow / explore data");
            followsAgain = !plot.UserInputProcessor.IsEnabled && plot.Plot.Axes.ContinuouslyAutoscale;

            Press(settings, "Pointer values");
            pointerValues = model.CrossHairEnabled;
            var theme = model.CurrentTheme;
            Press(settings, "Light / dark plot");
            themeChanged = model.CurrentTheme != theme;
            var legend = plot.Plot.Legend.IsVisible;
            Press(settings, "Plot legend");
            legendToggled = plot.Plot.Legend.IsVisible != legend;
            var grid = plot.Plot.Grid.XAxisStyle.MajorLineStyle.Width;
            Press(settings, "Grid lines");
            gridToggled = plot.Plot.Grid.XAxisStyle.MajorLineStyle.Width > 0 != grid > 0;
            var selector = chart.TopLegendViewer.Visibility;
            Press(settings, "Series selector");
            selectorToggled = chart.TopLegendViewer.Visibility != selector;
            Press(settings, "Series selector");
            Press(settings, "Y-axis visibility");
            Press(settings, "Y-axis visibility");
            Press(settings, "Fit axes now");
            var crosshairs = model.CrosshairCollection.Count;
            Press(settings, "Add crosshair");
            crosshairAdded = model.CrosshairCollection.Count == crosshairs + 1;
            chart.PressPointer(Inside, true, Windows.System.VirtualKeyModifiers.Control);
            Press(settings, "Clear annotations");
            cleared = model.LabelCollection.Count == 0;
        });

        await Assert.That(explores).IsTrue();
        await Assert.That(followsAgain).IsTrue();
        await Assert.That(pointerValues).IsTrue();
        await Assert.That(themeChanged).IsTrue();
        await Assert.That(legendToggled).IsTrue();
        await Assert.That(gridToggled).IsTrue();
        await Assert.That(selectorToggled).IsTrue();
        await Assert.That(crosshairAdded).IsTrue();
        await Assert.That(cleared).IsTrue();
    }

    /// <summary>Checks the editors of the settings show the chart settings and write what the user enters back to them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SettingsEditors_ReadAndWriteTheChartSettings()
    {
        LiveChart chart = new() { TitleContent = "Before" };
        var titleShown = false;
        var titleWritten = false;
        var followsTheChart = false;
        var toggleWritten = false;
        var choiceWritten = false;
        await TestWindow.Show(chart, async () =>
        {
            var settings = await OpenLoadedSettings(chart);
            var title = Named<TextBox>(settings, "Title");
            titleShown = title.Text == "Before";

            _ = title.Focus(FocusState.Programmatic);
            title.Text = "After";
            _ = chart.PlotSettings.Focus(FocusState.Programmatic);
            titleWritten = await TestWindow.WaitUntil(() => chart.TitleContent == "After");
            chart.TitleContent = "From the chart";
            followsTheChart = await TestWindow.WaitUntil(() => title.Text == "From the chart");

            var limit = Named<CheckBox>(settings, "Limit displayed points");
            limit.IsChecked = true;
            toggleWritten = await TestWindow.WaitUntil(() => chart.UseFixedNumberOfPoints);

            var position = Named<ComboBox>(settings, "Series selector position");
            position.SelectedIndex = Array.IndexOf(Enum.GetValues<LegendPosition>(), LegendPosition.Right);
            choiceWritten = await TestWindow.WaitUntil(() => chart.LegendPosition == LegendPosition.Right);
        });

        await Assert.That(titleShown).IsTrue();
        await Assert.That(titleWritten).IsTrue();
        await Assert.That(followsTheChart).IsTrue();
        await Assert.That(toggleWritten).IsTrue();
        await Assert.That(choiceWritten).IsTrue();
    }

    /// <summary>Gets the content of the settings popup of a chart, when it is open.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The content, or <see langword="null"/> when the settings are closed.</returns>
    private static FrameworkElement? OpenSettings(LiveChart chart) => OpenSettingsPopup(chart)?.Child as FrameworkElement;

    /// <summary>Gets the settings popup of a chart, when it is open.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The popup, or <see langword="null"/> when the settings are closed.</returns>
    private static Microsoft.UI.Xaml.Controls.Primitives.Popup? OpenSettingsPopup(LiveChart chart)
    {
        var popups = VisualTreeHelper.GetOpenPopupsForXamlRoot(chart.XamlRoot);
        return popups.Count == 0 ? null : popups[0];
    }

    /// <summary>Opens the settings of a chart, keeps them open, and waits until their controls are in the tree.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The content of the settings popup.</returns>
    /// <exception cref="InvalidOperationException">The settings did not open.</exception>
    private static async Task<FrameworkElement> OpenLoadedSettings(LiveChart chart)
    {
        // Test processes run side by side on one desktop and take the focus from each other, and a window that loses the
        // focus closes its popups. So the settings stop closing by themselves as soon as they are seen, and are opened
        // again when they closed before that.
        for (var attempt = 0; attempt < OpenAttempts; attempt++)
        {
            new ButtonAutomationPeer(chart.PlotSettings).Invoke();
            var seen = false;
            _ = await TestWindow.WaitUntil(() =>
            {
                if (OpenSettingsPopup(chart) is not { } popup)
                {
                    return seen;
                }

                popup.IsLightDismissEnabled = false;
                seen = true;
                return IsLoaded((FrameworkElement)popup.Child);
            });
            if (OpenSettings(chart) is { } loaded && IsLoaded(loaded))
            {
                return loaded;
            }
        }

        throw new InvalidOperationException("The plot settings did not open.");
    }

    /// <summary>Determines whether the controls of the settings are in the tree.</summary>
    /// <param name="settings">The content of the settings popup.</param>
    /// <returns><see langword="true"/> when the last action button was made.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool IsLoaded(FrameworkElement settings) => Find<AppBarButton>(settings, "Fit axes now") is not null;

    /// <summary>Presses the action button of the settings that has a name.</summary>
    /// <param name="settings">The content of the settings popup.</param>
    /// <param name="name">The automation name of the button.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Press(FrameworkElement settings, string name) =>
        new ButtonAutomationPeer(Named<AppBarButton>(settings, name)).Invoke();

    /// <summary>Finds the control of a type that has an automation name, or whose content is that name.</summary>
    /// <typeparam name="T">The type of the control.</typeparam>
    /// <param name="root">The element to search below.</param>
    /// <param name="name">The name.</param>
    /// <returns>The control.</returns>
    /// <exception cref="InvalidOperationException">No control of that type has the name.</exception>
    private static T Named<T>(DependencyObject root, string name)
        where T : FrameworkElement =>
        Find<T>(root, name) ?? throw new InvalidOperationException($"No {typeof(T).Name} is named '{name}'.");

    /// <summary>Searches the visual tree for the control of a type that has a name.</summary>
    /// <typeparam name="T">The type of the control.</typeparam>
    /// <param name="root">The element to search below.</param>
    /// <param name="name">The name.</param>
    /// <returns>The control, or <see langword="null"/> when there is none.</returns>
    private static T? Find<T>(DependencyObject root, string name)
        where T : FrameworkElement
    {
        if (root is T candidate && (AutomationProperties.GetName(candidate) == name || (candidate as ContentControl)?.Content as string == name))
        {
            return candidate;
        }

        foreach (var child in ChildrenOf(root))
        {
            if (Find<T>(child, name) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the elements directly below an element. A closed expander keeps its content out of the visual tree, and so
    /// does a panel that is not shown yet, so those are reached through the expander and the panel.
    /// </summary>
    /// <param name="root">The element.</param>
    /// <returns>The elements below it.</returns>
    private static List<DependencyObject> ChildrenOf(DependencyObject root)
    {
        List<DependencyObject> children = [];
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            children.Add(VisualTreeHelper.GetChild(root, i));
        }

        if (root is Expander { IsExpanded: false, Content: DependencyObject content })
        {
            children.Add(content);
        }

        if (count == 0 && root is Panel panel)
        {
            children.AddRange(panel.Children);
        }

        return children;
    }
}
