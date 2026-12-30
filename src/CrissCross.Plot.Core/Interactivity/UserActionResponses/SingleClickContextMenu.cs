// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Shows the context menu of the clicked plot.</summary>
/// <param name="button">The button to watch.</param>
[System.Diagnostics.DebuggerDisplay("SingleClickContextMenu: {MouseButton}")]
public class SingleClickContextMenu(MouseButton button) : ISingleClickResponse
{
    /// <summary>Where the button was pressed.</summary>
    private PointerPositionState _state = new(Pixel.NaN);

    /// <inheritdoc/>
    public MouseButton MouseButton { get; } = button;

    /// <inheritdoc/>
    public Action<IPlotControl, Pixel> ResponseAction { get; } = LaunchContextMenu;

    /// <summary>Shows the context menu of the plot under the pointer.</summary>
    /// <param name="plotControl">The control.</param>
    /// <param name="pixel">The pointer position.</param>
    public static void LaunchContextMenu(IPlotControl plotControl, Pixel pixel)
    {
        ArgumentExceptionHelper.ThrowIfNull(plotControl);
        var plot = plotControl.GetPlotAtPixel(pixel);
        if (plot is null)
        {
            return;
        }

        plot.PlotControl?.ShowContextMenu(pixel);
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ResetState(IPlotControl plotControl) => _state = _state with { Position = Pixel.NaN };

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ResponseInfo Execute(IPlotControl plotControl, IUserAction userActions, KeyboardState keys) =>
        ResponseRules.SingleClick(ref _state, MouseButton, ResponseAction, plotControl, userActions);
}
