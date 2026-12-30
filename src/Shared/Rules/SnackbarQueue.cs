// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>The order and timing in which a presenter shows snackbars.</summary>
internal static class SnackbarQueue
{
    /// <summary>The time a presenter leaves for the hide animation before it removes a snackbar, in milliseconds.</summary>
    internal const int HideAnimationMilliseconds = 300;

    /// <summary>Takes the snackbar to show next: the one asked for at once, otherwise the one that has waited longest.</summary>
    /// <typeparam name="T">The snackbar type.</typeparam>
    /// <param name="next">The snackbar asked for at once, or <see langword="null"/>. The caller forgets it after this call.</param>
    /// <param name="waiting">The waiting snackbars.</param>
    /// <returns>The snackbar, or <see langword="null"/> when none are waiting.</returns>
    internal static T? TakeNext<T>(T? next, Queue<T> waiting)
        where T : class =>
        next ?? (waiting.Count > 0 ? waiting.Dequeue() : null);

    /// <summary>Waits for the display time of a snackbar. Ending the display early is not an error.</summary>
    /// <param name="timeout">How long the snackbar stays on screen.</param>
    /// <param name="endOfDisplay">Cancelled to hide the snackbar early.</param>
    /// <returns>A task that finishes when the snackbar should be hidden.</returns>
    internal static async Task HoldAsync(TimeSpan timeout, CancellationToken endOfDisplay)
    {
        try
        {
            await Task.Delay(timeout, endOfDisplay);
        }
        catch (OperationCanceledException)
        {
            // The snackbar is hidden early in the same way.
        }
    }
}
