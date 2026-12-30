// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Pumps the messages of a test thread.</summary>
internal static class StaThread
{
    /// <summary>The longest wait for a condition.</summary>
    private static readonly TimeSpan PumpLimit = TimeSpan.FromSeconds(30);

    /// <summary>Processes the messages of the calling thread until a condition holds.</summary>
    /// <param name="condition">The condition.</param>
    /// <exception cref="TimeoutException">The condition did not hold in time.</exception>
    internal static void PumpUntil(Func<bool> condition)
    {
        var started = System.Diagnostics.Stopwatch.GetTimestamp();
        while (!condition())
        {
            if (System.Diagnostics.Stopwatch.GetElapsedTime(started) > PumpLimit)
            {
                throw new TimeoutException("The condition did not hold in time.");
            }

            Application.DoEvents();
        }
    }
}
