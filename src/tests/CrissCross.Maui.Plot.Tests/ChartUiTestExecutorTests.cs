// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests for <see cref="ChartUiTestExecutor"/>, which every chart test in this assembly relies on.</summary>
public sealed class ChartUiTestExecutorTests
{
    /// <summary>The longest the waiting test may take to finish.</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(30);

    /// <summary>A test that starts while another waits keeps the waiting test's queued work.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecuteTest_KeepsTheQueuedWorkOfAWaitingTest()
    {
        var executor = new ChartUiTestExecutor();
        var context = TestContext.Current!;
        TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        SynchronizationContext? native = null;

        var waiting = executor.ExecuteTest(context, () =>
        {
            native = SynchronizationContext.Current;
            return new(release.Task);
        });

        // The work is queued after the waiting test has drained once, and the next test starts before it drains again.
        native!.Post(static state => ((TaskCompletionSource)state!).SetResult(), release);
        var next = executor.ExecuteTest(context, static () => ValueTask.CompletedTask);
        await next;
        await waiting.AsTask().WaitAsync(Limit);

        await Assert.That(release.Task.IsCompletedSuccessfully).IsTrue();
    }
}
