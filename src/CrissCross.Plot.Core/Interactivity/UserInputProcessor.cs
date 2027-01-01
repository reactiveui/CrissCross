// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Interactivity;

/// <summary>
/// This class collects user inputs and performs responses to manipulate a Plot.
/// Custom user input actions may be supplied, and the list of responses can be 
/// modified to achieve total control over interaction behavior.
/// </summary>
[System.Diagnostics.DebuggerDisplay("UserInputProcessor: {PlotControl}")]
public class UserInputProcessor
{
    /// <summary>The responses, asked in order.</summary>
    private readonly List<IUserActionResponse> _responses = [];

    /// <summary>What changes as this is used.</summary>
    private UserInputState _state;

    /// <summary>Initializes a new instance of the <see cref="UserInputProcessor"/> class.</summary>
    /// <param name="plotControl">The plot control to manipulate.</param>
    public UserInputProcessor(IPlotControl plotControl)
    {
        PlotControl = plotControl;
        Reset();
        IsEnabled = true;
    }

    /// <summary>Gets tracks which keys are currently pressed.</summary>
    public KeyboardState KeyState { get; } = new();

    /// <summary>
    /// Gets the ordered user action responses.
    /// Callers may modify this list to change default interaction behavior or add custom responses.
    /// </summary>
    public IReadOnlyList<IUserActionResponse> UserActionResponses => _responses;

    /// <summary>Gets or sets the action invoked when the plot control loses focus.</summary>
    public Action<IPlotControl> LostFocusAction { get; set; } = static (plotControl) =>
    {
        ResetState(plotControl);
        plotControl.Refresh();
    };

    /// <summary>Gets the plot this input processor will act on.</summary>
    public IPlotControl PlotControl { get; }

    /// <summary>Gets or sets whether new events are processed. Enabling this disables the older <c>Interaction</c> system.</summary>
    public bool IsEnabled
    {
        get => field; set
        {
            field = value;
            if (value)
            {
                return;
            }

            ProcessLostFocus();
        }
    }

    /// <summary>Resets all user action responses and the keyboard state.</summary>
    /// <param name="plotControl">The plot control whose input state is reset.</param>
    public static void ResetState(IPlotControl plotControl)
    {
        var userActionResponses = plotControl.UserInputProcessor.UserActionResponses;
        for (var index = 0; index < userActionResponses.Count; index++)
        {
            var response = userActionResponses[index];
            response.ResetState(plotControl);
        }

        plotControl.UserInputProcessor.KeyState.Reset();
        plotControl.UserInputProcessor._state = new(null);
    }

    /// <summary>Creates the default user action responses used at construction or reset.</summary>
    /// <returns>The default user action responses.</returns>
    public static List<IUserActionResponse> DefaultUserResponses() =>
    [

        // drag events
        new UserActionResponses.MouseInteractWithPlottables(StandardMouseButtons.Left),
        new UserActionResponses.MouseDragZoomRectangle(StandardMouseButtons.Middle),
        new UserActionResponses.MouseDragPan(StandardMouseButtons.Left),
        new UserActionResponses.MouseDragZoom(StandardMouseButtons.Right),

        // click events
        new UserActionResponses.MouseWheelZoom(StandardKeys.Shift, StandardKeys.Control),
        new UserActionResponses.SingleClickAutoscale(StandardMouseButtons.Middle),
        new UserActionResponses.SingleClickContextMenu(StandardMouseButtons.Right),
        new UserActionResponses.DoubleClickBenchmark(StandardMouseButtons.Left),

        // keypress events
        new UserActionResponses.KeyboardPanAndZoom(),
        new UserActionResponses.KeyboardAutoscale(StandardKeys.A),
    ];

    /// <summary>Enable processing of user input events.</summary>
    public void Enable() => IsEnabled = true;

    /// <summary>Disable processing of user input events. Effectively makes this control non-interactive.</summary>
    public void Disable() => IsEnabled = false;

    /// <summary>Adds a response, which is asked about each input after those already there.</summary>
    /// <param name="response">The response.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddResponse(IUserActionResponse response) => _responses.Add(response);

    /// <summary>Removes the responses that match.</summary>
    /// <param name="match">Returns <see langword="true"/> for each response to remove.</param>
    /// <returns>How many were removed.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int RemoveResponses(Predicate<IUserActionResponse> match) => _responses.RemoveAll(match);

    /// <summary>Removes every response.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearResponses() => _responses.Clear();

    /// <summary>Resets the user input responses to use the default interactivity settings.</summary>
    public void Reset()
    {
        KeyState.Reset();
        _responses.Clear();
        _responses.AddRange(DefaultUserResponses());
    }

    /// <summary>Enables or disables the default double-left-click benchmark behavior.</summary>
    /// <param name="enable">Whether to enable the benchmark behavior.</param>
    public void DoubleLeftClickBenchmark(bool enable)
    {
        _ = _responses.RemoveAll(static x => x is UserActionResponses.DoubleClickBenchmark);

        if (!enable)
        {
            return;
        }

        var response = new UserActionResponses.DoubleClickBenchmark(StandardMouseButtons.Left);
        _responses.Add(response);
    }

