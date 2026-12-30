// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Scales the axes to the data when a key is pressed.</summary>
/// <param name="key">The key to watch.</param>
[System.Diagnostics.DebuggerDisplay("KeyboardAutoscale: {Key}")]
public class KeyboardAutoscale(Key key) : IKeyPressResponse
{
    /// <summary>The last pointer position.</summary>
    private PointerPositionState _state = new(Pixel.Zero);

    /// <inheritdoc/>
    public Key Key { get; } = key;

    /// <inheritdoc/>
    public Action<IPlotControl, Pixel> ResponseAction { get; } = AutoScale;

    /// <summary>Scales the axes of the plot under the pointer to its data.</summary>
    /// <param name="plotControl">The control.</param>
    /// <param name="pixel">The pointer position.</param>
    public static void AutoScale(IPlotControl plotControl, Pixel pixel)
    {
        ArgumentExceptionHelper.ThrowIfNull(plotControl);
        var plot = plotControl.GetPlotAtPixel(pixel);
        if (plot is null)
        {
            return;
        }

        plot.Axes.AutoScale();
    }

    /// <inheritdoc/>
    public void ResetState(IPlotControl plotControl)
    {
        // A key press has nothing to forget.
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ResponseInfo Execute(IPlotControl plotControl, IUserAction userActions, KeyboardState keys) =>
        ResponseRules.KeyPress(ref _state, Key, ResponseAction, plotControl, userActions);
}
