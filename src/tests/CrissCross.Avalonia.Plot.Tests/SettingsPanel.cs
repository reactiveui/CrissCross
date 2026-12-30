// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.Threading;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Uses the buttons of a chart's settings panel.</summary>
internal static class SettingsPanel
{
    /// <summary>Opens the settings, presses a button in them and closes them again.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="label">The accessible name of the button.</param>
    internal static void Press(LiveChart chart, string label)
    {
        Toggle(chart);
        foreach (var popup in chart.GetLogicalDescendants())
        {
            if (popup is not Popup { IsOpen: true, Child: { } panel })
            {
                continue;
            }

            foreach (var child in panel.GetLogicalDescendants())
            {
                if (child is Button button && string.Equals(AutomationProperties.GetName(button), label, StringComparison.Ordinal))
                {
                    button.RaiseEvent(new(Button.ClickEvent));
                }
            }
        }

        Dispatcher.UIThread.RunJobs();
        Toggle(chart);
    }

    /// <summary>Presses the settings button.</summary>
    /// <param name="chart">The chart.</param>
    private static void Toggle(LiveChart chart)
    {
        chart.FindControl<Button>("PlotSettings")!.RaiseEvent(new(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }
}
