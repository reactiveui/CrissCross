// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DoubleClickBenchmark</c>.</summary>
public sealed class DoubleClickBenchmarkPropertyTests
{
    /// <summary>Checks a <c>DoubleClickBenchmark</c> shows or hides the timings on each release that comes soon after an earlier press.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecuteAndResetStateAndResponseAction_FollowTheModel()
    {
        var checks = ResponseCases.Holds(static steps =>
        {
            var control = UserActionCases.Open();
            var response = new DoubleClickBenchmark(StandardMouseButtons.Left);
            response.MaximumTimeBetweenClicks = TimeSpan.FromMilliseconds(steps[0].Wait + 1);
            KeyboardState keys = new();
            var when = new DateTime(1, 1, 1, 1, 0, 0, DateTimeKind.Utc);
            long latest = 0;
            long previous = 0;
            var shown = control.Plot.Benchmark.IsVisible;
            foreach (var step in steps)
            {
                when = when.AddMilliseconds(step.Wait);
                if (step.Kind == ResponseCases.Kind.LeftDown)
                {
                    previous = latest;
                    latest = when.Ticks;
                    _ = response.Execute(control, new LeftMouseDown(control.Center) { DateTime = when }, keys);
                    response.ResetState(control);
                    continue;
                }

                if (step.Kind != ResponseCases.Kind.LeftUp)
                {
                    _ = response.Execute(control, ResponseCases.ActionOf(step.Kind, control.Center, default), keys);
                    continue;
                }

                var twice = when.Ticks - previous < response.MaximumTimeBetweenClicks.Ticks;
                latest = twice ? 0 : latest;
                shown ^= twice;
                if (response.Execute(control, new LeftMouseUp(control.Center) { DateTime = when }, keys).RefreshNeeded != twice || control.Plot.Benchmark.IsVisible != shown)
                {
                    return false;
                }
            }

            response.ResponseAction(control, control.Center);
            DoubleClickBenchmark.ToggleBenchmarkVisibility(control, control.Center);
            return response.MouseButton == StandardMouseButtons.Left && control.Plot.Benchmark.IsVisible == shown;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
