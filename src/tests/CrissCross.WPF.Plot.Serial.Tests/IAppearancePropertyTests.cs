// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules every <see cref="IAppearance"/> implementation keeps.</summary>
public sealed partial class IAppearancePropertyTests
{
    /// <summary>The position of the single test point.</summary>
    private static readonly double[] OnePoint = [1];

    /// <summary>Checks every member keeps its value, and a subscribed line follows the color and width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_KeepValuesAndDriveTheLine()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, ChartGen.HexColor, Gen.Int, Gen.Int[0, ChartGen.Longest], Gen.Bool.Array[3], Drawn.Of),
            static input =>
            {
                var (text, color, number, width, flags) = input;
                var isSame = true;
                foreach (var create in Implementations.Values)
                {
                    var appearance = create();
                    var control = new PlotControl();
                    var line = control.Plot.Add.Scatter(OnePoint, OnePoint);
                    using var command = ReactiveCommand.Create(static () => { });
                    appearance.AppearanceSubsriptions(control, line);
                    appearance.CrosshairSubscription();
                    appearance.ItemName = text;
                    appearance.Color = color;
                    appearance.ColorText = text;
                    appearance.OpacityCheckBox = text;
                    appearance.DisplayedValue = number;
                    appearance.LineWidth = width;
                    appearance.IsPaused = flags[0];
                    appearance.IsVisible = flags[1];
                    appearance.IsChecked = flags[2];
                    appearance.IsCheckedCmd = command;
                    isSame = isSame
                        && appearance.ItemName == text && appearance.Color == color && appearance.ColorText == text
                        && appearance.OpacityCheckBox == text && appearance.DisplayedValue == number
                        && appearance.LineWidth.CompareTo(width) == 0 && appearance.IsPaused == flags[0]
                        && appearance.IsVisible == flags[1] && appearance.IsChecked == flags[2]
                        && ReferenceEquals(appearance.IsCheckedCmd, command)
                        && line.LineStyle.Color == CrissCross.Plot.Color.FromHex(color)
                        && line.LineStyle.Width.CompareTo(width) == 0
                        && line.IsVisible == flags[2];
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }
}
