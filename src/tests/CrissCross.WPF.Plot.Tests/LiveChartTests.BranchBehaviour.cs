// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Input;
using CrissCross.Plot;
using CsCheck;
#if REACTIVE_SHIM
using AppBarIcons = CrissCross.Reactive.WPF.UI.Controls.AppBarIcons;
#else
using AppBarIcons = CrissCross.WPF.UI.Controls.AppBarIcons;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of the chart view in the states it is seldom in.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>Verifies each settings action has its own icon, and any other label the reconnect icon.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ActionIcon_FollowsTheLabel()
    {
        LabelAndIcon[] known =
        [
            new LabelAndIcon("Follow / explore data", AppBarIcons.Md_lock_open),
            new LabelAndIcon("Pointer values", AppBarIcons.Md_crosshairs),
            new LabelAndIcon("Fit axes now", AppBarIcons.Md_fit_to_screen),
            new LabelAndIcon("Light / dark plot", AppBarIcons.Md_palette),
            new LabelAndIcon("Plot legend", AppBarIcons.Md_format_list_bulleted),
            new LabelAndIcon("Series selector", AppBarIcons.Md_format_list_bulleted),
            new LabelAndIcon("Grid lines", AppBarIcons.Md_grid),
            new LabelAndIcon("Y-axis visibility", AppBarIcons.Md_axis_y_arrow),
            new LabelAndIcon("Clear annotations", AppBarIcons.Md_broom),
            new LabelAndIcon("Add crosshair", AppBarIcons.Md_plus),
            new LabelAndIcon("Apply fixed ranges", AppBarIcons.Md_axis),
        ];
        foreach (var (label, icon) in known)
        {
            await Assert.That(LiveChart.ActionIcon(label)).IsEqualTo(icon);

            // The same length with one character changed must not be taken for the label.
            for (var i = 0; i < label.Length; i++)
            {
                await Assert.That(LiveChart.ActionIcon($"{label[..i]}?{label[(i + 1)..]}")).IsEqualTo(AppBarIcons.Md_autorenew);
            }
        }

        // Every length up to past the longest label, so lengths no label has are refused too.
        var pastTheLongest = 1;
        foreach (var (label, _) in known)
        {
            pastTheLongest = Math.Max(pastTheLongest, label.Length + 1);
        }

        for (var length = 0; length <= pastTheLongest; length++)
        {
            await Assert.That(LiveChart.ActionIcon(new('?', length))).IsEqualTo(AppBarIcons.Md_autorenew);
        }

        Gen.String.Sample(static label =>!(label.Length > 0 && label[0] > '~') || LiveChart.ActionIcon(label) == AppBarIcons.Md_autorenew);
    }
}
