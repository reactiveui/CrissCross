// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Interactivity.UserActions;

namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Decides when a click, double click or key press response fires, and what the built-in responses do.</summary>
public static class ResponseRules
{
    /// <summary>How far the pointer can move between press and release and still click.</summary>
    private const double MaximumClickDragDistance = 5;

    /// <summary>Follows one input event for a single click, running the action on release without a drag.</summary>
    /// <param name="state">Where the button was pressed, updated by the call.</param>
    /// <param name="button">The button to watch.</param>
    /// <param name="action">What runs on a click.</param>
    /// <param name="plotControl">The control that received the event.</param>
    /// <param name="userAction">The event.</param>
    /// <returns>The effect of the event.</returns>
    public static ResponseInfo SingleClick(ref PointerPositionState state, MouseButton button, Action<IPlotControl, Pixel> action, IPlotControl plotControl, IUserAction userAction)
    {
        ArgumentExceptionHelper.ThrowIfNull(action);
        ArgumentExceptionHelper.ThrowIfNull(plotControl);

        if (userAction is not IMouseButtonAction buttonAction || buttonAction.Button != button
            || plotControl.GetPlotAtPixel(buttonAction.Pixel) is null)
        {
            return ResponseInfo.NoActionRequired;
        }

        if (buttonAction.IsPressed)
        {
            state = state with { Position = buttonAction.Pixel };
            return ResponseInfo.NoActionRequired;
        }

        var pressed = state.Position;
        if (double.IsNaN(pressed.X))
        {
            return ResponseInfo.NoActionRequired;
        }

        // A release far from the press is a drag, not a click.
        var dragDistance = Math.Max(Math.Abs(pressed.X - buttonAction.Pixel.X), Math.Abs(pressed.Y - buttonAction.Pixel.Y));
        state = state with { Position = Pixel.NaN };
        if (dragDistance >= MaximumClickDragDistance)
        {
            return ResponseInfo.NoActionRequired;
        }

        action.Invoke(plotControl, buttonAction.Pixel);
        return new() { RefreshNeeded = true };
    }

    /// <summary>Follows one input event for a double click, running the action on a quick second release.</summary>
    /// <param name="state">The times of the last two presses, updated by the call.</param>
    /// <param name="button">The button to watch.</param>
    /// <param name="maximumTimeBetweenClicks">The longest time between the clicks.</param>
    /// <param name="action">What runs on a double click.</param>
    /// <param name="plotControl">The control that received the event.</param>
    /// <param name="userAction">The event.</param>
    /// <returns>The effect of the event.</returns>
    public static ResponseInfo DoubleClick(
        ref DoubleClickState state,
        MouseButton button,
        TimeSpan maximumTimeBetweenClicks,
        Action<IPlotControl, Pixel> action,
        IPlotControl plotControl,
        IUserAction userAction)
    {
        ArgumentExceptionHelper.ThrowIfNull(action);

        if (userAction is not IMouseButtonAction mouseAction || mouseAction.Button != button)
        {
            return ResponseInfo.NoActionRequired;
        }

        if (mouseAction.IsPressed)
        {
            state = new(mouseAction.DateTime.Ticks, state.LatestTicks);
            return ResponseInfo.NoActionRequired;
        }

        if (mouseAction.DateTime.Ticks - state.PreviousTicks >= maximumTimeBetweenClicks.Ticks)
        {
            return ResponseInfo.NoActionRequired;
        }

        action.Invoke(plotControl, mouseAction.Pixel);
        state = state with { LatestTicks = 0 };
        return ResponseInfo.Refresh;
    }

    /// <summary>Follows one input event for a key press, remembering the pointer position to run the action at.</summary>
    /// <param name="state">The last pointer position, updated by the call.</param>
    /// <param name="key">The key to watch.</param>
    /// <param name="action">What runs on a press.</param>
    /// <param name="plotControl">The control that received the event.</param>
    /// <param name="userAction">The event.</param>
    /// <returns>The effect of the event.</returns>
    public static ResponseInfo KeyPress(ref PointerPositionState state, Key key, Action<IPlotControl, Pixel> action, IPlotControl plotControl, IUserAction userAction)
    {
        ArgumentExceptionHelper.ThrowIfNull(action);

        if (userAction is MouseMove mouseMove)
        {
            state = state with { Position = mouseMove.Pixel };
            return ResponseInfo.NoActionRequired;
        }

        if (userAction is not KeyDown keyDown || keyDown.Key != key)
        {
            return ResponseInfo.NoActionRequired;
        }

        action.Invoke(plotControl, state.Position);
        return ResponseInfo.Refresh;
    }
}