    /// <summary>Enables the default left-click-drag pan behavior on both axes.</summary>
    /// <param name="enable">Whether to enable the pan behavior.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LeftClickDragPan(bool enable) => LeftClickDragPan(enable, true, true);

    /// <summary>Enables the default left-click-drag pan behavior.</summary>
    /// <param name="enable">Whether to enable the pan behavior.</param>
    /// <param name="horizontal">Whether horizontal panning is enabled.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LeftClickDragPan(bool enable, bool horizontal) => LeftClickDragPan(enable, horizontal, true);

    /// <summary>Enables the default left-click-drag pan behavior.</summary>
    /// <param name="enable">Whether to enable the pan behavior.</param>
    /// <param name="horizontal">Whether horizontal panning is enabled.</param>
    /// <param name="vertical">Whether vertical panning is enabled.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LeftClickDragPan(bool enable, bool horizontal, bool vertical) =>
        Replace(enable ? new UserActionResponses.MouseDragPan(StandardMouseButtons.Left) { LockX = !horizontal, LockY = !vertical, } : null);

    /// <summary>Enables the default right-click-drag zoom behavior on both axes.</summary>
    /// <param name="enable">Whether to enable the zoom behavior.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RightClickDragZoom(bool enable) => RightClickDragZoom(enable, true, true);

    /// <summary>Enables the default right-click-drag zoom behavior.</summary>
    /// <param name="enable">Whether to enable the zoom behavior.</param>
    /// <param name="horizontal">Whether horizontal zooming is enabled.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RightClickDragZoom(bool enable, bool horizontal) => RightClickDragZoom(enable, horizontal, true);

    /// <summary>Enables the default right-click-drag zoom behavior.</summary>
    /// <param name="enable">Whether to enable the zoom behavior.</param>
    /// <param name="horizontal">Whether horizontal zooming is enabled.</param>
    /// <param name="vertical">Whether vertical zooming is enabled.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RightClickDragZoom(bool enable, bool horizontal, bool vertical) =>
        Replace(enable ? new UserActionResponses.MouseDragZoom(StandardMouseButtons.Right) { LockX = !horizontal, LockY = !vertical, } : null);

    /// <summary>Processes a user input and refreshes the plot when needed.</summary>
    /// <param name="userAction">The user action to process.</param>
    public void Process(IUserAction userAction)
    {
        if (!IsEnabled)
        {
            return;
        }

        UpdateKeyboardState(userAction);

        var refreshNeeded = ExecuteUserInputResponses(userAction);

        if (!refreshNeeded)
        {
            return;
        }

        PlotControl.Refresh();
    }

    /// <summary>Processes the loss of focus using the configured action.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ProcessLostFocus() => LostFocusAction.Invoke(PlotControl);

    /// <summary>Removes every response of one kind and adds the one given.</summary>
    /// <typeparam name="T">The kind of response.</typeparam>
    /// <param name="response">The response to add, or <see langword="null"/> to add none.</param>
    internal void Replace<T>(T? response)
        where T : class, IUserActionResponse
    {
        _ = _responses.RemoveAll(static x => x is T);

        if (response is not null)
        {
            _responses.Add(response);
        }
    }

    /// <summary>Updates the tracked keyboard state for a key action.</summary>
    /// <param name="userAction">The user action to inspect.</param>
    private void UpdateKeyboardState(IUserAction userAction)
    {
        if (userAction is UserActions.KeyDown keyDown)
        {
            KeyState.Add(keyDown.Key);
        }

        if (userAction is not UserActions.KeyUp keyUp)
        {
            return;
        }

        KeyState.Remove(keyUp.Key);
    }

    /// <summary>Executes responses for an input action while synchronized with rendering.</summary>
    /// <param name="userAction">The user action being processed.</param>
    /// <returns><see langword="true"/> when the plot should be refreshed.</returns>
    private bool ExecuteUserInputResponses(IUserAction userAction)
    {
        var refreshNeeded = false;

        // lock onto the sync object to prevent actions from being applied while a render is in progress
        using (PlotControl.Plot.EnterSync())
        {
            ForgetRemovedResponse();
            foreach (var response in _responses)
            {
                if (_state.Primary is not null && _state.Primary != response)
                {
                    continue;
                }

                var info = response.Execute(PlotControl, userAction, KeyState);
                if (info.RefreshNeeded)
                {
                    refreshNeeded = true;
                }

                if (_state.Primary is null && info.IsPrimary)
                {
                    _state = _state with { Primary = response };
                }

                if (_state.Primary == response && !info.IsPrimary)
                {
                    _state = _state with { Primary = null };
                }
            }
        }

        return refreshNeeded;
    }

    /// <summary>Lets the other responses run again after the active one is removed, as it can no longer give up its turn.</summary>
    private void ForgetRemovedResponse()
    {
        if (_state.Primary is not null && !_responses.Contains(_state.Primary))
        {
            _state = _state with { Primary = null };
        }
    }
}
