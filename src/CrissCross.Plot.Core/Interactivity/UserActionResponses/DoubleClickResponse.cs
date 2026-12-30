// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Runs an action when a mouse button is double clicked.</summary>
/// <param name="button">The button to watch.</param>
/// <param name="action">What runs on a double click.</param>
[System.Diagnostics.DebuggerDisplay("DoubleClickResponse: {MouseButton}")]
public class DoubleClickResponse(MouseButton button, Action<IPlotControl, Pixel> action) : IDoubleClickResponse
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
    public Action<IPlotControl, Pixel> ResponseAction { get; } = action;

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
