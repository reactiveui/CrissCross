// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Maui.UI.Tests.CommandSubscriptionLifetimePropertyFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>DateTimeRangePicker</c>.</summary>
public sealed class DateTimeRangePickerPropertyTests
{
    /// <summary>Verifies the range picker listens to its current command only, and only while loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTimeRangePicker_ListensOnlyWhileLoaded()
    {
        Gen.Int[Load, CommandSubscriptionLifetimePropertyFixtures.Commands - 1].Array[0, MostSteps].Sample(static steps =>
        {
            var picker = new DateTimeRangePicker();
            return ListensOnlyWhileLoaded(picker, command => picker.ApplyRangeCommand = command, steps);
        });

        await Task.CompletedTask;
    }
}
