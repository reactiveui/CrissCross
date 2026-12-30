// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Runs an action when a mouse button is clicked.</summary>
/// <param name="button">The button to watch.</param>
/// <param name="action">What runs on a click.</param>
[System.Diagnostics.DebuggerDisplay("SingleClickResponse: {MouseButton}")]
public class SingleClickResponse(MouseButton button, Action<IPlotControl, Pixel> action) : ISingleClickResponse
{
    /// <summary>Where the button was pressed.</summary>
    private PointerPositionState _state = new(Pixel.NaN);

    /// <inheritdoc/>
    public MouseButton MouseButton { get; } = button;

    /// <inheritdoc/>
    public Action<IPlotControl, Pixel> ResponseAction { get; } = action;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ResetState(IPlotControl plotControl) => _state = _state with { Position = Pixel.NaN };

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ResponseInfo Execute(IPlotControl plotControl, IUserAction userActions, KeyboardState keys) =>
        ResponseRules.SingleClick(ref _state, MouseButton, ResponseAction, plotControl, userActions);
}
