// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Decides what a pointer press in the window does to an app bar.</summary>
internal static class AppBarPresses
{
    /// <summary>Decides what a press does: a right press shows the bar, and another press outside it hides a bar that is not pinned.</summary>
    /// <param name="overBar">Whether the press is over the bar.</param>
    /// <param name="shown">Whether the bar is shown.</param>
    /// <param name="sticky">Whether the bar is pinned open.</param>
    /// <param name="rightButton">Whether the right button was pressed.</param>
    /// <returns>True to show the bar, false to hide it and null to leave it.</returns>
    internal static bool? Decide(bool overBar, bool shown, bool sticky, bool rightButton)
    {
        if (overBar)
        {
            return null;
        }

        if (!shown)
        {
            return rightButton ? true : null;
        }

        return !rightButton && !sticky ? false : null;
    }
}
