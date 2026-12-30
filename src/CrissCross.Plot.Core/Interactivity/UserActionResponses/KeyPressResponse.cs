// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Runs an action when a key is pressed.</summary>
/// <param name="key">The key to watch.</param>
/// <param name="action">What runs on a press.</param>
[System.Diagnostics.DebuggerDisplay("KeyPressResponse: {Key}")]
public class KeyPressResponse(Key key, Action<IPlotControl, Pixel> action) : IKeyPressResponse
{
    /// <summary>The last pointer position.</summary>
    private PointerPositionState _state = new(Pixel.Zero);

    /// <inheritdoc/>
    public Key Key { get; } = key;

    /// <inheritdoc/>
    public Action<IPlotControl, Pixel> ResponseAction { get; } = action;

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
