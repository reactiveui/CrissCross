// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Shows or hides the benchmark of the double clicked plot.</summary>
/// <param name="button">The button to watch.</param>
[System.Diagnostics.DebuggerDisplay("DoubleClickBenchmark: {MouseButton}")]
public class DoubleClickBenchmark(MouseButton button) : IDoubleClickResponse
{
    /// <summary>The default longest time between the clicks.</summary>
    private const int DefaultMaximumTimeBetweenClicksMilliseconds = 500;

    /// <summary>The times of the last two presses.</summary>
    private DoubleClickState _state;

    /// <inheritdoc/>
    public TimeSpan MaximumTimeBetweenClicks { get; set; } = TimeSpan.FromMilliseconds(DefaultMaximumTimeBetweenClicksMilliseconds);

    /// <inheritdoc/>
    public MouseButton MouseButton { get; } = button;

    /// <inheritdoc/>
    public Action<IPlotControl, Pixel> ResponseAction { get; } = ToggleBenchmarkVisibility;

    /// <summary>Shows or hides the benchmark of the plot under the pointer.</summary>
    /// <param name="plotControl">The control.</param>
    /// <param name="pixel">The pointer position.</param>
    public static void ToggleBenchmarkVisibility(IPlotControl plotControl, Pixel pixel)
    {
        ArgumentExceptionHelper.ThrowIfNull(plotControl);
        var plot = plotControl.GetPlotAtPixel(pixel);
        if (plot is null)
        {
            return;
        }

        plot.Benchmark.IsVisible = !plot.Benchmark.IsVisible;
    }

    /// <inheritdoc/>
    public void ResetState(IPlotControl plotControl)
    {
        // The press times are kept, because a reset can follow the first release of a double click.
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ResponseInfo Execute(IPlotControl plotControl, IUserAction userActions, KeyboardState keys) =>
        ResponseRules.DoubleClick(ref _state, MouseButton, MaximumTimeBetweenClicks, ResponseAction, plotControl, userActions);
}
