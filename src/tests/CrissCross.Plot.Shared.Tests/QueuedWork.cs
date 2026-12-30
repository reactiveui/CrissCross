// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Lets the work a chart queued on its UI thread run, between the cases of a property.</summary>
/// <remarks>
/// Each case of a property runs inside one call to the UI thread, so nothing queued runs until the property ends. An
/// Avalonia redraw holds its plot until it runs, so a long run would keep every chart it built.
/// </remarks>
internal static class QueuedWork
{
    /// <summary>Runs the queued work and passes on the result of the case.</summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="result">The result of the case, already worked out.</param>
    /// <returns>The same result.</returns>
    internal static T Run<T>(T result)
    {
#if PLOT_AVALONIA
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
#endif
        return result;
    }
}
