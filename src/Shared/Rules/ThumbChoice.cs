// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

namespace CrissCross.ControlRules;

/// <summary>Decides the rating after a thumb is pressed.</summary>
internal static class ThumbChoice
{
    /// <summary>Gets the rating after a thumb is pressed: pressing the chosen thumb again clears it.</summary>
    /// <typeparam name="TState">The rating type of the control.</typeparam>
    /// <param name="current">The rating before the press.</param>
    /// <param name="pressed">The rating of the thumb that was pressed.</param>
    /// <param name="none">The rating that means no choice.</param>
    /// <returns>The pressed rating, or <paramref name="none"/> when it was already chosen.</returns>
    internal static TState Next<TState>(TState current, TState pressed, TState none)
        where TState : struct =>
        EqualityComparer<TState>.Default.Equals(current, pressed) ? none : pressed;
}
