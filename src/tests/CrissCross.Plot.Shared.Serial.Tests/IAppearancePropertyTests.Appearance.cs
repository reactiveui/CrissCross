// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

#if PLOT_MAUI
namespace CrissCross.Maui.Plot.Tests;
#else
namespace CrissCross.Avalonia.Plot.Tests;
#endif

/// <summary>Checks that the settings of a series behave the same when used through <see cref="IAppearance"/>.</summary>
public sealed class IAppearancePropertyTests
{
    /// <summary>The number of generated cases.</summary>
    private const int Cases = 50;

    /// <summary>The widest line.</summary>
    private const int Widest = 20;

    /// <summary>The points of an empty series.</summary>
    private static readonly double[] NoPoints = [];

    /// <summary>Checks values written through the interface are the values the settings hold, including the command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ValuesWrittenThroughTheInterface_AreHeldByTheSettings() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int, Gen.String, Gen.Int[0, Widest], Drawn.Of).Sample(
            static (flag, number, text, width) =>
            {
                using var settings = new ChartObjects();
                using var command = ReactiveCommand.Create(static () => { });
                Write(settings, flag, number, text, width);
                settings.IsCheckedCmd = command;
                return QueuedWork.Run(settings.Color == text
                    && settings.ColorText == text
                    && settings.DisplayedValue == number
                    && settings.IsChecked == flag
                    && settings.IsPaused != flag
                    && settings.IsVisible == flag
                    && settings.ItemName == text
                    && settings.LineWidth.CompareTo(width) == 0
                    && settings.OpacityCheckBox == text
                    && ReferenceEquals(Command(settings), command));
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a series follows the line width of the settings that it subscribed to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ASubscribedSeries_FollowsTheLineWidth() =>
        await Assert.That(static () => Gen.Int[0, Widest].Array[1, Widest].Sample(
            static widths =>
            {
                var plot = new PlotControl();
                var series = plot.Plot.Add.Scatter(NoPoints, NoPoints);
                using var settings = new ChartObjects { Color = "Red" };
                Subscribe(settings, plot, series);
                foreach (var width in widths)
                {
                    settings.LineWidth = width;
                    if (series.LineWidth.CompareTo(width) != 0)
                    {
                        return QueuedWork.Run(false);
                    }
                }

                return QueuedWork.Run(true);
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>Writes every value through the interface.</summary>
    /// <param name="appearance">The settings, seen through the interface.</param>
    /// <param name="flag">The value of the flags.</param>
    /// <param name="number">The displayed value.</param>
    /// <param name="text">The value of the texts.</param>
    /// <param name="width">The line width.</param>
    internal static void Write(IAppearance appearance, bool flag, int number, string text, int width)
    {
        appearance.Color = text;
        appearance.ColorText = text;
        appearance.DisplayedValue = number;
        appearance.IsChecked = flag;
        appearance.IsPaused = !flag;
        appearance.IsVisible = flag;
        appearance.ItemName = text;
        appearance.LineWidth = width;
        appearance.OpacityCheckBox = text;
        appearance.CrosshairSubscription();
    }

    /// <summary>Reads the command through the interface.</summary>
    /// <param name="appearance">The settings, seen through the interface.</param>
    /// <returns>The command.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static object? Command(IAppearance appearance) => appearance.IsCheckedCmd;

    /// <summary>Makes a series follow the settings, through the interface.</summary>
    /// <param name="appearance">The settings, seen through the interface.</param>
    /// <param name="plot">The plot.</param>
    /// <param name="series">The series.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Subscribe(IAppearance appearance, PlotControl plot, CrissCross.Plot.Plottables.Scatter series) =>
        appearance.AppearanceSubsriptions(plot, series);
}
