// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Checks how long a snackbar is to be shown, where the time is set rather than when the message is.</summary>
internal static class SnackbarTimeout
{
    /// <summary>Gets the longest time that can be waited on every supported runtime.</summary>
    internal static TimeSpan Longest { get; } = TimeSpan.FromMilliseconds(int.MaxValue);

    /// <summary>Accepts zero up to the longest wait, and the infinite time.</summary>
    /// <param name="timeout">How long to show the message.</param>
    /// <returns>The same time.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The time is negative and not infinite, or too long to wait for.</exception>
    internal static TimeSpan Check(TimeSpan timeout)
    {
        if (timeout == Timeout.InfiniteTimeSpan || (timeout >= TimeSpan.Zero && timeout <= Longest))
        {
            return timeout;
        }

        throw new ArgumentOutOfRangeException(
            nameof(timeout),
            timeout,
            "A snackbar timeout must be zero or more and no longer than int.MaxValue milliseconds, or Timeout.InfiniteTimeSpan.");
    }
}
